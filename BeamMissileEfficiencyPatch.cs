using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace FlyingWhale.BeamAC
{
    public static class BeamMissileEfficiencyPatch
    {
        internal const string ConfigName = "FlyingWhale.BeamAC.ini";
        internal static float Multiplier = 8f;
        private static bool _ready, _matched, _reported;
        private static Type _missileType;
        private static FieldInfo _name, _host, _ini, _hitRate;
        private static MethodInfo _adjust;

        internal static void Install()
        {
            if (_ready) return;
            try
            {
                string folder = Path.GetDirectoryName(typeof(BeamPluginAC).Assembly.Location);
                Multiplier = ReadMultiplier(Path.Combine(folder, ConfigName));
                BeamLog.Info("missile efficiency: native hit-rate x" + Multiplier.ToString("0.##", CultureInfo.InvariantCulture)
                    + " | config=" + Path.Combine(folder, ConfigName));
                Type ciws = BeamReflection.Type(BeamReflection.TNWeaponSystemCIWS);
                Type ob = BeamReflection.Type(BeamReflection.TNObjectBase);
                Type sim = BeamReflection.Type(BeamReflection.TNCiwsSimParams);
                _missileType = BeamReflection.Type(BeamReflection.TNMissile);
                if (ciws == null || ob == null || sim == null || _missileType == null)
                { BeamLog.Warn("missile efficiency SKIPPED: game types missing; native rate kept"); return; }
                int count;
                MethodInfo target = BeamReflection.MethodAnyArity(ciws, BeamReflection.MNBuildBurstContext, out count);
                _name = BeamReflection.Field(ciws, BeamReflection.FNName);
                _host = BeamReflection.Field(ciws, BeamReflection.FNBaseObject);
                _ini = BeamReflection.Field(ob, BeamReflection.FNObjectIniName);
                _hitRate = BeamReflection.Field(sim, BeamReflection.FNHitRateMult);
                _adjust = typeof(BeamMissileEfficiencyPatch).GetMethod("AdjustHitRate");
                if (target == null || count != 1 || target.GetParameters().Length != 2
                    || target.GetParameters()[0].ParameterType != ob || !target.ReturnType.IsValueType
                    || _name == null || _host == null || _ini == null || _hitRate == null
                    || _hitRate.FieldType != typeof(float) || _adjust == null)
                { BeamLog.Warn("missile efficiency SKIPPED: game signature/fields changed; native rate kept"); return; }
                new Harmony(BeamPatch.HarmonyId).Patch(target, null, null,
                    new HarmonyMethod(typeof(BeamMissileEfficiencyPatch).GetMethod("Transpiler")), null, null);
                _ready = _matched;
            }
            catch (Exception e)
            {
                _ready = false;
                BeamLog.Warn("missile efficiency FAILED: " + e.GetType().Name + ": " + e.Message + "; native rate kept");
            }
        }

        internal static float ReadMultiplier(string path)
        {
            try
            {
                if (!File.Exists(path)) return 8f;
                bool inSection = false;
                foreach (string raw in File.ReadAllLines(path))
                {
                    string line = raw.Split(';')[0].Trim();
                    if (line.StartsWith("[", StringComparison.Ordinal))
                    { inSection = string.Equals(line, "[MissileDefense]", StringComparison.OrdinalIgnoreCase); continue; }
                    if (!inSection) continue;
                    int equals = line.IndexOf('=');
                    if (equals <= 0 || !string.Equals(line.Substring(0, equals).Trim(), "NativeHitRateMultiplier", StringComparison.OrdinalIgnoreCase)) continue;
                    float value;
                    if (!float.TryParse(line.Substring(equals + 1).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                        || float.IsNaN(value) || float.IsInfinity(value) || value < 1f || value > 32f)
                    { BeamLog.Warn("missile efficiency: invalid multiplier; using native x1 (valid range 1..32)"); return 1f; }
                    return value;
                }
                BeamLog.Warn("missile efficiency: setting missing; using native x1");
            }
            catch (Exception e) { BeamLog.Warn("missile efficiency: config unreadable (" + e.GetType().Name + "); using native x1"); }
            return 1f;
        }

        public static float AdjustHitRate(float original, object weapon, object target)
        {
            try
            {
                if (!_ready || Multiplier <= 1f || _missileType == null || !_missileType.IsInstanceOfType(target)
                    || !BeamController.MatchesWeaponName(BeamReflection.GetString(_name, weapon))) return original;
                object host = BeamReflection.GetObject(_host, weapon);
                if (!BeamReflection.IsWhaleVehicle(BeamReflection.GetString(_ini, host))) return original;
                float adjusted = original * Multiplier;
                if (float.IsNaN(adjusted) || float.IsInfinity(adjusted) || original < 0f) return original;
                if (!_reported)
                {
                    _reported = true;
                    BeamLog.Info("missile efficiency active: whale laser vs missile | native hit-rate x"
                        + Multiplier.ToString("0.##", CultureInfo.InvariantCulture));
                }
                return adjusted;
            }
            catch (Exception) { return original; }
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var src = new List<CodeInstruction>(instructions);
            _matched = false;
            try
            {
                int count = 0;
                foreach (CodeInstruction ci in src) if (IsSite(ci)) count++;
                if (count != 1 || _adjust == null)
                { BeamLog.Warn("missile efficiency SKIPPED: hit-rate store sites=" + count + ", expected 1; native rate kept"); return src; }
                var dst = new List<CodeInstruction>(src.Count + 3);
                foreach (CodeInstruction ci in src)
                {
                    if (IsSite(ci))
                    {
                        var loadWeapon = new CodeInstruction(OpCodes.Ldarg_0);
                        loadWeapon.labels.AddRange(ci.labels);
                        loadWeapon.blocks.AddRange(ci.blocks);
                        var store = new CodeInstruction(ci.opcode, ci.operand);
                        dst.Add(loadWeapon);
                        dst.Add(new CodeInstruction(OpCodes.Ldarg_1));
                        dst.Add(new CodeInstruction(OpCodes.Call, _adjust));
                        dst.Add(store);
                    }
                    else dst.Add(ci);
                }
                _matched = true;
                BeamLog.Info("missile efficiency patch OK: " + BeamReflection.MNBuildBurstContext + " | hit-rate store sites=1");
                return dst;
            }
            catch (Exception e)
            { BeamLog.Warn("missile efficiency SKIPPED: " + e.GetType().Name + "; native rate kept"); return src; }
        }

        private static bool IsSite(CodeInstruction ci)
        {
            return ci != null && ci.opcode == OpCodes.Stfld && _hitRate != null && ci.operand is FieldInfo
                && ((FieldInfo)ci.operand).DeclaringType == _hitRate.DeclaringType
                && ((FieldInfo)ci.operand).Name == _hitRate.Name;
        }
    }
}
