using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace FlyingWhale.BeamAC
{
    internal static class BeamReflection
    {
        internal const string TNWeaponSystemCIWS = "SeaPower.WeaponSystemCIWS";
        internal const string TNCIWS             = "SeaPower.CIWS";
        internal const string TNObjectBase       = "SeaPower.ObjectBase";
        internal const string TNSensorData       = "SeaPower.SensorData";
        internal const string FNMaxRcs           = "_maxRCS";

        internal const string FNName                 = "_name";
        internal const string FNGunObject            = "_gunObject";
        internal const string FNCIWS                 = "_ciws";
        internal const string FNEffectPosition       = "_effectPosition";
        internal const string FNIsFiring             = "_isFiring";
        internal const string FNCurrentClosestTarget = "_currentClosestTarget";
        internal const string FNAimPosition          = "_aimPosition";
        internal const string FNBaseObject           = "_baseObject";
        internal const string FNTracers              = "_tracers";
        internal const string FNTracersPS            = "_tracersPS";
        internal const string FNSound                = "_sound";

        internal const string MNStartFire        = "StartFire";
        internal const string MNGetUnityPosition = "getUnityPosition";
        internal const string MNGetIsDestroyed   = "get_IsDestroyed";

        internal const string TNFixedWingCrashPhysics = "SeaPower.FixedWingCrashPhysics";
        internal const string TNObjectBaseParameters  = "SeaPower.ObjectBaseParameters";
        internal const string TNParticleSystem        = "UnityEngine.ParticleSystem";

        internal const string FNAC                   = "_ac";
        internal const string FNAircraftParams       = "_ap";
        internal const string FNOBP                  = "_obp";
        internal const string FNObjectIniName        = "_objectIniName";
        internal const string FNObjectIniFolder      = "_objectIniFolder";
        internal const string FNShotDownFireEffectGO = "_shotDownFireEffectGO";

        internal const string MNDestroyObject    = "destroyObject";
        internal const string MNInit             = "init";
        internal const string MNGetParticleCount = "get_particleCount";
        internal const string VehicleIniName = "flying_whale";
        internal const string CarrierVehicleIniName = "flying_whale_cv";

        internal static bool IsWhaleVehicle(string iniName)
        {
            return string.Equals(iniName, VehicleIniName, StringComparison.Ordinal)
                || string.Equals(iniName, CarrierVehicleIniName, StringComparison.Ordinal);
        }

        internal const string TNWeaponBase        = "SeaPower.WeaponBase";
        internal const string TNMissile           = "SeaPower.Missile";
        internal const string TNCiwsSimParams     = "SeaPower.CiwsBallistics+SimParams";
        internal const string MNBuildBurstContext = "BuildBurstContext";
        internal const string FNHitRateMult       = "_hitRateMult";
        internal const string FNIsTargetAirborne  = "_isTargetAirborne";
        internal const string MNAquireTarget      = "AquireTarget";

        internal const string TNAmmunitionParameters   = "SeaPower.AmmunitionParameters";
        internal const string FNAmmunitionFileName     = "_ammunitionFileName";
        internal const string MNDoesAmmoMatchTarget    = "DoesAmmoMatchTarget";
        internal const string MNMatchesTargetCategory = "MatchesTargetCategory";
        internal const string PNIsAirUnit             = "IsAirUnit";
        internal const string FNTargetType             = "_targetType";
        internal const string FNSecondaryTargetType    = "_secondaryTargetType";
        internal const string LaserAmmoIniName         = "flying_whale_laser";

        private static readonly Dictionary<string, Type> _types = new Dictionary<string, Type>();
        private static readonly Dictionary<string, FieldInfo> _fields = new Dictionary<string, FieldInfo>();
        private static readonly Dictionary<string, MethodInfo> _methods = new Dictionary<string, MethodInfo>();
        private static readonly HashSet<string> _warned = new HashSet<string>();
        private static readonly object _lock = new object();
        private static readonly Type[] NoArgTypes = new Type[0];

        internal static Type Type(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return null;
            try
            {
                lock (_lock)
                {
                    if (_types.ContainsKey(fullName)) return _types[fullName];
                }

                Type t = null;
                try { t = AccessTools.TypeByName(fullName); }
                catch (Exception) { t = null; }

                if (t == null) t = ScanLoadedAssemblies(fullName);

                try
                {
                    lock (_lock) { _types[fullName] = t; }
                }
                catch (Exception) { }

                if (t == null) WarnOnce("type not found: " + fullName);
                return t;
            }
            catch (Exception) { return null; }
        }

        private static Type ScanLoadedAssemblies(string fullName)
        {
            try
            {
                Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < asms.Length; i++)
                {
                    try
                    {
                        Type t = asms[i].GetType(fullName, false);
                        if (t != null) return t;
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
            return null;
        }

        internal static FieldInfo Field(Type type, string fieldName)
        {
            if (type == null || string.IsNullOrEmpty(fieldName)) return null;
            string key;
            try { key = type.FullName + "::" + fieldName; }
            catch (Exception) { return null; }

            try
            {
                lock (_lock)
                {
                    if (_fields.ContainsKey(key)) return _fields[key];
                }

                FieldInfo f = null;
                try { f = AccessTools.Field(type, fieldName); }
                catch (Exception) { f = null; }
                if (f == null) f = WalkBaseTypes(type, fieldName);

                try
                {
                    lock (_lock) { _fields[key] = f; }
                }
                catch (Exception) { }

                if (f == null) WarnOnce("field not found: " + key);
                return f;
            }
            catch (Exception) { return null; }
        }

        private static FieldInfo WalkBaseTypes(Type type, string fieldName)
        {
            try
            {
                const BindingFlags bf = BindingFlags.Instance | BindingFlags.Static |
                                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                for (Type t = type; t != null; t = t.BaseType)
                {
                    FieldInfo f = t.GetField(fieldName, bf);
                    if (f != null) return f;
                }
            }
            catch (Exception) { }
            return null;
        }

        internal static MethodInfo Method(Type type, string methodName)
        {
            if (type == null || string.IsNullOrEmpty(methodName)) return null;
            string key;
            try { key = type.FullName + "::" + methodName + "()"; }
            catch (Exception) { return null; }

            try
            {
                lock (_lock)
                {
                    if (_methods.ContainsKey(key)) return _methods[key];
                }

                MethodInfo m = null;
                try { m = AccessTools.Method(type, methodName, NoArgTypes, null); }
                catch (Exception) { m = null; }
                if (m == null) m = WalkBaseTypesForMethod(type, methodName);

                try
                {
                    lock (_lock) { _methods[key] = m; }
                }
                catch (Exception) { }

                if (m == null) WarnOnce("method not found: " + key);
                return m;
            }
            catch (Exception) { return null; }
        }

        private static MethodInfo WalkBaseTypesForMethod(Type type, string methodName)
        {
            try
            {
                const BindingFlags bf = BindingFlags.Instance | BindingFlags.Static |
                                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                for (Type t = type; t != null; t = t.BaseType)
                {
                    MethodInfo m = t.GetMethod(methodName, bf, null, NoArgTypes, null);
                    if (m != null) return m;
                }
            }
            catch (Exception) { }
            return null;
        }

        internal static MethodInfo DeclaredMethod(Type type, string methodName, int paramCount)
        {
            if (type == null || string.IsNullOrEmpty(methodName)) return null;
            string key;
            try { key = type.FullName + "::" + methodName + "/" + paramCount + "!"; }
            catch (Exception) { return null; }

            try
            {
                lock (_lock)
                {
                    if (_methods.ContainsKey(key)) return _methods[key];
                }

                MethodInfo m = null;
                try
                {
                    const BindingFlags bf = BindingFlags.Instance | BindingFlags.Static |
                                            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                    MethodInfo[] all = type.GetMethods(bf);
                    for (int i = 0; i < all.Length; i++)
                    {
                        try
                        {
                            if (all[i].Name != methodName) continue;
                            if (all[i].GetParameters().Length != paramCount) continue;
                            m = all[i];
                            break;
                        }
                        catch (Exception) { }
                    }
                }
                catch (Exception) { m = null; }

                try
                {
                    lock (_lock) { _methods[key] = m; }
                }
                catch (Exception) { }

                if (m == null) WarnOnce("declared method not found: " + key);
                return m;
            }
            catch (Exception) { return null; }
        }

        internal static MethodInfo MethodAnyArity(Type type, string methodName, out int matchCount)
        {
            matchCount = 0;
            if (type == null || string.IsNullOrEmpty(methodName)) return null;
            string key;
            try { key = type.FullName + "::" + methodName + "*"; }
            catch (Exception) { return null; }

            try
            {
                lock (_lock)
                {
                    if (_methods.ContainsKey(key))
                    {
                        MethodInfo cached = _methods[key];
                        matchCount = cached == null ? 0 : 1;
                        return cached;
                    }
                }

                const BindingFlags bf = BindingFlags.Instance | BindingFlags.Static |
                                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

                int count = 0;
                MethodInfo single = null;
                for (Type t = type; t != null; t = t.BaseType)
                {
                    MethodInfo[] all;
                    try { all = t.GetMethods(bf); }
                    catch (Exception) { continue; }

                    for (int i = 0; i < all.Length; i++)
                    {
                        try
                        {
                            MethodInfo m = all[i];
                            if (m.Name != methodName) continue;
                            if (m.IsGenericMethodDefinition || m.ContainsGenericParameters) continue;
                            count++;
                            if (count == 1) single = m;
                            else single = null;
                        }
                        catch (Exception) { }
                    }
                }
                matchCount = count;

                MethodInfo cacheValue = (count == 1) ? single : null;
                try
                {
                    lock (_lock) { _methods[key] = cacheValue; }
                }
                catch (Exception) { }

                if (cacheValue == null) WarnOnce("any-arity method not found (matchCount=" + count + "): " + key);
                return cacheValue;
            }
            catch (Exception) { return null; }
        }

        internal static MethodInfo MethodByFirstParamType(
            Type type, string methodName, int paramCount, string firstParamTypeFullName, out int matchCount)
        {
            matchCount = 0;
            if (type == null || string.IsNullOrEmpty(methodName) || string.IsNullOrEmpty(firstParamTypeFullName)) return null;
            if (paramCount < 1) return null;
            string key;
            try { key = type.FullName + "::" + methodName + "/" + paramCount + ":" + firstParamTypeFullName; }
            catch (Exception) { return null; }

            try
            {
                lock (_lock)
                {
                    if (_methods.ContainsKey(key))
                    {
                        MethodInfo cached = _methods[key];
                        matchCount = cached == null ? 0 : 1;
                        return cached;
                    }
                }

                const BindingFlags bf = BindingFlags.Instance | BindingFlags.Static |
                                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

                int count = 0;
                MethodInfo single = null;
                MethodInfo[] all;
                try { all = type.GetMethods(bf); }
                catch (Exception) { all = null; }

                if (all != null)
                {
                    for (int i = 0; i < all.Length; i++)
                    {
                        try
                        {
                            MethodInfo m = all[i];
                            if (m.Name != methodName) continue;
                            if (m.IsGenericMethodDefinition || m.ContainsGenericParameters) continue;
                            if (m.GetParameters().Length != paramCount) continue;
                            if (m.GetParameters()[0].ParameterType.FullName != firstParamTypeFullName) continue;
                            count++;
                            if (count == 1) single = m;
                            else single = null;
                        }
                        catch (Exception) { }
                    }
                }
                matchCount = count;

                MethodInfo cacheValue = (count == 1) ? single : null;
                try
                {
                    lock (_lock) { _methods[key] = cacheValue; }
                }
                catch (Exception) { }

                if (cacheValue == null) WarnOnce("first-param-type method not found (matchCount=" + count + "): " + key);
                return cacheValue;
            }
            catch (Exception) { return null; }
        }

        internal static object GetObject(FieldInfo f, object instance)
        {
            if (f == null || instance == null) return null;
            try { return f.GetValue(instance); }
            catch (Exception) { return null; }
        }

        internal static string GetString(FieldInfo f, object instance)
        {
            try
            {
                object v = GetObject(f, instance);
                return v as string;
            }
            catch (Exception) { return null; }
        }

        internal static bool TryGetBool(FieldInfo f, object instance, out bool value)
        {
            value = false;
            if (f == null || instance == null) return false;
            try
            {
                object v = f.GetValue(instance);
                if (v is bool) { value = (bool)v; return true; }
            }
            catch (Exception) { }
            return false;
        }

        internal static bool TryGetVector3(FieldInfo f, object instance, out Vector3 value)
        {
            value = Vector3.zero;
            if (f == null || instance == null) return false;
            try
            {
                object v = f.GetValue(instance);
                if (v is Vector3) { value = (Vector3)v; return true; }
            }
            catch (Exception) { }
            return false;
        }

        internal static bool TryInvokeVector3(MethodInfo m, object instance, out Vector3 value)
        {
            value = Vector3.zero;
            if (m == null || instance == null) return false;
            try
            {
                object v = m.Invoke(instance, null);
                if (v is Vector3) { value = (Vector3)v; return true; }
            }
            catch (Exception) { }
            return false;
        }

        internal static bool TryInvokeBool(MethodInfo m, object instance, bool fallback)
        {
            if (m == null || instance == null) return fallback;
            try
            {
                object v = m.Invoke(instance, null);
                if (v is bool) return (bool)v;
            }
            catch (Exception) { }
            return fallback;
        }

        internal static bool IsDead(object o)
        {
            try
            {
                if (o == null) return true;
                UnityEngine.Object uo = o as UnityEngine.Object;
                if (uo == null) return true;
                return uo == null;
            }
            catch (Exception) { return true; }
        }

        internal static string NameOrNull(object o)
        {
            try
            {
                if (IsDead(o)) return "NULL";
                UnityEngine.Object uo = o as UnityEngine.Object;
                if (uo == null) return "NULL";
                string n = uo.name;
                return string.IsNullOrEmpty(n) ? "<empty>" : n;
            }
            catch (Exception) { return "<err>"; }
        }

        internal static string NameOrNullOrOk(object o)
        {
            return o == null ? "NULL" : "OK";
        }

        internal static string SomeOrNull(object o)
        {
            try
            {
                return IsDead(o) ? "NULL" : "Some";
            }
            catch (Exception) { return "NULL"; }
        }

        internal static string VecOrNull(bool ok, Vector3 v)
        {
            if (!ok) return "NULL";
            return "(" + v.x.ToString("F3") + "," + v.y.ToString("F3") + "," + v.z.ToString("F3") + ")";
        }

        private static void WarnOnce(string what)
        {
            try
            {
                lock (_lock)
                {
                    if (_warned.Contains(what)) return;
                    _warned.Add(what);
                }
                BeamLog.Warn("reflection miss (degrading, this warning prints once): " + what);
            }
            catch (Exception) { }
        }
    }

    internal static class BeamFields
    {
        internal static Type WsType;
        internal static Type CiwsType;
        internal static Type ObjBaseType;

        internal static FieldInfo WsName;
        internal static FieldInfo WsCIWS;
        internal static FieldInfo WsIsFiring;
        internal static FieldInfo WsClosestTarget;
        internal static FieldInfo WsAimPosition;
        internal static FieldInfo WsBaseObject;

        internal static FieldInfo CiwsGunObject;
        internal static FieldInfo CiwsEffectPosition;
        internal static FieldInfo CiwsIsFiring;
        internal static FieldInfo CiwsBaseObject;
        internal static FieldInfo CiwsTracers;
        internal static FieldInfo CiwsTracersPS;
        internal static FieldInfo CiwsSound;

        internal static MethodInfo ObjGetUnityPosition;
        internal static MethodInfo ObjGetIsDestroyed;

        private static bool _done;

        internal static void Ensure(Type weaponSystemType)
        {
            if (_done) return;
            _done = true;

            try
            {
                WsType = weaponSystemType;
                CiwsType = BeamReflection.Type(BeamReflection.TNCIWS);
                ObjBaseType = BeamReflection.Type(BeamReflection.TNObjectBase);

                WsName = BeamReflection.Field(WsType, BeamReflection.FNName);
                WsCIWS = BeamReflection.Field(WsType, BeamReflection.FNCIWS);
                WsIsFiring = BeamReflection.Field(WsType, BeamReflection.FNIsFiring);
                WsClosestTarget = BeamReflection.Field(WsType, BeamReflection.FNCurrentClosestTarget);
                WsAimPosition = BeamReflection.Field(WsType, BeamReflection.FNAimPosition);
                WsBaseObject = BeamReflection.Field(WsType, BeamReflection.FNBaseObject);

                CiwsGunObject = BeamReflection.Field(CiwsType, BeamReflection.FNGunObject);
                CiwsEffectPosition = BeamReflection.Field(CiwsType, BeamReflection.FNEffectPosition);
                CiwsIsFiring = BeamReflection.Field(CiwsType, BeamReflection.FNIsFiring);
                CiwsBaseObject = BeamReflection.Field(CiwsType, BeamReflection.FNBaseObject);
                CiwsTracers = BeamReflection.Field(CiwsType, BeamReflection.FNTracers);
                CiwsTracersPS = BeamReflection.Field(CiwsType, BeamReflection.FNTracersPS);
                CiwsSound = BeamReflection.Field(CiwsType, BeamReflection.FNSound);

                ObjGetUnityPosition = BeamReflection.Method(ObjBaseType, BeamReflection.MNGetUnityPosition);
                ObjGetIsDestroyed = BeamReflection.Method(ObjBaseType, BeamReflection.MNGetIsDestroyed);

                BeamLog.Info("reflection: ws=" + TypeName(WsType)
                             + " ciws=" + TypeName(CiwsType)
                             + " objBase=" + TypeName(ObjBaseType)
                             + " | name=" + Has(WsName) + " _ciws=" + Has(WsCIWS)
                             + " _isFiring=" + Has(WsIsFiring) + " _currentClosestTarget=" + Has(WsClosestTarget)
                             + " _aimPosition=" + Has(WsAimPosition)
                             + " _gunObject=" + Has(CiwsGunObject) + " _effectPosition=" + Has(CiwsEffectPosition)
                             + " ciws._isFiring=" + Has(CiwsIsFiring) + " getUnityPosition=" + Has(ObjGetUnityPosition)
                             + " get_IsDestroyed=" + Has(ObjGetIsDestroyed));
            }
            catch (Exception e)
            {
                BeamFuse.Fail("BeamFields.Ensure", e);
            }
        }

        private static string Has(object o)
        {
            return o == null ? "MISS" : "OK";
        }

        private static string TypeName(Type t)
        {
            if (t == null) return "<null>";
            try { return t.Name; }
            catch (Exception) { return "<err>"; }
        }
    }

    internal static class BeamLog
    {
        private const string Prefix = "[FWBeam] ";
        private static BepInEx.Logging.ManualLogSource _src;

        internal static void Info(string msg) { Write(msg, false); }
        internal static void Warn(string msg) { Write(msg, true); }

        private static void Write(string msg, bool warn)
        {
            string body = Prefix + msg;
            try
            {
                if (_src == null)
                    _src = BepInEx.Logging.Logger.CreateLogSource("FWBeam");
                if (warn) _src.LogWarning(body);
                else _src.LogInfo(body);
            }
            catch (Exception) { }

            try
            {
                if (warn) Debug.LogWarning(body);
                else Debug.Log(body);
            }
            catch (Exception) { }
        }
    }

    internal static class BeamFuse
    {
        private const int Limit = 3;
        private static int _failures;
        internal static bool Fatal;

        internal static void Fail(string where, Exception e)
        {
            int n = ++_failures;
            Warn("failure " + n + "/" + Limit + " at " + where + ": "
                 + (e == null ? "<no exception>" : e.GetType().Name + ": " + e.Message));
            if (n >= Limit && !Fatal)
            {
                Fatal = true;
                Warn("beam DISABLED for this session");
            }
        }

        private static void Warn(string msg)
        {
            try { BeamLog.Warn(msg); } catch (Exception) { }
        }
    }
}
