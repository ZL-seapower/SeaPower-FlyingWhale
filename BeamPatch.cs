using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace FlyingWhale.BeamAC
{
    internal static class BeamPatch
    {
        internal const string HarmonyId = "com.flyingwhale.beam.ac";
        private static bool _installed;
        private static bool _selectionPending;

        internal static void InstallDeferredSelection()
        {
            if (!_selectionPending) return;
            _selectionPending = false;
            BeamAawPatch.Install();
        }

        internal static void Install()
        {
            if (_installed) return;

            CrashSkipPatch.Install();

            _selectionPending = true;
            BeamLog.Info("CIWS selection patch queued for first controller Update after plugin initialization");
            BeamAawPatch.InstallCore();
            BeamMissileEfficiencyPatch.Install();

            try
            {
                Type type = BeamReflection.Type(BeamReflection.TNWeaponSystemCIWS);
                if (type == null)
                {
                    BeamLog.Warn("patch SKIPPED: type not found");
                    BeamLog.Warn("  detail: " + BeamReflection.TNWeaponSystemCIWS);
                    return;
                }

                MethodInfo target = BeamReflection.Method(type, BeamReflection.MNStartFire);
                if (target == null)
                {
                    BeamLog.Warn("patch SKIPPED: method not found");
                    BeamLog.Warn("  detail: " + BeamReflection.TNWeaponSystemCIWS + "." + BeamReflection.MNStartFire);
                    return;
                }

                MethodInfo postfix = typeof(BeamStartFirePatch).GetMethod(
                    "Postfix", BindingFlags.Static | BindingFlags.Public);
                if (postfix == null)
                {
                    BeamLog.Warn("patch SKIPPED: postfix method not found");
                    return;
                }

                Harmony harmony = new Harmony(HarmonyId);
                harmony.Patch(target, null, new HarmonyMethod(postfix), null, null, null);
                _installed = true;
                BeamLog.Info("patch OK: " + BeamReflection.TNWeaponSystemCIWS + "." + BeamReflection.MNStartFire);
            }
            catch (Exception e)
            {
                BeamLog.Warn("patch FAILED: " + e.GetType().Name + ": " + e.Message);
                BeamFuse.Fail("BeamPatch.Install", e);
            }
        }
    }

    public static class BeamStartFirePatch
    {
        private const int MaxNameReport = 12;

        private static bool _firstFireLogged;
        private static readonly HashSet<string> _seenNames = new HashSet<string>();

        public static void Postfix(object __instance)
        {
            try
            {
                if (__instance == null) return;
                if (BeamFuse.Fatal) return;

                BeamFields.Ensure(__instance.GetType());

                string name = BeamReflection.GetString(BeamFields.WsName, __instance);

                ReportName(name);

                if (!_firstFireLogged)
                {
                    _firstFireLogged = true;
                    LogFirstFire(__instance, name);
                }

                if (!BeamController.MatchesWeaponName(name)) return;

                BeamController controller = BeamRoot.Ensure();
                if (controller == null) return;
                controller.Register(__instance);
            }
            catch (Exception e)
            {
                BeamFuse.Fail("StartFire.Postfix", e);
            }
        }

        private static void ReportName(string name)
        {
            try
            {
                if (_seenNames.Count >= MaxNameReport) return;
                string key = name == null ? "<field-missing-or-null>" : name;
                if (_seenNames.Contains(key)) return;
                _seenNames.Add(key);
                string tail = BeamController.LastSegment(name);
                BeamLog.Info("StartFire seen: weapon _name='" + key + "' tail='" + (tail == null ? "<null>" : tail)
                             + "'  -> beam granted=" + BeamController.MatchesWeaponName(name)
                             + "  (limit rule: tail == '" + BeamController.WeaponName
                             + "'; distinct names so far " + _seenNames.Count + "/" + MaxNameReport + ")");
            }
            catch (Exception) { }
        }

        private static void LogFirstFire(object ws, string name)
        {
            try
            {
                object ciws = BeamReflection.GetObject(BeamFields.WsCIWS, ws);

                object gunObj = BeamReflection.GetObject(BeamFields.CiwsGunObject, ciws);
                Vector3 gunPos = Vector3.zero;
                bool gunPosOk = false;
                try
                {
                    GameObject g = gunObj as GameObject;
                    if (g != null)
                    {
                        gunPos = g.transform.position;
                        gunPosOk = true;
                    }
                }
                catch (Exception) { }

                Vector3 effectPos;
                bool effectPosOk = BeamReflection.TryGetVector3(BeamFields.CiwsEffectPosition, ciws, out effectPos);

                object tracers = BeamReflection.GetObject(BeamFields.CiwsTracers, ciws);
                object tracersPS = BeamReflection.GetObject(BeamFields.CiwsTracersPS, ciws);
                object sound = BeamReflection.GetObject(BeamFields.CiwsSound, ciws);
                object target = BeamReflection.GetObject(BeamFields.WsClosestTarget, ws);

                BeamLog.Info("first StartFire: name=" + (name == null ? "NULL" : name)
                             + " gunObj=" + BeamReflection.NameOrNull(gunObj)
                             + " gunPos=" + BeamReflection.VecOrNull(gunPosOk, gunPos)
                             + " effectPos=" + BeamReflection.VecOrNull(effectPosOk, effectPos)
                             + " ciws=" + BeamReflection.NameOrNullOrOk(ciws)
                             + " tracers=" + BeamReflection.SomeOrNull(tracers)
                             + " tracersPS=" + BeamReflection.SomeOrNull(tracersPS)
                             + " sound=" + BeamReflection.SomeOrNull(sound)
                             + " target=" + BeamReflection.NameOrNull(target));
            }
            catch (Exception e)
            {
                BeamLog.Warn("first-fire log failed (non-fatal): " + e.GetType().Name + ": " + e.Message);
            }
        }
    }
}
