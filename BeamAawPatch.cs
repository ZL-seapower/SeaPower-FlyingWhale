using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace FlyingWhale.BeamAC
{
    public static class BeamAawPatch
    {
        private static readonly string TagPatch = "aaw patch: ";

        private const int MaxScopeNames = 12;
        private const int GateVerbatim  = 8;
        private const int GateMax       = 32;

        private static FieldInfo _fName;
        private static FieldInfo _fBaseObject;
        private static FieldInfo _fIniName;
        private static FieldInfo _fClosest;
        private static FieldInfo _fAirborne;
        private static MethodInfo _miFetch;
        private static MethodInfo _miAdjustRcs;
        private static string _airborneKey;

        internal static bool Ready;

        internal static object Current;
        internal static bool Armed;
        private static int _hit;
        private static int _airborne;

        private static readonly HashSet<string> _scopeSeen = new HashSet<string>();
        private static int _gateLines;
        private static int _lastClosestState = -1;
        private static bool _patchLineLogged;

        internal static void Install()
        {
            if (Ready) return;
            try
            {
                if (!string.Equals(BeamReflection.VehicleIniName, CrashSkipPatch.ININame, StringComparison.Ordinal))
                {
                    Skip("vehicle-name constant mismatch",
                         "VehicleIniName='" + BeamReflection.VehicleIniName + "' vs ININame='" + CrashSkipPatch.ININame + "'");
                    return;
                }

                Type ciwsType = BeamReflection.Type(BeamReflection.TNWeaponSystemCIWS);
                if (ciwsType == null) { Skip("type not found", BeamReflection.TNWeaponSystemCIWS); return; }

                int matchCount;
                MethodInfo target = BeamReflection.MethodAnyArity(ciwsType, BeamReflection.MNAquireTarget, out matchCount);
                if (target == null || matchCount != 1)
                {
                    Skip("method not found",
                         BeamReflection.TNWeaponSystemCIWS + "::" + BeamReflection.MNAquireTarget
                         + " (matchCount=" + matchCount + ", expected exactly 1 overload)");
                    return;
                }

                Type wbType = BeamReflection.Type(BeamReflection.TNWeaponBase);
                Type obType = BeamReflection.Type(BeamReflection.TNObjectBase);
                if (wbType == null || obType == null)
                {
                    Skip("reflection type missing",
                         BeamReflection.TNWeaponBase + "=" + Has(wbType) + " " + BeamReflection.TNObjectBase + "=" + Has(obType));
                    return;
                }

                _fAirborne   = BeamReflection.Field(wbType, BeamReflection.FNIsTargetAirborne);
                _fName       = BeamReflection.Field(ciwsType, BeamReflection.FNName);
                _fBaseObject = BeamReflection.Field(ciwsType, BeamReflection.FNBaseObject);
                _fIniName    = BeamReflection.Field(obType, BeamReflection.FNObjectIniName);
                _fClosest    = BeamReflection.Field(ciwsType, BeamReflection.FNCurrentClosestTarget);
                _airborneKey = BeamReflection.TNWeaponBase + "::" + BeamReflection.FNIsTargetAirborne;

                if (_fAirborne == null)
                {
                    Skip("field not found", BeamReflection.TNWeaponBase + "::" + BeamReflection.FNIsTargetAirborne);
                    return;
                }

                _miFetch  = GetPublicStatic("FetchAirborne");
                _miAdjustRcs = GetPublicStatic("AdjustCandidateRcs");
                MethodInfo prefix     = GetPublicStatic("Prefix");
                MethodInfo postfix    = GetPublicStatic("Postfix");
                MethodInfo transpiler = GetPublicStatic("Transpiler");
                if (_miFetch == null || prefix == null || postfix == null || transpiler == null)
                {
                    Skip("patch method not found",
                         "fetch=" + Has(_miFetch) + " prefix=" + Has(prefix)
                         + " postfix=" + Has(postfix) + " transpiler=" + Has(transpiler));
                    return;
                }

                Harmony harmony = new Harmony(BeamPatch.HarmonyId);
                harmony.Patch(target,
                              new HarmonyMethod(prefix), new HarmonyMethod(postfix), new HarmonyMethod(transpiler),
                              null, null);

                Ready = true;
                BeamLog.Info("install: " + BeamReflection.TNWeaponSystemCIWS + "::" + BeamReflection.MNAquireTarget
                             + " hooked (prefix+postfix+transpiler) | refs: _name=" + Has(_fName)
                             + " _baseObject=" + Has(_fBaseObject) + " _objectIniName=" + Has(_fIniName)
                             + " _currentClosestTarget=" + Has(_fClosest)
                             + " _isTargetAirborne=" + Has(_fAirborne)
                             + " | scope: weapon-tail=='" + BeamController.WeaponName + "' AND vehicle-ini IN {'"
                             + BeamReflection.VehicleIniName + "','" + BeamReflection.CarrierVehicleIniName + "'}");
            }
            catch (Exception e)
            {
                BeamLog.Warn(TagPatch + "FAILED " + e.GetType().Name + ": " + e.Message);
                BeamFuse.Fail("BeamAawPatch.Install", e);
            }
        }

        private static MethodInfo GetPublicStatic(string name)
        {
            try { return typeof(BeamAawPatch).GetMethod(name, BindingFlags.Static | BindingFlags.Public); }
            catch (Exception) { return null; }
        }

        private static string Has(object o) { return o == null ? "MISS" : "OK"; }

        private static void Skip(string what, string detail)
        {
            try
            {
                BeamLog.Warn(TagPatch + "SKIPPED " + what);
                BeamLog.Warn("  detail: " + detail + "   (vanilla aim behaviour kept; whale-laser SAM interception unavailable)");
            }
            catch (Exception) { }
        }

        public static void Prefix(object __instance)
        {
            try
            {
                Current = __instance;
                _hit = 0;
                _airborne = 0;

                string name = null;
                string ini = null;
                try
                {
                    if (Ready && __instance != null)
                    {
                        name = BeamReflection.GetString(_fName, __instance);
                        ini = BeamReflection.GetString(_fIniName, BeamReflection.GetObject(_fBaseObject, __instance));
                    }
                }
                catch (Exception) { }

                Armed = BeamController.MatchesWeaponName(name)
                        && BeamReflection.IsWhaleVehicle(ini);

                ReportScope(name, ini);
            }
            catch (Exception) { }
        }

        private static void ReportScope(string name, string ini)
        {
            try
            {
                if (_scopeSeen.Count >= MaxScopeNames) return;
                string key = name == null ? "<field-missing-or-null>" : name;
                if (_scopeSeen.Contains(key)) return;
                _scopeSeen.Add(key);

                string tail = BeamController.LastSegment(name);
                BeamLog.Info("aaw scope: weapon='" + key + "' tail='" + (tail == null ? "<null>" : tail)
                             + "' ini='" + (ini == null ? "<null>" : ini) + "' armed=" + (Armed ? "True" : "False"));
            }
            catch (Exception) { }
        }

        public static bool FetchAirborne(object candidate)
        {
            bool orig;
            try
            {
                object v = BeamReflection.GetObject(_fAirborne, candidate);
                orig = (v is bool) ? (bool)v : true;
            }
            catch (Exception) { return true; }

            if (Armed)
            {
                try { ProbeGate(candidate, orig); return false; }
                catch (Exception) { }
            }

            return orig;
        }

        private static void ProbeGate(object candidate, bool orig)
        {
            _hit++;
            if (orig) _airborne++;
        }

        public static float AdjustCandidateRcs(float original)
        {
            return Armed ? float.MaxValue : original;
        }

        public static void Postfix()
        {
            try { if (Armed) EmitGate(Current); }
            catch (Exception) { }

            Current = null;
            Armed = false;
        }

        private static void EmitGate(object ws)
        {
            try
            {
                object closest = BeamReflection.GetObject(_fClosest, ws);
                string closestName = BeamReflection.NameOrNull(closest);
                int state = (closestName == "NULL") ? 0 : 1;

                bool emit;
                if (_gateLines < GateVerbatim) emit = true;
                else emit = (_gateLines < GateMax) && (state != _lastClosestState);
                if (!emit) return;

                _gateLines++;
                _lastClosestState = state;
                BeamLog.Info("aaw gate: hit=" + _hit + " airborne=" + _airborne + " closest=" + closestName);
            }
            catch (Exception) { }
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> src;
            try { src = new List<CodeInstruction>(instructions); }
            catch (Exception e)
            {
                BeamLog.Warn("transpiler: could not read IL (" + e.GetType().Name + ") -> vanilla behaviour kept");
                return instructions;
            }

            try
            {
                if (_miFetch == null || _airborneKey == null)
                {
                    BeamLog.Warn("transpiler: patch refs not resolved -> vanilla behaviour kept (honest degradation)");
                    return src;
                }

                int hits = 0;
                for (int i = 0; i < src.Count; i++) { if (IsGateLdfld(src[i])) hits++; }

                if (hits != 1)
                {
                    BeamLog.Warn("transpiler: gate site matched " + hits + " instruction(s), expected exactly 1 "
                                 + "-> NOT replaced; vanilla aim behaviour kept (honest degradation)");
                    return src;
                }

                int rcsHits = 0;
                for (int i = 0; i < src.Count; i++) { if (IsRcsLdfld(src[i])) rcsHits++; }
                bool patchRcs = _miAdjustRcs != null && rcsHits == 1;
                if (!patchRcs)
                    BeamLog.Warn("aaw RCS gate kept: matched=" + rcsHits + " (expected 1); airborne patch remains active");

                List<CodeInstruction> dst = new List<CodeInstruction>(src.Count + 1);
                for (int i = 0; i < src.Count; i++)
                {
                    CodeInstruction ci = src[i];
                    if (!IsGateLdfld(ci))
                    {
                        dst.Add(ci);
                        if (patchRcs && IsRcsLdfld(ci))
                            dst.Add(new CodeInstruction(OpCodes.Call, _miAdjustRcs));
                        continue;
                    }

                    CodeInstruction call = new CodeInstruction(OpCodes.Call, _miFetch);
                    call.labels.AddRange(ci.labels);
                    call.blocks.AddRange(ci.blocks);
                    dst.Add(call);
                }

                if (!_patchLineLogged)
                {
                    _patchLineLogged = true;
                    BeamLog.Info(TagPatch + "OK " + BeamReflection.TNWeaponSystemCIWS + "::" + BeamReflection.MNAquireTarget
                                 + " (gate site replaced=" + hits + ", RCS gate adjusted=" + (patchRcs ? 1 : 0) + ")");
                }
                return dst;
            }
            catch (Exception e)
            {
                BeamLog.Warn("transpiler: unexpected failure (" + e.GetType().Name + ": " + e.Message
                             + ") -> vanilla behaviour kept");
                return src;
            }
        }

        private static bool IsRcsLdfld(CodeInstruction ci)
        {
            if (ci == null || ci.opcode != OpCodes.Ldfld) return false;
            FieldInfo field = ci.operand as FieldInfo;
            return field != null && field.DeclaringType != null
                && field.DeclaringType.FullName == BeamReflection.TNSensorData
                && field.Name == BeamReflection.FNMaxRcs;
        }

        private static bool IsGateLdfld(CodeInstruction ci)
        {
            try
            {
                if (ci == null || _airborneKey == null) return false;
                if (ci.opcode != OpCodes.Ldfld) return false;
                FieldInfo f = ci.operand as FieldInfo;
                if (f == null) return false;
                Type dt = f.DeclaringType;
                if (dt == null) return false;
                return (dt.FullName + "::" + f.Name) == _airborneKey;
            }
            catch (Exception) { return false; }
        }

        private static FieldInfo _manualAmmoName;
        private static FieldInfo _manualAirborne;
        private static FieldInfo _manualAmmoType;
        private static FieldInfo _engageAmmo;
        private static FieldInfo _ammoParameters;
        private static FieldInfo _engageTarget;
        private static MethodInfo _isAirUnit;
        private static Type _missileType;
        private static bool _launcherGateMatched;
        private static bool _categoryGateMatched;
        private static bool _queueGateMatched;
        private static bool _manualInstalled;

        internal static void InstallCore()
        {
            if (_manualInstalled) return;
            try
            {
                Type objectType = BeamReflection.Type(BeamReflection.TNObjectBase);
                Type ammoType = BeamReflection.Type(BeamReflection.TNAmmunitionParameters);
                Type weaponType = BeamReflection.Type(BeamReflection.TNWeaponBase);
                Type engageTaskType = BeamReflection.Type("SeaPower.EngageTask");
                Type ammunitionType = BeamReflection.Type("SeaPower.Ammunition");
                _missileType = BeamReflection.Type(BeamReflection.TNMissile);
                if (objectType == null || ammoType == null || weaponType == null || _missileType == null
                    || engageTaskType == null || ammunitionType == null)
                {
                    BeamLog.Warn("aawc patch: game types missing; manual targeting uses game rules");
                    return;
                }

                var launcher = objectType.GetMethod(BeamReflection.MNDoesAmmoMatchTarget,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly, null,
                    new[] { ammoType, objectType, typeof(bool).MakeByRefType(), typeof(bool) }, null);
                int count;
                var category = BeamReflection.MethodByFirstParamType(objectType,
                    BeamReflection.MNMatchesTargetCategory, 4, BeamReflection.TNAmmunitionParameters, out count);
                var queue = objectType.GetMethod("AddEngageTask", new[] { engageTaskType });
                _manualAmmoName = BeamReflection.Field(ammoType, BeamReflection.FNAmmunitionFileName);
                _manualAirborne = BeamReflection.Field(weaponType, BeamReflection.FNIsTargetAirborne);
                _manualAmmoType = BeamReflection.Field(ammoType, "_type");
                _engageAmmo = BeamReflection.Field(engageTaskType, "_ammunition");
                _ammoParameters = BeamReflection.Field(ammunitionType, "_ap");
                _engageTarget = BeamReflection.Field(engageTaskType, "_targetObject");
                _isAirUnit = objectType.GetProperty(BeamReflection.PNIsAirUnit)?.GetGetMethod();
                if (launcher == null || category == null || count != 1 || !category.IsStatic
                    || _manualAmmoName == null || _manualAirborne == null || _manualAmmoType == null
                    || _isAirUnit == null || queue == null || _engageAmmo == null
                    || _ammoParameters == null || _engageTarget == null)
                {
                    BeamLog.Warn("aawc patch: game methods or fields changed; manual targeting uses game rules");
                    return;
                }

                var harmony = new Harmony(BeamPatch.HarmonyId);
                harmony.Patch(category, null, null,
                    new HarmonyMethod(GetPublicStatic(nameof(TranspileManualCategory)))
                    { after = new[] { "io.github.euromod.optimal-target-distance.aaw" } }, null, null);
                harmony.Patch(launcher, null, null,
                    new HarmonyMethod(GetPublicStatic(nameof(TranspileManualLauncher))), null, null);
                harmony.Patch(queue, null, null,
                    new HarmonyMethod(GetPublicStatic(nameof(TranspileManualQueue))), null, null);
                _manualInstalled = true;
                BeamLog.Info("aawc patch: manual anti-missile targeting "
                    + (ManualGatesAvailable ? "active" : "unavailable"));
            }
            catch (Exception e)
            {
                BeamLog.Warn("aawc patch: " + e.GetType().Name + ": " + e.Message);
                BeamFuse.Fail("BeamAawPatch.InstallCore", e);
            }
        }

        public static IEnumerable<CodeInstruction> TranspileManualLauncher(IEnumerable<CodeInstruction> instructions)
        {
            var code = new List<CodeInstruction>(instructions);
            int site = -1;
            int matches = 0;
            int projectile = Convert.ToInt32(Enum.Parse(_manualAmmoType.FieldType, "Projectile"));
            for (int i = 1; i + 11 < code.Count; i++)
            {
                if (code[i - 1].opcode == OpCodes.Ldarg_0
                    && code[i].opcode == OpCodes.Call && Equals(code[i].operand, _isAirUnit)
                    && IsBranch(code[i + 1], OpCodes.Brfalse, OpCodes.Brfalse_S)
                    && code[i + 2].opcode == OpCodes.Ldarg_1
                    && code[i + 3].opcode == OpCodes.Ldfld && Equals(code[i + 3].operand, _manualAmmoType)
                    && code[i + 4].LoadsConstant(projectile)
                    && IsBranch(code[i + 5], OpCodes.Bne_Un, OpCodes.Bne_Un_S)
                    && code[i + 6].opcode == OpCodes.Ldarg_2
                    && code[i + 7].opcode == OpCodes.Isinst && Equals(code[i + 7].operand, _missileType)
                    && IsBranch(code[i + 8], OpCodes.Brfalse, OpCodes.Brfalse_S)
                    && BranchTargets(code[i + 1], code[i + 11])
                    && BranchTargets(code[i + 5], code[i + 11])
                    && BranchTargets(code[i + 8], code[i + 11])
                    && code[i + 9].opcode == OpCodes.Ldc_I4_0
                    && code[i + 10].opcode == OpCodes.Ret)
                {
                    site = i;
                    matches++;
                }
            }

            _launcherGateMatched = matches == 1;
            BeamLog.Info("aawc patch: aircraft projectile gate matches=" + matches);
            if (_launcherGateMatched)
            {
                code.InsertRange(site + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(OpCodes.Ldarg_2),
                    new CodeInstruction(OpCodes.Call, GetPublicStatic(nameof(KeepManualLauncherGate)))
                });
            }
            return code;
        }

        // Optimal Target Distance 1.2.4 already allows this case. Match the complete guarded branch without changing it.
        private static bool CategoryAlreadyAllowed(List<CodeInstruction> code)
        {
            int matches = 0;
            for (int i = 6; i + 5 < code.Count; ++i)
            {
                if (code[i-6].opcode == OpCodes.Ldarg_2
                    && code[i-5].opcode == OpCodes.Isinst && Equals(code[i-5].operand, _missileType)
                    && code[i-4].opcode == OpCodes.Stloc_0 && code[i-3].opcode == OpCodes.Ldloc_0
                    && IsBranch(code[i-2], OpCodes.Brfalse, OpCodes.Brfalse_S)
                    && code[i-1].opcode == OpCodes.Ldloc_0 && code[i].opcode == OpCodes.Pop
                    && code[i+1].LoadsConstant(0) && IsBranch(code[i+2], OpCodes.Brfalse, OpCodes.Brfalse_S)
                    && code[i+3].LoadsConstant(0) && code[i+4].opcode == OpCodes.Ret
                    && BranchTargets(code[i-2], code[i+5]) && BranchTargets(code[i+2], code[i+5]))
                    matches++;
            }
            return matches == 1;
        }

        public static IEnumerable<CodeInstruction> TranspileManualCategory(IEnumerable<CodeInstruction> instructions)
        {
            var code = new List<CodeInstruction>(instructions);
            int site = -1;
            int matches = 0;
            for (int i = 0; i + 3 < code.Count; i++)
            {
                if (code[i].opcode == OpCodes.Ldfld && Equals(code[i].operand, _manualAirborne)
                    && IsBranch(code[i + 1], OpCodes.Brfalse, OpCodes.Brfalse_S)
                    && code[i + 2].opcode == OpCodes.Ldc_I4_0 && code[i + 3].opcode == OpCodes.Ret)
                {
                    site = i;
                    matches++;
                }
            }

            if (matches == 0 && CategoryAlreadyAllowed(code))
            {
                _categoryGateMatched = true;
                BeamLog.Info("aawc patch: existing missile category allowance preserved");
                return code;
            }
            _categoryGateMatched = matches == 1;
            BeamLog.Info("aawc patch: airborne missile gate matches=" + matches);
            if (_categoryGateMatched)
            {
                code.InsertRange(site + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Call, GetPublicStatic(nameof(KeepManualCategoryGate)))
                });
            }
            return code;
        }

        public static IEnumerable<CodeInstruction> TranspileManualQueue(IEnumerable<CodeInstruction> instructions)
        {
            var code = new List<CodeInstruction>(instructions);
            int site = -1;
            int matches = 0;
            for (int i = 2; i + 3 < code.Count; i++)
            {
                if (code[i - 2].opcode == OpCodes.Ldarg_1
                    && code[i - 1].opcode == OpCodes.Ldfld && Equals(code[i - 1].operand, _engageTarget)
                    && code[i].opcode == OpCodes.Isinst && Equals(code[i].operand, _missileType)
                    && IsBranch(code[i + 1], OpCodes.Brfalse, OpCodes.Brfalse_S)
                    && code[i + 2].opcode == OpCodes.Ret && BranchTargets(code[i + 1], code[i + 3]))
                {
                    site = i;
                    matches++;
                }
            }

            _queueGateMatched = matches == 1;
            BeamLog.Info("aawc patch: engage queue missile gate matches=" + matches);
            if (_queueGateMatched)
            {
                code.InsertRange(site + 1, new[]
                {
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(OpCodes.Call, GetPublicStatic(nameof(KeepManualQueueGate)))
                });
            }
            return code;
        }

        private static bool IsBranch(CodeInstruction instruction, OpCode normal, OpCode compact)
        {
            return instruction.opcode == normal || instruction.opcode == compact;
        }

        private static bool BranchTargets(CodeInstruction branch, CodeInstruction destination)
        {
            return branch.operand is Label label && destination.labels.Contains(label);
        }

        private static bool ManualGatesAvailable =>
            _launcherGateMatched && _categoryGateMatched && _queueGateMatched;

        private static bool IsWhaleLaserAmmo(object ammo)
        {
            return _manualInstalled && ManualGatesAvailable
                && string.Equals(BeamReflection.GetString(_manualAmmoName, ammo),
                    BeamReflection.LaserAmmoIniName, StringComparison.Ordinal);
        }

        public static bool KeepManualLauncherGate(bool isAirUnit, object ammo, object target)
        {
            return isAirUnit && !(_missileType.IsInstanceOfType(target) && IsWhaleLaserAmmo(ammo));
        }

        public static bool KeepManualCategoryGate(bool isAirborne, object ammo)
        {
            return isAirborne && !IsWhaleLaserAmmo(ammo);
        }

        public static bool KeepManualQueueGate(object missile, object task)
        {
            if (ReferenceEquals(missile, null)) return false;
            object ammo = BeamReflection.GetObject(_engageAmmo, task);
            return !IsWhaleLaserAmmo(BeamReflection.GetObject(_ammoParameters, ammo));
        }
    }
}
