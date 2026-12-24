using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace FlyingWhale.BeamAC
{
    internal static class CrashSkipPatch
    {
        internal const string ININame   = "flying_whale";
        internal const string INIFolder = "aircraft";

        internal const string BloodNameHint = "biologic_blood";

        internal const bool EnableNameFallback = false;

        internal const int TCEventDestroyed = 5;

        internal const int LayerAboveWater = 9;

        internal const bool LayerFromAircraft = true;

        internal const bool FxObserve = true;

        internal const bool CamObserve = true;

        internal const int PProbeCount = 8;

        internal const int EmitMsgMax = 80;

        internal const int ArmsCount = 4;
        internal const bool ArmsOnce = true;
        internal const float ArmsLifeSeconds = 30f;
        internal const int ArmsMaxLive = 8;
        internal const float ArmsSizeFloor = 2.0f;
        internal const float ArmsRate = 20f;
        internal const int ArmsBurst = 60;
        internal const float ArmsLift = 0.10f;
        internal const bool ArmsSimWorld = true;
        internal const bool ArmsOverrideUnderwater = true;
        internal const float ArmsUnderwaterValue = 0f;
        internal const bool ArmsScaleTransform = false;
        internal const float ArmsScale = 2.0f;
        internal static readonly float[] ArmProbes = { 2f };

        internal const string ArmPathBlood     = "effects/ships/emitters/biologic_blood";
        internal const string ArmPathSmoke     = "effects/ships/emitters/life_raft_red_smoke";
        internal const string ArmPathExplosion = "effects/aircraft/emitters/aircraft_midair_explosion";

        internal const float ArmOffsetA  = -1.5f;
        internal const float ArmOffsetB  = -0.5f;
        internal const float ArmOffsetC  =  0.5f;
        internal const float ArmOffsetD  =  1.5f;
        internal const float ArmUnitFrac = 0.10f;
        internal const float ArmUnitMin  = 5f;

        internal const string PNMaterial    = "material";
        internal const string PNHasProperty = "HasProperty";
        internal const string PNGetFloat    = "GetFloat";
        internal const string PNSetFloat    = "SetFloat";
        internal const string PNUnderwater  = "_IsUnderwater";
        internal const string TNResources   = "UnityEngine.Resources";
        internal const string TNUnityObject = "UnityEngine.Object";
        internal const string MNLoad        = "Load";
        internal const string MNInstantiate = "Instantiate";

        internal const bool V39Gate = false;
        internal const bool V39Once = true;
        internal const int V39N = 8;
        internal const int V39MaxLive = 12;
        internal const float V39LifeSeconds = 30f;
        internal static readonly float[] V39Probes = { 2f };

        internal const float V39LiftHi = 0.24f;
        internal const float V39LiftLo = 0.10f;
        internal const float V39UnitFrac = 0.10f;
        internal const float V39UnitMin = 5f;

        internal const float V39WOffset1 = -2.0f;
        internal const float V39WOffset2 = -1.0f;
        internal const float V39WOffset3 =  0.0f;
        internal const float V39WOffset4 =  1.0f;
        internal const float V39WOffset5 =  2.0f;
        internal const float V39SOffset1 = -1.5f;
        internal const float V39SOffset2 =  0.0f;
        internal const float V39SOffset3 =  1.5f;
        internal const float V39SSize1 = 0f;
        internal const float V39SSize2 = 0.6f;
        internal const float V39SSize3 = 1.2f;

        internal const bool ProdGate = false;
        internal const bool ProdOnce = false;
        internal const float ProdSizeFloor = 0f;
        internal const float ProdRate = 0f;
        internal const int ProdMaxP = 2000;
        internal const bool ProdLayerTo9 = true;
        internal const bool ProdForcePlay = true;
        internal const float ProdLifeSeconds = 10f;
        internal const int ProdMaxLive = 6;
        internal static readonly float[] ProdProbes = { 0.5f, 2f };

        internal const bool ArmsGate = false;

        internal const string MNDestroy = "Destroy";

        internal static MethodInfo V39Method(Type type, string methodName, int argCount, Type argType0)
        {
            if (type == null || string.IsNullOrEmpty(methodName)) return null;
            try
            {
                const BindingFlags bf = BindingFlags.Instance | BindingFlags.Static
                                      | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                for (Type t = type; t != null; t = t.BaseType)
                {
                    MethodInfo[] all = null;
                    try { all = t.GetMethods(bf); } catch (Exception) { all = null; }
                    if (all == null) continue;

                    for (int i = 0; i < all.Length; i++)
                    {
                        MethodInfo cand = all[i];
                        if (cand == null) continue;
                        if (!string.Equals(cand.Name, methodName, StringComparison.Ordinal)) continue;
                        if (cand.IsGenericMethod || cand.IsGenericMethodDefinition) continue;
                        if (cand.ContainsGenericParameters) continue;

                        ParameterInfo[] pp = null;
                        try { pp = cand.GetParameters(); } catch (Exception) { pp = null; }
                        if (pp == null || pp.Length != argCount) continue;
                        if (argType0 != null)
                        {
                            if (pp.Length == 0) continue;
                            Type p0 = null;
                            try { p0 = pp[0].ParameterType; } catch (Exception) { p0 = null; }
                            if (p0 == null || p0 != argType0) continue;
                        }
                        return cand;
                    }
                }
            }
            catch (Exception) { }
            return null;
        }

        internal static string RefsText39()
        {
            const string head = "crashskip v39 refs: ";
            try
            {
                Type mainType = PsGetMain == null ? null : PsGetMain.ReturnType;

                MethodInfo load2    = V39Method(typeof(UnityEngine.Resources), MNLoad, 1, typeof(string));
                MethodInfo inst2    = V39Method(typeof(UnityEngine.Object), MNInstantiate, 3, typeof(UnityEngine.Object));
                MethodInfo destroy2 = V39Method(typeof(UnityEngine.Object), MNDestroy, 2, typeof(UnityEngine.Object));
                MethodInfo setMat2  = PsRendererType == null
                                      ? null : V39Method(PsRendererType, "set_" + PNMaterial, 1, typeof(Material));
                MethodInfo setSize2 = mainType == null
                                      ? null : V39Method(mainType, "set_" + PNStartSize, 1, null);
                MethodInfo emitInt  = PsType == null
                                      ? null : V39Method(PsType, "Emit", 1, typeof(int));

                return head
                     + "load2=" + Has(load2) + " setMat2=" + Has(setMat2) + " setSize2=" + Has(setSize2)
                     + " emitInt=" + Has(emitInt) + " inst=" + Has(inst2) + " destroy2=" + Has(destroy2)
                     + " | v39: gate=" + (V39Gate ? "T" : "F") + " once=" + (V39Once ? "T" : "F")
                     + " n=" + V39N.ToString(CultureInfo.InvariantCulture)
                     + " maxLive=" + V39MaxLive.ToString(CultureInfo.InvariantCulture)
                     + " life=" + F3(V39LifeSeconds)
                     + " probes=" + V39Probes.Length.ToString(CultureInfo.InvariantCulture)
                     + " | prod: gate=" + (ProdGate ? "T" : "F") + " once=" + (ProdOnce ? "T" : "F")
                     + " size=" + F3(ProdSizeFloor) + " rate=" + F3(ProdRate)
                     + " maxP=" + ProdMaxP.ToString(CultureInfo.InvariantCulture)
                     + " layer9=" + (ProdLayerTo9 ? "T" : "F") + " play=" + (ProdForcePlay ? "T" : "F")
                     + " maxLive=" + ProdMaxLive.ToString(CultureInfo.InvariantCulture)
                     + " life=" + F3(ProdLifeSeconds)
                     + " probes=" + ProdProbes.Length.ToString(CultureInfo.InvariantCulture)
                     + " | armsGate=" + (ArmsGate ? "T" : "F");
            }
            catch (Exception) { return head + "<err>"; }
        }

        private static void ResolvePixRefs()
        {
            try
            {
                PixSetForceRenderingOff = V39Method(typeof(Renderer), PixNSetForceRenderingOff, 1, typeof(bool));

                if (PsRendererType != null)
                    PixSetMaterial = V39Method(PsRendererType, PixNSetMaterial, 1, typeof(Material));

                if (PsParticleType != null && PsType != null)
                {
                    try { PixParticleArrayType = PsParticleType.MakeArrayType(); }
                    catch (Exception) { PixParticleArrayType = null; }

                    PixGetParticles = V39Method(PsType, PixNGetParticles, 1, PixParticleArrayType);
                    if (PixGetParticles == null) PixGetParticles = V39Method(PsType, PixNGetParticles, 1, null);

                    PixParticleGetCurrentColor = V39Method(PsParticleType, PixNGetCurrentColor, 1, PsType);
                    PixParticleGetCurrentSize  = V39Method(PsParticleType, PixNGetCurrentSize, 1, PsType);
                }

                try { CrashSkipPix.ResolveMatC(); } catch (Exception) { }
            }
            catch (Exception) { }
        }

        internal static string PixRefsText()
        {
            const string head = "FWpix refs: ";
            try
            {
                MethodInfo camRender = null, readPix = null;
                PropertyInfo camRt = null;
                try { camRender = typeof(Camera).GetMethod("Render", Type.EmptyTypes); } catch (Exception) { camRender = null; }
                try { camRt = typeof(Camera).GetProperty("targetTexture"); } catch (Exception) { camRt = null; }
                try
                {
                    readPix = typeof(Texture2D).GetMethod(
                        "ReadPixels", new Type[] { typeof(Rect), typeof(int), typeof(int) });
                }
                catch (Exception) { readPix = null; }

                return head
                     + "setRO=" + Has(PixSetForceRenderingOff)
                     + " camRender=" + Has(camRender)
                     + " getRt=" + Has(camRt)
                     + " readPix=" + Has(readPix)
                     + " matC=" + Has(CrashSkipPix.MatC)
                     + " matC2=" + Has(CrashSkipPix.ShaderC2)
                     + " setMat2=" + Has(PixSetMaterial)
                     + " getMat=" + Has(RendGetMaterial)
                     + " getParts=" + Has(PixGetParticles)
                     + " getCurColor=" + Has(PixParticleGetCurrentColor)
                     + " getCurSize=" + Has(PixParticleGetCurrentSize)
                     + " | pix: gate=" + (PixGate ? "T" : "F")
                     + " once=" + (PixOnce ? "T" : "F")
                     + " minT=" + F3(PixMinT)
                     + " life=" + F3(PixLifeSeconds)
                     + " arms=3";
            }
            catch (Exception) { return head + "<err>"; }
        }

        internal static string V39RaiseSize(Component[] ps, float floor)
        {
            string before = "n/a", after = "n/a";
            if (ps == null) return before + "->skip";
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    object mn = CallOrNull(PsGetMain, p);
                    if (mn == null) continue;

                    float v0; bool ok0 = TryCurveValue(CallOrNull(MainGetStartSize, mn), out v0);
                    if (before == "n/a" && ok0) before = F3(v0);

                    if (floor > 0f && MainSetStartSize != null && MainGetStartSize != null)
                    {
                        Type ct = MainGetStartSize.ReturnType;
                        if (ct != null)
                        {
                            object curve = Activator.CreateInstance(ct, new object[] { floor });
                            MainSetStartSize.Invoke(mn, new object[] { curve });
                        }
                    }

                    object mn2 = CallOrNull(PsGetMain, p);
                    float v1; bool ok1 = TryCurveValue(CallOrNull(MainGetStartSize, mn2), out v1);
                    if (after == "n/a" && ok1) after = F3(v1);
                }
                catch (Exception) { }
            }
            if (floor <= 0f) return before + "->skip";
            return before + "->" + after;
        }

        internal static string V39RateText(Component[] ps)
        {
            if (ps == null) return "n/a";
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    object em = CallOrNull(PsGetEmission, p);
                    if (em == null) continue;
                    object curve = CallOrNull(EmGetRateOverTime, em);
                    if (curve == null) continue;
                    string s = CurveText(curve);
                    if (!string.IsNullOrEmpty(s) && s != "n/a") return s;
                }
                catch (Exception) { }
            }
            return "n/a";
        }

        internal const bool PixGate = false;
        internal const bool PixOnce = false;
        internal const float PixMinT = 2.0f;
        internal const float PixLifeSeconds = 20f;
        internal const int PixMaxLive = 9;
        internal const int PixMaxSamples = 7;
        internal const bool PixArmGate = false;
        internal const float PixRtScale = 0.5f;
        internal const int PixRtMaxW = 1920;
        internal const int PixEps = 8;
        internal const float PixDarkLum = 6.0f;
        internal const int PixCtrlMin = 1000;
        internal const int PixRectPad = 4;
        internal const float PixLift = 0.10f;
        internal const float PixOffsetT = 0f;
        internal const float PixOffsetC = -1f;
        internal const float PixOffsetC2 = 1f;
        internal const float PixTSize = 2.0f;
        internal const float PixTRate = 20f;
        internal const string PixMatCName = "SmokeCloudWhite";
        internal const string PixMatC2Unlit = "Unlit/Color";
        internal const string PixNSetForceRenderingOff = "set_forceRenderingOff";
        internal const string PixNSetMaterial = "set_material";
        internal const string PixNGetParticles = "GetParticles";
        internal const string PixNGetCurrentColor = "GetCurrentColor";
        internal const string PixNGetCurrentSize = "GetCurrentSize";

        internal const bool MistGate = true;
        internal const int MistMode = 0;
        internal const float MistWaterY = 0.05f;
        internal const float MistLifeSeconds = 36f;
        internal const bool MistCtrlGate = false;
        internal const bool MistMeasGate = false;
        internal const bool MistErrSnap = true;
        internal const int MistCapWarn = 20;
        internal const float MistCtrlDist = 20f;
        internal const float MistCtrlScale = 5f;
        internal const string MistPathAir = ArmPathExplosion;
        internal static readonly string[] PixMatCPaths =
        {
            "effects/explosions/materials/smokecloudwhite",
            "effects/explosions/materials/SmokeCloudWhite",
            "effects/ships/materials/smokecloudwhite",
            "effects/damage/materials/smokecloudwhite"
        };
        internal static readonly string[] PixScanPaths =
        {
            "effects/explosions/materials",
            "effects/ships/materials",
            "effects/damage/materials"
        };

        internal const string TNParticleAutoDestroy = "SeaPower.ParticleAutoDestroy";

        internal const bool DisablePad = true;

        internal const bool ForcePlay = true;

        internal const bool Anatomize = true;

        internal const int BurstEmitCount = 100;

        internal const float ForcedRate = 120f;

        internal const int MaxParticlesFloor = 2000;

        internal const string PNMain            = "main";
        internal const string PNEmission        = "emission";
        internal const string PNRenderer        = "renderer";
        internal const string PNEnabled         = "enabled";
        internal const string PNRateOverTime    = "rateOverTime";
        internal const string PNMaxParticles    = "maxParticles";
        internal const string PNStartLifetime   = "startLifetime";
        internal const string PNStartSize       = "startSize";
        internal const string PNStartSpeed      = "startSpeed";
        internal const string PNGravityModifier = "gravityModifier";
        internal const string PNDuration        = "duration";
        internal const string PNLoop            = "loop";
        internal const string PNPlayOnAwake     = "playOnAwake";
        internal const string PNSimulationSpace = "simulationSpace";
        internal const string PNIsPlaying       = "isPlaying";
        internal const string PNIsPaused        = "isPaused";
        internal const string PNIsStopped       = "isStopped";
        internal const string PNParticleCount   = "particleCount";
        internal const string PNBurstCount      = "burstCount";
        internal const string PNIsVisible       = "isVisible";
        internal const string PNSharedMaterial  = "sharedMaterial";
        internal const string PNConstant        = "constant";
        internal const string PNMode            = "mode";
        internal const string PNForceRenderingOff = "forceRenderingOff";
        internal const string PNBounds            = "bounds";
        internal const string PNRenderMode        = "renderMode";
        internal const string PNMesh              = "mesh";
        internal const string PNCustomSimSpace    = "customSimulationSpace";
        internal const string PNGetParticles      = "GetParticles";
        internal const string PNPosition          = "position";
        internal const string PNSimSpaceWorld     = "World";

        internal const string TNParticleSystemRenderer = "UnityEngine.ParticleSystemRenderer";

        internal static bool Ready;
        internal static Type FwcType, ObjBaseType, ObpType, PsType, TCEventType, PadType;
        internal static MethodInfo FwcInit, DestroyObject, GetIsDestroyed, GetParticleCount, GetPlay;
        internal static FieldInfo FAC, FAp, FObp, FIniName, FIniFolder, FBloodGo;

        internal static MethodInfo PsGetMain, PsGetEmission, PsGetRenderer, PsEmit;
        internal static MethodInfo EmGetEnabled, EmSetEnabled, EmGetRateOverTime, EmSetRateOverTime, EmGetBurstCount;
        internal static MethodInfo MainGetDuration, MainGetLoop, MainGetPlayOnAwake, MainGetMaxParticles, MainSetMaxParticles,
                                  MainGetStartLifetime, MainGetStartSize, MainGetStartSpeed, MainGetGravityModifier,
                                  MainGetSimulationSpace;
        internal static MethodInfo PsGetIsPlaying, PsGetIsPaused, PsGetIsStopped;
        internal static MethodInfo RendGetEnabled, RendGetIsVisible, RendGetSharedMaterial;
        internal static MethodInfo CurveGetMode, CurveGetConstant, CurveEvaluate;
        internal static Type PsRendererType;

        internal static MethodInfo PsGetParticles, MainGetCustomSimSpace;
        internal static MethodInfo RendGetForceRenderingOff, RendGetBounds, RendGetRenderMode, RendGetMesh;
        internal static Type PsParticleType;
        internal static MemberInfo ParticlePos;

        internal static MethodInfo MainSetStartSize, MainSetSimulationSpace, RendGetMaterial, RendSetMaterial;
        internal static MethodInfo ArmLoadMethod, ArmInstantiateMethod;

        internal static MethodInfo PixSetForceRenderingOff, PixSetMaterial;
        internal static MethodInfo PixGetParticles, PixParticleGetCurrentColor, PixParticleGetCurrentSize;
        internal static Type PixParticleArrayType;

        private static Harmony _harmony;
        private static bool _warnedFieldWrite;

        internal static void Install()
        {
            if (Ready) return;
            try
            {
                FwcType = BeamReflection.Type(BeamReflection.TNFixedWingCrashPhysics);
                if (FwcType == null) { Skip("type not found", BeamReflection.TNFixedWingCrashPhysics); return; }

                FwcInit = BeamReflection.DeclaredMethod(FwcType, BeamReflection.MNInit, 1);
                if (FwcInit == null)
                { Skip("method not found", BeamReflection.TNFixedWingCrashPhysics + "::" + BeamReflection.MNInit + "(1 param, declared)"); return; }

                ObjBaseType = BeamReflection.Type(BeamReflection.TNObjectBase);
                if (ObjBaseType == null) { Skip("type not found", BeamReflection.TNObjectBase); return; }

                DestroyObject = BeamReflection.DeclaredMethod(ObjBaseType, BeamReflection.MNDestroyObject, 3);
                if (DestroyObject == null)
                { Skip("method not found", BeamReflection.TNObjectBase + "::" + BeamReflection.MNDestroyObject + "(3 params, declared)"); return; }

                ParameterInfo[] dp = DestroyObject.GetParameters();
                if (dp[0].ParameterType != typeof(bool) || dp[1].ParameterType != typeof(bool) || !dp[2].ParameterType.IsEnum)
                { Skip("destroyObject shape mismatch", ShapeOf(dp)); return; }
                TCEventType = dp[2].ParameterType;

                GetIsDestroyed = BeamReflection.Method(ObjBaseType, BeamReflection.MNGetIsDestroyed);
                if (GetIsDestroyed == null) { Skip("method not found", BeamReflection.TNObjectBase + "::" + BeamReflection.MNGetIsDestroyed); return; }

                ObpType    = BeamReflection.Type(BeamReflection.TNObjectBaseParameters);
                FAC        = BeamReflection.Field(FwcType, BeamReflection.FNAC);
                FAp        = BeamReflection.Field(FwcType, BeamReflection.FNAircraftParams);
                FObp       = BeamReflection.Field(ObjBaseType, BeamReflection.FNOBP);
                FIniName   = ObpType == null ? null : BeamReflection.Field(ObpType, BeamReflection.FNObjectIniName);
                FIniFolder = ObpType == null ? null : BeamReflection.Field(ObpType, BeamReflection.FNObjectIniFolder);

                if (FAC == null || FAp == null || FObp == null || FIniName == null || FIniFolder == null)
                {
                    Skip("identity/ownership field not found",
                         "_ac=" + Has(FAC) + " _ap=" + Has(FAp) + " _obp=" + Has(FObp)
                         + " " + BeamReflection.FNObjectIniName + "=" + Has(FIniName)
                         + " " + BeamReflection.FNObjectIniFolder + "=" + Has(FIniFolder));
                    return;
                }

                FBloodGo = BeamReflection.Field(ObjBaseType, BeamReflection.FNShotDownFireEffectGO);
                PsType = BeamReflection.Type(BeamReflection.TNParticleSystem);
                GetParticleCount = PsType == null ? null : BeamReflection.DeclaredMethod(PsType, BeamReflection.MNGetParticleCount, 0);

                PadType = BeamReflection.Type(TNParticleAutoDestroy);

                GetPlay = PsType == null ? null : BeamReflection.DeclaredMethod(PsType, "Play", 0);

                ResolveAnatomyRefs();

                ResolveFxObserveRefs();

                ResolveArmRefs();

                ResolvePixRefs();

                MethodInfo prefix = typeof(FixedWingCrashInitPatch).GetMethod(
                    "Prefix", BindingFlags.Static | BindingFlags.Public);
                if (prefix == null) { Skip("prefix method not found", "FixedWingCrashInitPatch.Prefix"); return; }

                _harmony = new Harmony(BeamPatch.HarmonyId + ".crashskip");
                _harmony.Patch(FwcInit, new HarmonyMethod(prefix), null, null, null, null);

                Ready = true;
                BeamLog.Info("patch OK: " + BeamReflection.TNFixedWingCrashPhysics + "::" + BeamReflection.MNInit
                             + " (prefix, declared-only) | refs: _ac=" + Has(FAC) + " _ap=" + Has(FAp)
                             + " _obp=" + Has(FObp) + " " + BeamReflection.FNObjectIniName + "=" + Has(FIniName)
                             + " " + BeamReflection.FNObjectIniFolder + "=" + Has(FIniFolder)
                             + " bloodGO=" + Has(FBloodGo) + " ps=" + Has(PsType)
                             + " destroyObject=" + Has(DestroyObject) + " get_IsDestroyed=" + Has(GetIsDestroyed)
                             + " | match: ini IN {'" + ININame + "','" + BeamReflection.CarrierVehicleIniName + "'} folder='" + INIFolder + "'"
                             + " | fallbackName=" + EnableNameFallback
                             + " | anat refs: main=" + Has(PsGetMain) + " emission=" + Has(PsGetEmission)
                             + " renderer=" + Has(PsRendererType) + " get_renderer=" + Has(PsGetRenderer)
                             + " rend.en=" + Has(RendGetEnabled) + " rend.mat=" + Has(RendGetSharedMaterial)
                             + " rate=" + Has(EmGetRateOverTime) + " maxP=" + Has(MainGetMaxParticles)
                             + " set_maxP=" + Has(MainSetMaxParticles) + " curve=" + Has(CurveGetMode)
                             + " count=" + Has(GetParticleCount) + " emit=" + Has(PsEmit)
                             + " | switches: anat=" + Anatomize
                             + " burst=" + BurstEmitCount.ToString(CultureInfo.InvariantCulture)
                             + " forcedRate=" + ForcedRate.ToString("F3", CultureInfo.InvariantCulture)
                             + " maxPFloor=" + MaxParticlesFloor.ToString(CultureInfo.InvariantCulture)
                             + " | fx refs: ro=" + Has(RendGetForceRenderingOff) + " bounds=" + Has(RendGetBounds)
                             + " mode=" + Has(RendGetRenderMode) + " mesh=" + Has(RendGetMesh)
                             + " csim=" + Has(MainGetCustomSimSpace) + " parts=" + Has(PsGetParticles)
                             + " cam=" + CamRefsText() + " emitMsg=" + (EmitMsgMax > 0 ? "OK" : "MISS")
                             + " | rp=" + RenderPipelineName()
                             + " | arm refs: load=" + Has(ArmLoadMethod) + " inst=" + Has(ArmInstantiateMethod)
                             + " setSize=" + Has(MainSetStartSize) + " setMat=" + Has(RendSetMaterial)
                             + " sim=" + Has(MainSetSimulationSpace)
                             + " | arms: n=" + ArmsCount.ToString(CultureInfo.InvariantCulture)
                             + " once=" + ArmsOnce
                             + " sizeFloor=" + ArmsSizeFloor.ToString("F3", CultureInfo.InvariantCulture)
                             + " rate=" + ArmsRate.ToString("F3", CultureInfo.InvariantCulture)
                             + " burst=" + ArmsBurst.ToString(CultureInfo.InvariantCulture));

                BeamLog.Info(RefsText39());

                BeamLog.Info(PixRefsText());

                BeamLog.Info(CrashSkipMist.MistRefsText());
            }
            catch (Exception e)
            {
                BeamLog.Warn("patch FAILED: " + e.GetType().Name + ": " + e.Message);
                BeamFuse.Fail("CrashSkipPatch.Install", e);
            }
        }

        private static void Skip(string what, string detail)
        {
            try
            {
                BeamLog.Warn("patch SKIPPED: " + what);
                BeamLog.Warn("  detail: " + detail + "   (vanilla crash behaviour kept; beam feature unaffected)");
            }
            catch (Exception) { }
        }

        private static string ShapeOf(ParameterInfo[] ps)
        {
            try
            {
                string s = "";
                for (int i = 0; i < ps.Length; i++) { if (i > 0) s += ", "; s += ps[i].ParameterType.Name; }
                return s;
            }
            catch (Exception) { return "<err>"; }
        }

        private static string Has(object o) { return o == null ? "MISS" : "OK"; }

        internal static object ResolveAc(object crashPhysics)
        {
            try
            {
                object ac = BeamReflection.GetObject(FAC, crashPhysics);
                if (!BeamReflection.IsDead(ac)) return ac;

                Component c = crashPhysics as Component;
                if (c == null) return null;
                GameObject go = c.gameObject;
                if (BeamReflection.IsDead(go)) return null;
                return go.GetComponent(ObjBaseType);
            }
            catch (Exception) { return null; }
        }

        internal static object ResolveAp(object crashPhysics, object obp)
        {
            try
            {
                object ap = BeamReflection.GetObject(FAp, crashPhysics);
                if (ap != null) return ap;
                if (obp == null) return null;
                if (FAp.FieldType.IsInstanceOfType(obp)) return obp;
                return null;
            }
            catch (Exception) { return null; }
        }

        internal static void RestoreController(object crashPhysics, object ac, object ap)
        {
            try { if (FAC != null && ac != null) FAC.SetValue(crashPhysics, ac); }
            catch (Exception e) { WarnFieldWrite("_ac", e); }

            try { if (FAp != null && ap != null) FAp.SetValue(crashPhysics, ap); }
            catch (Exception e) { WarnFieldWrite("_ap", e); }
        }

        private static void WarnFieldWrite(string field, Exception e)
        {
            try
            {
                if (_warnedFieldWrite) return;
                _warnedFieldWrite = true;
                BeamLog.Warn("crashskip: write " + field + " failed (" + e.GetType().Name
                             + ") - same-frame OnFixedUpdate may log an engine exception");
            }
            catch (Exception) { }
        }

        internal static GameObject FindBlood(object ac)
        {
            try
            {
                GameObject go = AsGameObject(BeamReflection.GetObject(FBloodGo, ac));
                if (!BeamReflection.IsDead(go)) return go;

                if (PsType == null) return null;
                Component c = ac as Component;
                if (c == null) return null;
                Component[] all = c.GetComponentsInChildren(PsType, true);
                if (all == null) return null;
                for (int i = 0; i < all.Length; i++)
                {
                    Component p = all[i];
                    if (BeamReflection.IsDead(p)) continue;
                    string n = null;
                    try { n = p.name; } catch (Exception) { n = null; }
                    if (string.IsNullOrEmpty(n)) continue;
                    if (n.IndexOf(BloodNameHint, StringComparison.OrdinalIgnoreCase) >= 0) return p.gameObject;
                }
            }
            catch (Exception) { }
            return null;
        }

        private static GameObject AsGameObject(object v)
        {
            GameObject g = v as GameObject;
            if (g != null) return g;
            Component c = v as Component;
            if (c != null) return c.gameObject;
            return null;
        }

        internal static Component[] ParticleSystemsOf(GameObject go)
        {
            try
            {
                if (PsType == null || BeamReflection.IsDead(go)) return null;
                return go.GetComponentsInChildren(PsType, true);
            }
            catch (Exception) { return null; }
        }

        internal static int SumParticles(Component[] ps)
        {
            if (ps == null || GetParticleCount == null) return -1;
            int sum = 0;
            try
            {
                for (int i = 0; i < ps.Length; i++)
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    object v = null;
                    try { v = GetParticleCount.Invoke(p, null); } catch (Exception) { v = null; }
                    if (v is int) sum += (int)v;
                }
            }
            catch (Exception) { return -1; }
            return sum;
        }

        internal static int SetLayerRecursive(GameObject go)
        {
            if (BeamReflection.IsDead(go)) return int.MinValue;
            ApplyLayer(go.transform, LayerAboveWater);
            return go.layer;
        }

        private static void ApplyLayer(Transform t, int layer)
        {
            if (t == null) return;
            try
            {
                GameObject g = t.gameObject;
                if (!BeamReflection.IsDead(g)) g.layer = layer;
            }
            catch (Exception) { }

            int n;
            try { n = t.childCount; } catch (Exception) { return; }
            for (int i = 0; i < n; i++)
            {
                Transform c = null;
                try { c = t.GetChild(i); } catch (Exception) { c = null; }
                ApplyLayer(c, layer);
            }
        }

        internal static int AircraftVisibleLayer(object ac, out string vis, out string src)
        {
            vis = "n/a";
            src = "none";
            try
            {
                Component c = ac as Component;
                if (c == null) return int.MinValue;

                Component[] all = null;
                try { all = c.GetComponentsInChildren(typeof(Renderer), true); }
                catch (Exception) { all = null; }

                if (all != null)
                {
                    for (int i = 0; i < all.Length; i++)
                    {
                        try
                        {
                            Renderer r = all[i] as Renderer;
                            if (r == null) continue;
                            if (!r.enabled) continue;
                            GameObject g = r.gameObject;
                            if (BeamReflection.IsDead(g)) continue;
                            vis = r.isVisible ? "True" : "False";
                            src = "model";
                            return g.layer;
                        }
                        catch (Exception) { }
                    }
                }

                GameObject root = null;
                try { root = c.gameObject; } catch (Exception) { root = null; }
                if (!BeamReflection.IsDead(root))
                {
                    src = "root";
                    try { return root.layer; } catch (Exception) { return int.MinValue; }
                }
            }
            catch (Exception) { }
            vis = "n/a";
            src = "none";
            return int.MinValue;
        }

        internal static int ApplyAircraftLayer(GameObject go, int layer)
        {
            if (BeamReflection.IsDead(go)) return int.MinValue;
            try
            {
                ApplyLayer(go.transform, layer);
                return go.layer;
            }
            catch (Exception) { return int.MinValue; }
        }

        internal static int DisableAutoDestroy(GameObject go, bool apply, out string padEnOut)
        {
            padEnOut = "n/a";
            if (PadType == null || BeamReflection.IsDead(go)) return 0;

            Component[] pads = null;
            try { pads = go.GetComponentsInChildren(PadType, true); }
            catch (Exception) { return 0; }
            if (pads == null) return 0;

            if (apply)
            {
                for (int i = 0; i < pads.Length; i++)
                {
                    try
                    {
                        Component c = pads[i];
                        if (BeamReflection.IsDead(c)) continue;
                        Behaviour b = c as Behaviour;
                        if (b == null) continue;
                        b.enabled = false;
                    }
                    catch (Exception) { }
                }
            }

            for (int i = 0; i < pads.Length; i++)
            {
                try
                {
                    Component c = pads[i];
                    if (BeamReflection.IsDead(c)) continue;
                    Behaviour b = c as Behaviour;
                    if (b == null) continue;
                    padEnOut = b.enabled ? "true" : "false";
                    break;
                }
                catch (Exception) { }
            }
            return pads.Length;
        }

        internal static void ForcePlayAll(Component[] ps)
        {
            if (GetPlay == null || ps == null) return;
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    GetPlay.Invoke(p, null);
                }
                catch (Exception) { }
            }
        }

        private static void ResolveAnatomyRefs()
        {
            try
            {
                if (PsType == null) return;

                PsGetMain     = BeamReflection.DeclaredMethod(PsType, "get_" + PNMain, 0);
                PsGetEmission = BeamReflection.DeclaredMethod(PsType, "get_" + PNEmission, 0);
                PsGetRenderer = BeamReflection.DeclaredMethod(PsType, "get_" + PNRenderer, 0);
                PsEmit        = BeamReflection.DeclaredMethod(PsType, "Emit", 1);

                PsGetIsPlaying = BeamReflection.DeclaredMethod(PsType, "get_" + PNIsPlaying, 0);
                PsGetIsPaused  = BeamReflection.DeclaredMethod(PsType, "get_" + PNIsPaused, 0);
                PsGetIsStopped = BeamReflection.DeclaredMethod(PsType, "get_" + PNIsStopped, 0);
                if (GetParticleCount == null) GetParticleCount = BeamReflection.DeclaredMethod(PsType, "get_" + PNParticleCount, 0);

                Type mainType = PsGetMain == null ? null : PsGetMain.ReturnType;
                if (mainType != null)
                {
                    MainGetDuration        = BeamReflection.DeclaredMethod(mainType, "get_" + PNDuration, 0);
                    MainGetLoop            = BeamReflection.DeclaredMethod(mainType, "get_" + PNLoop, 0);
                    MainGetPlayOnAwake     = BeamReflection.DeclaredMethod(mainType, "get_" + PNPlayOnAwake, 0);
                    MainGetMaxParticles    = BeamReflection.DeclaredMethod(mainType, "get_" + PNMaxParticles, 0);
                    MainSetMaxParticles    = BeamReflection.DeclaredMethod(mainType, "set_" + PNMaxParticles, 1);
                    MainGetStartLifetime   = BeamReflection.DeclaredMethod(mainType, "get_" + PNStartLifetime, 0);
                    MainGetStartSize       = BeamReflection.DeclaredMethod(mainType, "get_" + PNStartSize, 0);
                    MainGetStartSpeed      = BeamReflection.DeclaredMethod(mainType, "get_" + PNStartSpeed, 0);
                    MainGetGravityModifier = BeamReflection.DeclaredMethod(mainType, "get_" + PNGravityModifier, 0);
                    MainGetSimulationSpace = BeamReflection.DeclaredMethod(mainType, "get_" + PNSimulationSpace, 0);
                }

                Type emType = PsGetEmission == null ? null : PsGetEmission.ReturnType;
                if (emType != null)
                {
                    EmGetEnabled     = BeamReflection.DeclaredMethod(emType, "get_" + PNEnabled, 0);
                    EmSetEnabled     = BeamReflection.DeclaredMethod(emType, "set_" + PNEnabled, 1);
                    EmGetRateOverTime = BeamReflection.DeclaredMethod(emType, "get_" + PNRateOverTime, 0);
                    EmSetRateOverTime = BeamReflection.DeclaredMethod(emType, "set_" + PNRateOverTime, 1);
                    EmGetBurstCount  = BeamReflection.DeclaredMethod(emType, "get_" + PNBurstCount, 0);
                }

                Type curveType = EmGetRateOverTime == null ? null : EmGetRateOverTime.ReturnType;
                if (curveType == null && MainGetStartLifetime != null) curveType = MainGetStartLifetime.ReturnType;
                if (curveType != null)
                {
                    CurveGetMode     = BeamReflection.DeclaredMethod(curveType, "get_" + PNMode, 0);
                    CurveGetConstant = BeamReflection.DeclaredMethod(curveType, "get_" + PNConstant, 0);
                    CurveEvaluate    = BeamReflection.DeclaredMethod(curveType, "Evaluate", 1);
                }

                PsRendererType = BeamReflection.Type(TNParticleSystemRenderer);
                if (PsRendererType != null)
                {
                    RendGetEnabled        = BeamReflection.Method(PsRendererType, "get_" + PNEnabled);
                    RendGetIsVisible      = BeamReflection.Method(PsRendererType, "get_" + PNIsVisible);
                    RendGetSharedMaterial = BeamReflection.Method(PsRendererType, "get_" + PNSharedMaterial);
                }
            }
            catch (Exception) { }
        }

        private static object CallOrNull(MethodInfo m, object instance)
        {
            if (m == null || instance == null) return null;
            try { return m.Invoke(instance, null); }
            catch (Exception) { return null; }
        }

        private static string BoolText(object v)
        {
            if (v is bool) return ((bool)v) ? "True" : "False";
            return "n/a";
        }

        private static string IntText(object v)
        {
            if (v is int) return ((int)v).ToString(CultureInfo.InvariantCulture);
            return "n/a";
        }

        private static string FloatText(object v)
        {
            if (v is float) return ((float)v).ToString("F3", CultureInfo.InvariantCulture);
            return "n/a";
        }

        private static string EnumText(object v)
        {
            try
            {
                if (v == null) return "n/a";
                string s = v.ToString();
                return string.IsNullOrEmpty(s) ? "n/a" : s;
            }
            catch (Exception) { return "n/a"; }
        }

        private static string CurveText(object curve)
        {
            if (curve == null) return "n/a";
            string modeName = EnumText(CallOrNull(CurveGetMode, curve));
            if (modeName == "n/a") return "n/a";

            float val = 0f;
            bool got = false;
            if (string.Equals(modeName, "Constant", StringComparison.Ordinal))
            {
                object c = CallOrNull(CurveGetConstant, curve);
                if (c is float) { val = (float)c; got = true; }
            }
            if (!got && CurveEvaluate != null)
            {
                try
                {
                    object e = CurveEvaluate.Invoke(curve, new object[] { 0f });
                    if (e is float) { val = (float)e; got = true; }
                }
                catch (Exception) { }
            }
            if (!got) return "n/a";
            return modeName + ":" + val.ToString("F3", CultureInfo.InvariantCulture);
        }

        private static object RendererOf(Component p, out string via)
        {
            via = "none";
            try
            {
                if (p == null || BeamReflection.IsDead(p)) return null;
                if (PsGetRenderer != null)
                {
                    try
                    {
                        object r = PsGetRenderer.Invoke(p, null);
                        if (r != null) { via = "get_renderer"; return r; }
                    }
                    catch (Exception) { }
                }
                if (PsRendererType == null) return null;
                object r2 = p.GetComponent(PsRendererType);
                via = r2 == null ? "none" : "GetComponent";
                return r2;
            }
            catch (Exception) { return null; }
        }

        private static string MaterialText(object mat)
        {
            try
            {
                Material m = mat as Material;
                if (m == null) return "n/a";
                Shader sh = m.shader;
                if (sh == null) return "n/a";
                return S(sh.name);
            }
            catch (Exception) { return "n/a"; }
        }

        internal static void LogAnatomy(Component[] ps)
        {
            try
            {
                int n = ps == null ? 0 : ps.Length;
                if (n == 0) { LogAnatomyLine("ps=0/0"); return; }

                for (int i = 0; i < n; i++)
                {
                    string body = null;
                    try { body = AnatomyOf(ps[i], i + 1, n); }
                    catch (Exception) { body = null; }
                    if (string.IsNullOrEmpty(body))
                        body = "ps=" + (i + 1).ToString(CultureInfo.InvariantCulture) + "/"
                                      + n.ToString(CultureInfo.InvariantCulture);
                    LogAnatomyLine(body);
                }
            }
            catch (Exception) { }
        }

        private static void LogAnatomyLine(string body)
        {
            try { BeamLog.Info("crashskip anat: " + body); }
            catch (Exception) { }
        }

        private static string AnatomyOf(Component p, int idx, int total)
        {
            string line = "ps=" + idx.ToString(CultureInfo.InvariantCulture)
                        + "/" + total.ToString(CultureInfo.InvariantCulture);
            try
            {
                string nm = null;
                try { nm = p == null ? null : p.name; } catch (Exception) { nm = null; }
                line += " name=" + S(nm);

                GameObject go = null;
                try { go = p == null ? null : p.gameObject; } catch (Exception) { go = null; }
                line += " act=" + ActiveOf(go);

                object em = CallOrNull(PsGetEmission, p);
                line += " em.en=" + BoolText(CallOrNull(EmGetEnabled, em));
                line += " em.rate=" + CurveText(CallOrNull(EmGetRateOverTime, em));
                line += " em.burstCnt=" + IntText(CallOrNull(EmGetBurstCount, em));

                object mn = CallOrNull(PsGetMain, p);
                line += " main.dur=" + FloatText(CallOrNull(MainGetDuration, mn));
                line += " main.loop=" + BoolText(CallOrNull(MainGetLoop, mn));
                line += " main.poa=" + BoolText(CallOrNull(MainGetPlayOnAwake, mn));
                line += " main.max=" + IntText(CallOrNull(MainGetMaxParticles, mn));
                line += " main.life=" + CurveText(CallOrNull(MainGetStartLifetime, mn));
                line += " main.size=" + CurveText(CallOrNull(MainGetStartSize, mn));
                line += " main.speed=" + CurveText(CallOrNull(MainGetStartSpeed, mn));
                line += " main.grav=" + CurveText(CallOrNull(MainGetGravityModifier, mn));
                line += " main.sim=" + EnumText(CallOrNull(MainGetSimulationSpace, mn));

                line += " playing=" + BoolText(CallOrNull(PsGetIsPlaying, p));
                line += " paused=" + BoolText(CallOrNull(PsGetIsPaused, p));
                line += " stopped=" + BoolText(CallOrNull(PsGetIsStopped, p));
                line += " cnt=" + IntText(CallOrNull(GetParticleCount, p));

                string rendVia = "none";
                object rd = RendererOf(p, out rendVia);
                line += " rend.en=" + BoolText(CallOrNull(RendGetEnabled, rd));
                line += " rend.vis=" + BoolText(CallOrNull(RendGetIsVisible, rd));
                line += " rend.mat=" + MaterialText(CallOrNull(RendGetSharedMaterial, rd));
                line += " rend.via=" + S(rendVia) + " rend.type=" + TypeNameOf(rd);
            }
            catch (Exception) { }
            return line;
        }

        internal static string RaiseMaxParticles(Component[] ps)
        {
            string outStr = "n/a";
            if (ps == null) return outStr;
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    if (PsGetMain == null || MainGetMaxParticles == null) continue;

                    object mn = PsGetMain.Invoke(p, null);
                    object curBox = CallOrNull(MainGetMaxParticles, mn);
                    if (!(curBox is int)) continue;
                    int cur = (int)curBox;

                    if (cur < MaxParticlesFloor && MainSetMaxParticles != null)
                        MainSetMaxParticles.Invoke(mn, new object[] { MaxParticlesFloor });

                    object mn2 = PsGetMain.Invoke(p, null);
                    object back = CallOrNull(MainGetMaxParticles, mn2);
                    if (!(back is int)) continue;
                    if (outStr == "n/a") outStr = ((int)back).ToString(CultureInfo.InvariantCulture);
                }
                catch (Exception) { }
            }
            return outStr;
        }

        internal static string ForceRate(Component[] ps)
        {
            string outStr = "n/a";
            if (ps == null) return outStr;
            if (PsGetEmission == null || EmGetEnabled == null || EmSetEnabled == null
                || EmGetRateOverTime == null || EmSetRateOverTime == null) return outStr;

            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;

                    object em = PsGetEmission.Invoke(p, null);
                    if (em == null) continue;
                    EmSetEnabled.Invoke(em, new object[] { true });

                    Type curveType = EmGetRateOverTime.ReturnType;
                    if (curveType == null) continue;
                    object curve = Activator.CreateInstance(curveType, new object[] { ForcedRate });
                    EmSetRateOverTime.Invoke(em, new object[] { curve });

                    object em2 = PsGetEmission.Invoke(p, null);
                    string s = BoolText(CallOrNull(EmGetEnabled, em2))
                             + ":" + CurveText(CallOrNull(EmGetRateOverTime, em2));
                    if (outStr == "n/a") outStr = s;
                }
                catch (Exception) { }
            }
            return outStr;
        }

        private static int MaxOf(Component p)
        {
            try
            {
                object mn = CallOrNull(PsGetMain, p);
                object v = CallOrNull(MainGetMaxParticles, mn);
                if (v is int) return (int)v;
            }
            catch (Exception) { }
            return 0;
        }

        internal static string BurstEmit(Component[] ps)
        {
            if (GetParticleCount == null) return "n/a";
            if (PsEmit == null || BurstEmitCount <= 0) return "off";

            int sum = 0;
            bool threw = false;
            string msg = null;
            if (ps != null)
            {
                for (int i = 0; i < ps.Length; i++)
                {
                    try
                    {
                        Component p = ps[i];
                        if (BeamReflection.IsDead(p)) continue;

                        object beforeBox = GetParticleCount.Invoke(p, null);
                        if (!(beforeBox is int)) { threw = true; continue; }
                        int before = (int)beforeBox;

                        int n = BurstEmitCount;
                        int cap = MaxOf(p);
                        if (cap > 0 && n > cap) n = cap;

                        PsEmit.Invoke(p, new object[] { n });

                        object afterBox = GetParticleCount.Invoke(p, null);
                        if (!(afterBox is int)) { threw = true; continue; }
                        sum += (int)afterBox - before;
                    }
                    catch (Exception e) { threw = true; if (msg == null) msg = Sanitize(e.GetType().Name + ":" + e.Message); }
                }
            }
            if (threw)
            {
                if (EmitMsgMax > 0 && !string.IsNullOrEmpty(msg)) return "ERR:" + msg;
                return "ERR";
            }
            return sum.ToString(CultureInfo.InvariantCulture);
        }

        internal static string S(string s)
        {
            if (s == null) return "<null>";
            return s.Length == 0 ? "<empty>" : s;
        }

        internal static string V(Vector3 v)
        {
            return v.x.ToString("F3", CultureInfo.InvariantCulture) + ","
                 + v.y.ToString("F3", CultureInfo.InvariantCulture) + ","
                 + v.z.ToString("F3", CultureInfo.InvariantCulture);
        }

        internal static string ActiveOf(GameObject go)
        {
            try
            {
                if (BeamReflection.IsDead(go)) return "n/a";
                return go.activeInHierarchy ? "True" : "False";
            }
            catch (Exception) { return "n/a"; }
        }

        internal static string Paren(GameObject go)
        {
            try
            {
                if (BeamReflection.IsDead(go)) return "<none>";
                Transform pt = go.transform.parent;
                if (pt == null) return "<root>";
                return S(pt.name);
            }
            catch (Exception) { return "<none>"; }
        }

        internal static string IdentityHead(string ini, string folder)
        {
            return "ini=" + S(ini) + " folder=" + S(folder);
        }

        internal static bool NameFallback(object ac)
        {
            try
            {
                UnityEngine.Object uo = ac as UnityEngine.Object;
                if (uo == null) return false;
                string n = uo.name;
                return !string.IsNullOrEmpty(n) && n.IndexOf(ININame, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch (Exception) { return false; }
        }

        private static void ResolveFxObserveRefs()
        {
            try
            {
                if (PsType == null) return;

                PsGetParticles = BeamReflection.DeclaredMethod(PsType, PNGetParticles, 1);
                try { PsParticleType = PsType.GetNestedType("Particle"); } catch (Exception) { PsParticleType = null; }
                if (PsParticleType != null)
                {
                    try { ParticlePos = (MemberInfo)PsParticleType.GetProperty(PNPosition) ?? (MemberInfo)PsParticleType.GetField(PNPosition); }
                    catch (Exception) { ParticlePos = null; }
                }

                Type mainType = PsGetMain == null ? null : PsGetMain.ReturnType;
                if (mainType != null)
                    MainGetCustomSimSpace = BeamReflection.DeclaredMethod(mainType, "get_" + PNCustomSimSpace, 0);

                if (PsRendererType != null)
                {
                    RendGetForceRenderingOff = BeamReflection.Method(PsRendererType, "get_" + PNForceRenderingOff);
                    RendGetBounds            = BeamReflection.Method(PsRendererType, "get_" + PNBounds);
                    RendGetRenderMode        = BeamReflection.Method(PsRendererType, "get_" + PNRenderMode);
                    RendGetMesh              = BeamReflection.Method(PsRendererType, "get_" + PNMesh);
                }
            }
            catch (Exception) { }
        }

        private static void ResolveArmRefs()
        {
            try
            {
                Type mainType = PsGetMain == null ? null : PsGetMain.ReturnType;
                if (mainType != null)
                {
                    MainSetStartSize       = BeamReflection.DeclaredMethod(mainType, "set_" + PNStartSize, 1);
                    MainSetSimulationSpace = BeamReflection.DeclaredMethod(mainType, "set_" + PNSimulationSpace, 1);
                }
                if (PsRendererType != null)
                {
                    RendGetMaterial = BeamReflection.Method(PsRendererType, "get_" + PNMaterial);
                    RendSetMaterial = BeamReflection.Method(PsRendererType, "set_" + PNMaterial);
                }
                try
                {
                    ArmLoadMethod = typeof(UnityEngine.Resources).GetMethod(MNLoad, new Type[] { typeof(string) });
                }
                catch (Exception) { ArmLoadMethod = null; }
                try
                {
                    ArmInstantiateMethod = typeof(UnityEngine.Object).GetMethod(
                        MNInstantiate,
                        new Type[] { typeof(UnityEngine.Object), typeof(Vector3), typeof(Quaternion) });
                }
                catch (Exception) { ArmInstantiateMethod = null; }
            }
            catch (Exception) { }
        }

        internal static string CamRefsText()
        {
            try
            {
                Camera[] probe = Camera.allCameras;
                return probe == null ? "MISS" : "OK";
            }
            catch (Exception) { return "MISS"; }
        }

        internal static string RenderPipelineName()
        {
            try
            {
                object rp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
                if (rp == null) return "<null>";
                Type t = rp.GetType();
                return t == null ? "n/a" : S(t.Name);
            }
            catch (Exception) { return "n/a"; }
        }

        private static Component FirstAlive(Component[] ps)
        {
            if (ps == null) return null;
            for (int i = 0; i < ps.Length; i++)
            {
                Component p = ps[i];
                if (!BeamReflection.IsDead(p)) return p;
            }
            return null;
        }

        private static string TypeNameOf(object o)
        {
            try
            {
                if (o == null) return "<null>";
                Type t = o.GetType();
                return t == null ? "n/a" : S(t.Name);
            }
            catch (Exception) { return "n/a"; }
        }

        private static string BoundsText(Bounds b)
        {
            try
            {
                return b.center.x.ToString("F1", CultureInfo.InvariantCulture) + ","
                     + b.center.y.ToString("F1", CultureInfo.InvariantCulture) + ","
                     + b.center.z.ToString("F1", CultureInfo.InvariantCulture) + ":"
                     + b.extents.x.ToString("F1", CultureInfo.InvariantCulture) + ","
                     + b.extents.y.ToString("F1", CultureInfo.InvariantCulture) + ","
                     + b.extents.z.ToString("F1", CultureInfo.InvariantCulture);
            }
            catch (Exception) { return "n/a"; }
        }

        private static string CustomSimSpaceText(Component p)
        {
            if (p == null || MainGetCustomSimSpace == null) return "n/a";
            object mn = CallOrNull(PsGetMain, p);
            if (mn == null) return "n/a";
            object v = null;
            try { v = MainGetCustomSimSpace.Invoke(mn, null); }
            catch (Exception) { return "n/a"; }
            if (v == null) return "<null>";
            if (BeamReflection.IsDead(v)) return "dead";
            try
            {
                Transform t = v as Transform;
                if (t == null) return S(BeamReflection.NameOrNull(v));
                return S(t.name) + ":" + ActiveOf(t.gameObject) + ":" + V(t.position);
            }
            catch (Exception) { return S(BeamReflection.NameOrNull(v)); }
        }

        private static string ParticlePosText(Component p)
        {
            if (p == null || PProbeCount <= 0 || PsGetParticles == null || PsParticleType == null || ParticlePos == null)
                return "n/a";
            try
            {
                Array arr = Array.CreateInstance(PsParticleType, PProbeCount);
                if (arr == null) return "n/a";
                object got = PsGetParticles.Invoke(p, new object[] { arr });
                int n = got is int ? (int)got : 0;
                if (n > arr.Length) n = arr.Length;

                string s = n.ToString(CultureInfo.InvariantCulture) + "/" + PProbeCount.ToString(CultureInfo.InvariantCulture);
                for (int i = 0; i < n; i++)
                {
                    object pos = ParticlePosValue(arr.GetValue(i));
                    if (!(pos is Vector3)) continue;
                    Vector3 v = (Vector3)pos;
                    s += ";" + v.x.ToString("F1", CultureInfo.InvariantCulture)
                             + "," + v.y.ToString("F1", CultureInfo.InvariantCulture)
                             + "," + v.z.ToString("F1", CultureInfo.InvariantCulture);
                }
                return s;
            }
            catch (Exception) { return "n/a"; }
        }

        private static object ParticlePosValue(object particle)
        {
            try
            {
                PropertyInfo pi = ParticlePos as PropertyInfo;
                if (pi != null) return pi.GetValue(particle, null);
                FieldInfo fi = ParticlePos as FieldInfo;
                if (fi != null) return fi.GetValue(particle);
            }
            catch (Exception) { }
            return null;
        }

        internal static string FxProbeFields(Component[] ps)
        {
            string vis = "n/a", ro = "n/a", mode = "n/a", mesh = "n/a", bnd = "n/a", csim = "n/a", ppos = "n/a";
            try
            {
                Component p = FirstAlive(ps);
                if (p != null)
                {
                    object rd = RendererOf(p, out _);
                    Renderer r = rd as Renderer;
                    if (r != null)
                    {
                        try { vis = r.isVisible ? "True" : "False"; } catch (Exception) { }
                        if (RendGetForceRenderingOff != null)
                        { try { ro = BoolText(RendGetForceRenderingOff.Invoke(r, null)); } catch (Exception) { } }
                        mode = EnumText(CallOrNull(RendGetRenderMode, r));
                        if (RendGetMesh != null)
                        {
                            try
                            {
                                object mo = RendGetMesh.Invoke(r, null);
                                mesh = mo == null ? "<null>" : BeamReflection.NameOrNull(mo);
                            }
                            catch (Exception) { }
                        }
                        object bo = CallOrNull(RendGetBounds, r);
                        if (bo is Bounds) bnd = BoundsText((Bounds)bo);
                    }
                    csim = CustomSimSpaceText(p);
                    ppos = ParticlePosText(p);
                }
            }
            catch (Exception) { }
            return FxObserve
                 ? " vis=" + vis + " ro=" + ro + " mode=" + mode + " mesh=" + mesh
                            + " bnd=" + bnd + " csim=" + csim + " ppos=" + ppos
                 : "";
        }

        internal static string AircraftAnchorText(int alLayer, string avis, string asrc)
        {
            return FxObserve
                 ? " alayer=" + (alLayer == int.MinValue ? "n/a" : alLayer.ToString(CultureInfo.InvariantCulture))
                              + " avis=" + S(avis)
                              + " asrc=" + S(asrc)
                 : "";
        }

        internal static string CamLineBody(int kill, GameObject go, Component[] ps, int layer)
        {
            Bounds bnd = new Bounds();
            bool hasBnd = false;
            string refKind = "root";
            Vector3 refPt = Vector3.zero;
            try
            {
                Component p = FirstAlive(ps);
                if (p != null)
                {
                    object rd = RendererOf(p, out _);
                    Renderer r = rd as Renderer;
                    if (r != null)
                    {
                        object bo = CallOrNull(RendGetBounds, r);
                        if (bo is Bounds) { bnd = (Bounds)bo; hasBnd = true; }
                    }
                }
            }
            catch (Exception) { }
            if (hasBnd) { refPt = bnd.center; refKind = "bnd"; }
            else { try { if (!BeamReflection.IsDead(go)) refPt = go.transform.position; } catch (Exception) { } }

            string segs = "";
            int total = 0, shown = 0;
            try
            {
                Camera[] cams = Camera.allCameras;
                if (cams != null)
                {
                    total = cams.Length;
                    for (int i = 0; i < cams.Length && shown < 6; i++)
                    {
                        Camera cam = cams[i];
                        if (cam == null) continue;
                        string seg = null;
                        try { seg = CameraSeg(cam, layer, refPt, bnd, hasBnd); }
                        catch (Exception) { seg = null; }
                        if (string.IsNullOrEmpty(seg)) continue;
                        if (segs.Length > 0) segs += " ";
                        segs += seg;
                        shown++;
                    }
                }
            }
            catch (Exception) { }

            string txt = "kill=" + kill.ToString(CultureInfo.InvariantCulture)
                       + " layer=" + (layer == int.MinValue ? "n/a" : layer.ToString(CultureInfo.InvariantCulture))
                       + " ref=" + refKind
                       + " n=" + total.ToString(CultureInfo.InvariantCulture)
                       + " | " + segs;
            if (total > shown) txt += " +" + (total - shown).ToString(CultureInfo.InvariantCulture);
            return txt;
        }

        private static string CameraSeg(Camera cam, int layer, Vector3 refPt, Bounds bnd, bool hasBnd)
        {
            int mask = cam.cullingMask;
            bool inMask = layer != int.MinValue && layer >= 0 && layer < 32 && (mask & (1 << layer)) != 0;

            Vector3 vp = cam.WorldToViewportPoint(refPt);
            bool on = vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;

            string cd = "n/a";
            try
            {
                float[] cds = cam.layerCullDistances;
                if (cds != null && layer >= 0 && layer < cds.Length)
                    cd = cds[layer].ToString("F1", CultureInfo.InvariantCulture);
            }
            catch (Exception) { cd = "n/a"; }

            string px = "n/a";
            if (hasBnd && vp.z > 0f)
            {
                try
                {
                    float h = bnd.size.y;
                    float denom = 2f * vp.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                    if (denom > 0f && h > 0f) px = (h / denom * cam.pixelHeight).ToString("F1", CultureInfo.InvariantCulture);
                }
                catch (Exception) { px = "n/a"; }
            }

            string nm = null;
            try { nm = cam.name; } catch (Exception) { nm = null; }
            return S(nm)
                 + ":dep=" + ((int)cam.depth).ToString(CultureInfo.InvariantCulture)
                 + ":m=0x" + mask.ToString("X", CultureInfo.InvariantCulture)
                 + ":in=" + (inMask ? "T" : "F")
                 + ":mn=" + (string.Equals(nm, "MainCamera", StringComparison.Ordinal) ? "T" : "F")
                 + ":on=" + (on ? "T" : "F")
                 + ":vp=" + vp.x.ToString("F2", CultureInfo.InvariantCulture) + ","
                           + vp.y.ToString("F2", CultureInfo.InvariantCulture) + ","
                           + vp.z.ToString("F2", CultureInfo.InvariantCulture)
                 + ":cd=" + cd
                 + ":px=" + px;
        }

        private static string Sanitize(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s)) return "<empty>";
                string o = "";
                for (int i = 0; i < s.Length; i++)
                {
                    char ch = s[i];
                    if (ch == '\r' || ch == '\n' || ch == '\t') { o += '_'; continue; }
                    o += char.IsWhiteSpace(ch) ? '_' : ch;
                }
                if (EmitMsgMax > 0 && o.Length > EmitMsgMax) o = o.Substring(0, EmitMsgMax);
                return o;
            }
            catch (Exception) { return "<err>"; }
        }

        internal static string F1(float v) { return v.ToString("F1", CultureInfo.InvariantCulture); }

        internal static string F3(float v) { return v.ToString("F3", CultureInfo.InvariantCulture); }

        internal static string LayerText(int layer)
        {
            return layer == int.MinValue ? "n/a" : layer.ToString(CultureInfo.InvariantCulture);
        }

        internal static string ErrText(Exception e)
        {
            try
            {
                if (e == null) return "none";
                return "ERR:" + Sanitize(e.GetType().Name);
            }
            catch (Exception) { return "ERR:Unknown"; }
        }

        internal static bool InView(Camera cam, Vector3 p)
        {
            try
            {
                if (cam == null) return false;
                Vector3 vp = cam.WorldToViewportPoint(p);
                return vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
            }
            catch (Exception) { return false; }
        }

        private static bool TryCurveValue(object curve, out float val)
        {
            val = 0f;
            try
            {
                if (curve == null) return false;
                string modeName = EnumText(CallOrNull(CurveGetMode, curve));
                if (string.Equals(modeName, "Constant", StringComparison.Ordinal))
                {
                    object c = CallOrNull(CurveGetConstant, curve);
                    if (c is float) { val = (float)c; return true; }
                    return false;
                }
                if (CurveEvaluate != null)
                {
                    object e = CurveEvaluate.Invoke(curve, new object[] { 0f });
                    if (e is float) { val = (float)e; return true; }
                }
            }
            catch (Exception) { }
            return false;
        }

        internal static string MaxParticlesBefore(Component[] ps)
        {
            if (ps == null) return "n/a";
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    object v = CallOrNull(MainGetMaxParticles, CallOrNull(PsGetMain, p));
                    if (v is int) return ((int)v).ToString(CultureInfo.InvariantCulture);
                }
                catch (Exception) { }
            }
            return "n/a";
        }

        internal static string RaiseStartSize(Component[] ps)
        {
            string before = "n/a", after = "n/a";
            if (ps == null) return before + "->" + after;
            float floor = ArmsSizeFloor;
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    object mn = CallOrNull(PsGetMain, p);
                    if (mn == null) continue;

                    object cur = CallOrNull(MainGetStartSize, mn);
                    string modeName = EnumText(CallOrNull(CurveGetMode, cur));
                    float v0; bool ok0 = TryCurveValue(cur, out v0);
                    if (before == "n/a") before = ok0 ? F3(v0) : "n/a";

                    bool need = floor > 0f && MainSetStartSize != null && MainGetStartSize != null
                                && (!ok0 || !string.Equals(modeName, "Constant", StringComparison.Ordinal) || v0 < floor);
                    if (need)
                    {
                        Type ct = MainGetStartSize.ReturnType;
                        if (ct != null)
                        {
                            object curve = Activator.CreateInstance(ct, new object[] { floor });
                            MainSetStartSize.Invoke(mn, new object[] { curve });
                        }
                    }

                    object mn2 = CallOrNull(PsGetMain, p);
                    float v1; bool ok1 = TryCurveValue(CallOrNull(MainGetStartSize, mn2), out v1);
                    if (after == "n/a") after = ok1 ? F3(v1) : "n/a";
                }
                catch (Exception) { }
            }
            return before + "->" + after;
        }

        internal static string ArmsForceRate(Component[] ps, float rate)
        {
            if (ps == null) return "n/a";
            if (PsGetEmission == null || EmGetEnabled == null || EmSetEnabled == null
                || EmGetRateOverTime == null || EmSetRateOverTime == null) return "n/a";
            Component p = FirstAlive(ps);
            if (p == null) return "n/a";
            try
            {
                object em = PsGetEmission.Invoke(p, null);
                if (em == null) return "n/a";
                EmSetEnabled.Invoke(em, new object[] { true });
                Type curveType = EmGetRateOverTime.ReturnType;
                if (curveType == null) return "n/a";
                object curve = Activator.CreateInstance(curveType, new object[] { rate });
                EmSetRateOverTime.Invoke(em, new object[] { curve });

                object em2 = PsGetEmission.Invoke(p, null);
                return BoolText(CallOrNull(EmGetEnabled, em2))
                     + ":" + CurveText(CallOrNull(EmGetRateOverTime, em2));
            }
            catch (Exception) { return "n/a"; }
        }

        internal static string ArmsBurstEmit(Component[] ps, int count)
        {
            if (GetParticleCount == null) return "n/a";
            if (PsEmit == null || count <= 0) return "off";
            Component p = FirstAlive(ps);
            if (p == null) return "n/a";
            try
            {
                object beforeBox = GetParticleCount.Invoke(p, null);
                if (!(beforeBox is int)) return "ERR";
                int before = (int)beforeBox;

                int n = count;
                int cap = MaxOf(p);
                if (cap > 0 && n > cap) n = cap;

                PsEmit.Invoke(p, new object[] { n });

                object afterBox = GetParticleCount.Invoke(p, null);
                if (!(afterBox is int)) return "ERR";
                return ((int)afterBox - before).ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception e)
            {
                if (EmitMsgMax > 0)
                {
                    string msg = Sanitize(e.GetType().Name + ":" + e.Message);
                    if (!string.IsNullOrEmpty(msg)) return "ERR:" + msg;
                }
                return "ERR";
            }
        }

        internal static string ArmsSetSimWorld(Component[] ps)
        {
            string before = "n/a", after = "n/a";
            if (ps == null || PsGetMain == null || MainGetSimulationSpace == null)
                return before + "->" + after;
            Type enumType = MainGetSimulationSpace.ReturnType;
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    object mn = CallOrNull(PsGetMain, p);
                    if (mn == null) continue;
                    if (before == "n/a") before = EnumText(CallOrNull(MainGetSimulationSpace, mn));

                    if (MainSetSimulationSpace != null && enumType != null)
                    {
                        object world = null;
                        try { world = Enum.Parse(enumType, PNSimSpaceWorld); } catch (Exception) { world = null; }
                        if (world != null) MainSetSimulationSpace.Invoke(mn, new object[] { world });
                    }

                    object mn2 = CallOrNull(PsGetMain, p);
                    if (after == "n/a") after = EnumText(CallOrNull(MainGetSimulationSpace, mn2));
                }
                catch (Exception) { }
            }
            return before + "->" + after;
        }

        internal static string SimSpaceText(Component[] ps)
        {
            try
            {
                Component p = FirstAlive(ps);
                if (p == null) return "n/a";
                return EnumText(CallOrNull(MainGetSimulationSpace, CallOrNull(PsGetMain, p)));
            }
            catch (Exception) { return "n/a"; }
        }

        internal static void ArmRenderFlags(Component[] ps, out string ro, out string mode, out string vis)
        {
            ro = "n/a"; mode = "n/a"; vis = "n/a";
            try
            {
                Component p = FirstAlive(ps);
                if (p == null) return;
                string via;
                Renderer r = RendererOf(p, out via) as Renderer;
                if (r == null) return;
                try { vis = r.isVisible ? "True" : "False"; } catch (Exception) { }
                ro = BoolText(CallOrNull(RendGetForceRenderingOff, r));
                mode = EnumText(CallOrNull(RendGetRenderMode, r));
            }
            catch (Exception) { }
        }

        internal static void ArmPixelAndBounds(Component[] ps, Camera cam, out string bnd, out string px)
        {
            bnd = "n/a"; px = "n/a";
            try
            {
                Component p = FirstAlive(ps);
                if (p == null) return;
                string via;
                Renderer r = RendererOf(p, out via) as Renderer;
                if (r == null) return;
                object bo = CallOrNull(RendGetBounds, r);
                if (!(bo is Bounds)) return;
                Bounds b = (Bounds)bo;
                bnd = "(" + F1(b.center.x) + "," + F1(b.center.y) + "," + F1(b.center.z)
                        + "|" + F1(b.size.x) + "," + F1(b.size.y) + "," + F1(b.size.z) + ")";

                if (cam == null) return;
                Vector3 vp = cam.WorldToViewportPoint(b.center);
                float h = b.size.y;
                float denom = 2f * vp.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                if (denom > 0f && h > 0f) px = F1(h / denom * cam.pixelHeight);
            }
            catch (Exception) { }
        }

        internal static void ArmMaterialOverride(Component[] ps, bool overrideUw, List<Material> mats,
                                                 out string matName, out int matN,
                                                 out string uwBefore, out string uwAfter)
        {
            matName = "n/a"; matN = 0; uwBefore = "n/a"; uwAfter = "n/a";
            if (ps == null) return;
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    string via;
                    Renderer r = RendererOf(p, out via) as Renderer;
                    if (r == null) continue;

                    Material shared = CallOrNull(RendGetSharedMaterial, r) as Material;
                    if (shared == null) continue;
                    if (matName == "n/a") { try { matName = S(shared.name); } catch (Exception) { } }

                    if (!overrideUw)
                    {
                        if (shared.HasProperty(PNUnderwater))
                        {
                            float v = shared.GetFloat(PNUnderwater);
                            if (uwBefore == "n/a") { uwBefore = F3(v); uwAfter = F3(v); }
                        }
                        continue;
                    }

                    if (!shared.HasProperty(PNUnderwater)) continue;
                    float v0 = shared.GetFloat(PNUnderwater);
                    if (uwBefore == "n/a") uwBefore = F3(v0);
                    if (RendSetMaterial == null)
                    {
                        if (uwAfter == "n/a") uwAfter = F3(v0);
                        continue;
                    }

                    Material inst = new Material(shared);
                    inst.SetFloat(PNUnderwater, ArmsUnderwaterValue);
                    RendSetMaterial.Invoke(r, new object[] { inst });

                    Material back = CallOrNull(RendGetMaterial, r) as Material;
                    if (uwAfter == "n/a")
                    {
                        float v1 = back != null ? back.GetFloat(PNUnderwater) : inst.GetFloat(PNUnderwater);
                        uwAfter = F3(v1);
                    }
                    if (mats != null) mats.Add(inst);
                    matN++;
                }
                catch (Exception) { }
            }
        }
    }

    public static class FixedWingCrashInitPatch
    {
        private static bool _warned;

        private static void WarnForce(string what, Exception e)
        {
            try
            {
                BeamLog.Warn("crashskip: force-emit " + what + " failed (continuing): "
                             + e.GetType().Name + ": " + e.Message);
            }
            catch (Exception) { }
        }

        public static bool Prefix(object __instance)
        {
            try
            {
                if (!CrashSkipPatch.Ready) return true;
                if (__instance == null) return true;

                object ac = CrashSkipPatch.ResolveAc(__instance);

                object obp = BeamReflection.GetObject(CrashSkipPatch.FObp, ac);
                string ini = BeamReflection.GetString(CrashSkipPatch.FIniName, obp);
                string folder = BeamReflection.GetString(CrashSkipPatch.FIniFolder, obp);
                string head = CrashSkipPatch.IdentityHead(ini, folder);

                bool hit = BeamReflection.IsWhaleVehicle(ini)
                        && string.Equals(folder, CrashSkipPatch.INIFolder, StringComparison.Ordinal);
                if (!hit && CrashSkipPatch.EnableNameFallback)
                {
                    hit = CrashSkipPatch.NameFallback(ac);
                    if (hit) head += " fallback=name";
                }

                if (!hit)
                {
                    BeamLog.Info("crashskip: " + head + " identity=none");
                    return true;
                }

                object ap = CrashSkipPatch.ResolveAp(__instance, obp);
                if (ap == null)
                {
                    BeamLog.Info("crashskip: " + head + " identity=hit action=skip reason=ap-null");
                    return true;
                }

                int alLayer = int.MinValue;
                string avis = "n/a";
                string asrc = "none";
                try { alLayer = CrashSkipPatch.AircraftVisibleLayer(ac, out avis, out asrc); }
                catch (Exception) { alLayer = int.MinValue; avis = "n/a"; asrc = "none"; }

                GameObject blood = CrashSkipPatch.FindBlood(ac);
                Component[] ps = null;
                int psCount = 0;
                bool detached = false;
                Vector3 scale = Vector3.one;
                Vector3 pos = Vector3.zero;
                int layer = int.MinValue;
                int padCount = 0;
                string padEn = "n/a";
                string rate = "n/a";
                string maxP = "n/a";
                string emit = "n/a";

                if (blood != null)
                {
                    ps = CrashSkipPatch.ParticleSystemsOf(blood);
                    psCount = ps == null ? 0 : ps.Length;
                    try { scale = blood.transform.localScale; } catch (Exception) { }
                    try
                    {
                        blood.transform.SetParent(null, true);
                        detached = true;
                        scale = blood.transform.localScale;
                    }
                    catch (Exception e)
                    {
                        BeamLog.Warn("crashskip: blood detach failed (continuing): " + e.GetType().Name + ": " + e.Message);
                    }
                    try { pos = blood.transform.position; } catch (Exception) { }

                    if (detached)
                    {
                        try { layer = CrashSkipPatch.SetLayerRecursive(blood); }
                        catch (Exception e)
                        {
                            BeamLog.Warn("crashskip: layer change failed (continuing, blood keeps its own layer): "
                                         + e.GetType().Name + ": " + e.Message);
                        }
                    }

                    if (detached && CrashSkipPatch.LayerFromAircraft
                        && alLayer != int.MinValue && alLayer != CrashSkipPatch.LayerAboveWater)
                    {
                        try { layer = CrashSkipPatch.ApplyAircraftLayer(blood, alLayer); }
                        catch (Exception e)
                        {
                            BeamLog.Warn("crashskip: aircraft-layer apply failed (continuing): "
                                         + e.GetType().Name + ": " + e.Message);
                        }
                    }

                    if (detached)
                    {
                        try { padCount = CrashSkipPatch.DisableAutoDestroy(blood, CrashSkipPatch.DisablePad, out padEn); }
                        catch (Exception e)
                        {
                            BeamLog.Warn("crashskip: PAD disable failed (continuing, blood keeps its own lifecycle): "
                                         + e.GetType().Name + ": " + e.Message);
                        }
                    }

                    if (detached && CrashSkipPatch.ForcePlay)
                    {
                        try { CrashSkipPatch.ForcePlayAll(ps); }
                        catch (Exception) { }
                    }

                    if (CrashSkipPatch.Anatomize)
                    {
                        try { CrashSkipPatch.LogAnatomy(ps); }
                        catch (Exception) { }
                    }

                    if (detached)
                    {
                        if (CrashSkipPatch.MaxParticlesFloor > 0)
                        {
                            try { maxP = CrashSkipPatch.RaiseMaxParticles(ps); }
                            catch (Exception e) { WarnForce("maxParticles", e); }
                        }
                        if (CrashSkipPatch.ForcedRate > 0f)
                        {
                            try { rate = CrashSkipPatch.ForceRate(ps); }
                            catch (Exception e) { WarnForce("rateOverTime", e); }
                        }
                        if (CrashSkipPatch.BurstEmitCount > 0)
                        {
                            try { emit = CrashSkipPatch.BurstEmit(ps); }
                            catch (Exception e) { WarnForce("Emit", e); }
                        }
                    }
                }
                else
                {
                    try
                    {
                        Component c = ac as Component;
                        if (c != null) pos = c.transform.position;
                    }
                    catch (Exception) { }
                }

                try { CrashSkipArms.Spawn(blood, pos); } catch (Exception) { }

                try { CrashSkipV39.SpawnProd(blood, pos); } catch (Exception) { }
                try { CrashSkipV39.SpawnLadder(blood, pos); } catch (Exception) { }

                try { CrashSkipPix.Spawn(ac, blood, pos); } catch (Exception) { }

                try { CrashSkipMist.Spawn(blood, pos); } catch (Exception) { }

                CrashSkipPatch.RestoreController(__instance, ac, ap);

                bool isDestroyed = BeamReflection.TryInvokeBool(CrashSkipPatch.GetIsDestroyed, ac, false);
                bool destroyOk = true;
                try
                {
                    object[] args = new object[]
                    {
                        false,
                        !isDestroyed,
                        Enum.ToObject(CrashSkipPatch.TCEventType, CrashSkipPatch.TCEventDestroyed)
                    };
                    CrashSkipPatch.DestroyObject.Invoke(ac, args);
                }
                catch (Exception e)
                {
                    destroyOk = false;
                    BeamLog.Warn("crashskip: destroyObject threw (" + e.GetType().Name + ") - falling back to vanilla crash");
                }

                BeamLog.Info("crashskip: " + head + " identity=hit"
                             + " blood=" + (blood == null ? "none" : "found(scale=" + CrashSkipPatch.V(scale) + ")")
                             + " detach=" + (blood == null ? "n/a" : (detached ? "OK" : "FAIL"))
                             + " ps=" + psCount
                             + " parts=" + CrashSkipPatch.SumParticles(ps)
                             + " pos=(" + CrashSkipPatch.V(pos) + ")"
                             + " destroy=" + (destroyOk ? "OK" : "FAIL")
                             + " layer=" + (layer == int.MinValue ? "n/a" : layer.ToString(CultureInfo.InvariantCulture))
                             + " act=" + CrashSkipPatch.ActiveOf(blood)
                             + " par=" + CrashSkipPatch.Paren(blood)
                             + " pad=" + padCount.ToString(CultureInfo.InvariantCulture)
                             + " padEn=" + padEn
                             + " rate=" + rate
                             + " maxP=" + maxP
                             + " emit=" + emit
                             + CrashSkipPatch.AircraftAnchorText(alLayer, avis, asrc));

                if (detached) CrashSkipBlood.Stamp(head, padCount, padEn);
                if (detached) CrashSkipBlood.StampForce(rate, maxP, emit);

                if (detached) CrashSkipBlood.Track(blood, ps);

                return !destroyOk;
            }
            catch (Exception e)
            {
                if (!_warned)
                {
                    _warned = true;
                    try
                    {
                        BeamLog.Warn("crashskip: prefix exception (degrading to vanilla crash, this warning prints once): "
                                     + e.GetType().Name + ": " + e.Message);
                    }
                    catch (Exception) { }
                }
                return true;
            }
        }
    }

    internal static class CrashSkipBlood
    {
        private const float LifeSeconds = 15f;

        private const int MaxLive = 16;

        private sealed class Entry
        {
            internal GameObject Go;
            internal Component[] Ps;
            internal float Deadline;
            internal int Peak;
            internal float T0;
            internal int ProbeIdx;
            internal int Kill;
            internal string Head;
            internal int Pad;
            internal string PadEn;
            internal string Rate;
            internal string MaxP;
            internal string Emit;
        }

        private static readonly List<Entry> _live = new List<Entry>();

        private static readonly float[] Probes = { 0.5f, 2f };

        private static int _killSeq;

        private static int _pendingKill;
        private static string _pendingHead;
        private static int _pendingPad;
        private static string _pendingPadEn;
        private static string _pendingRate;
        private static string _pendingMaxP;
        private static string _pendingEmit;

        internal static void Stamp(string head, int pad, string padEn)
        {
            try
            {
                _killSeq++;
                _pendingKill = _killSeq;
                _pendingHead = head;
                _pendingPad = pad;
                _pendingPadEn = padEn;
            }
            catch (Exception) { }
        }

        internal static void StampForce(string rate, string maxP, string emit)
        {
            try
            {
                _pendingRate = rate;
                _pendingMaxP = maxP;
                _pendingEmit = emit;
            }
            catch (Exception) { }
        }

        internal static void Track(GameObject go, Component[] ps)
        {
            try
            {
                if (BeamReflection.IsDead(go)) return;
                while (_live.Count >= MaxLive)
                {
                    Entry oldest = _live[0];
                    _live.RemoveAt(0);
                    Kill(oldest, "cap");
                }
                Entry e = new Entry();
                e.Go = go;
                e.Ps = ps;
                e.Deadline = Time.realtimeSinceStartup + LifeSeconds;
                e.Peak = 0;
                e.T0 = Time.realtimeSinceStartup;
                e.ProbeIdx = 0;
                e.Kill = _pendingKill;
                e.Head = _pendingHead;
                e.Pad = _pendingPad;
                e.PadEn = _pendingPadEn;
                e.Rate = _pendingRate;
                e.MaxP = _pendingMaxP;
                e.Emit = _pendingEmit;
                _pendingKill = 0; _pendingHead = null; _pendingPad = 0; _pendingPadEn = null; _pendingRate = null; _pendingMaxP = null; _pendingEmit = null;
                _live.Add(e);

                try { UnityEngine.Object.Destroy(go, LifeSeconds); } catch (Exception) { }
            }
            catch (Exception) { }
        }

        internal static void Tick()
        {
            try { CrashSkipArms.Tick(); } catch (Exception) { }
            try { CrashSkipV39.Tick(); } catch (Exception) { }
            try { CrashSkipPix.Tick(); } catch (Exception) { }
            if (_live.Count == 0) return;
            try
            {
                float now = Time.realtimeSinceStartup;
                for (int i = _live.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        Entry e = _live[i];
                        if (e == null) { _live.RemoveAt(i); continue; }
                        if (BeamReflection.IsDead(e.Go)) { _live.RemoveAt(i); continue; }

                        if (now >= e.Deadline) { _live.RemoveAt(i); Kill(e, null); continue; }

                        while (e.ProbeIdx < Probes.Length && now - e.T0 >= Probes[e.ProbeIdx])
                        {
                            EmitProbe(e);
                            e.ProbeIdx++;
                        }

                        int n = CrashSkipPatch.SumParticles(e.Ps);
                        if (n > e.Peak) e.Peak = n;
                    }
                    catch (Exception) { try { _live.RemoveAt(i); } catch (Exception) { } }
                }
            }
            catch (Exception) { }
        }

        private static void EmitProbe(Entry e)
        {
            try
            {
                string head;
                if (Probes[e.ProbeIdx] < 1f) head = "crashskip probe t+0.5: ";
                else                         head = "crashskip probe t+2: ";
                int layer = int.MinValue;
                try { layer = e.Go.layer; } catch (Exception) { layer = int.MinValue; }
                BeamLog.Info(head
                             + "kill=" + e.Kill.ToString(CultureInfo.InvariantCulture)
                             + " " + CrashSkipPatch.S(e.Head)
                             + " act=" + CrashSkipPatch.ActiveOf(e.Go)
                             + " par=" + CrashSkipPatch.Paren(e.Go)
                             + " layer=" + (layer == int.MinValue ? "n/a" : layer.ToString(CultureInfo.InvariantCulture))
                             + " parts=" + CrashSkipPatch.SumParticles(e.Ps)
                             + " pad=" + e.Pad.ToString(CultureInfo.InvariantCulture)
                             + " padEn=" + CrashSkipPatch.S(e.PadEn)
                             + " rate=" + CrashSkipPatch.S(e.Rate)
                             + " maxP=" + CrashSkipPatch.S(e.MaxP)
                             + " emit=" + CrashSkipPatch.S(e.Emit)
                             + CrashSkipPatch.FxProbeFields(e.Ps));

                if (CrashSkipPatch.CamObserve && Probes[e.ProbeIdx] >= 1f)
                {
                    try
                    {
                        BeamLog.Info("crashskip cam t+2: "
                                     + CrashSkipPatch.CamLineBody(e.Kill, e.Go, e.Ps, layer));
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
        }

        private static void Kill(Entry e, string why)
        {
            try
            {
                if (e == null) return;
                int psCount = e.Ps == null ? 0 : e.Ps.Length;
                if (e.Go != null && !BeamReflection.IsDead(e.Go))
                {
                    try { UnityEngine.Object.Destroy(e.Go); }
                    catch (Exception) { }
                }
                if (why == null && psCount > 0 && e.Peak == 0 && CrashSkipPatch.GetParticleCount != null)
                {
                    BeamLog.Warn("crashskip warn: blood emitter produced 0 particles over "
                                 + LifeSeconds.ToString("F0", CultureInfo.InvariantCulture)
                                 + "s (ps=" + psCount + ") - found but never emitted");
                }
            }
            catch (Exception) { }
        }
    }

    internal static class CrashSkipArms
    {
        private sealed class Entry
        {
            internal GameObject Go;
            internal Component[] Ps;
            internal List<Material> Mats;
            internal Camera Ref;
            internal float T0;
            internal float Deadline;
            internal int ProbeIdx;
            internal int Kill;
            internal string Id;
            internal string MatName;
            internal string Uw;
            internal string Sz;
        }

        private static readonly List<Entry> _list = new List<Entry>();
        private static int _seq;
        private static bool _spawned;

        private sealed class Ctx
        {
            internal GameObject Blood;
            internal Vector3 Pos;
            internal Camera Cam;
            internal Vector3 Right;
            internal Vector3 Up;
            internal float Dist;
            internal float Unit;
            internal float ViewH;
            internal string Axis;
            internal int Kill;
        }

        internal static void Spawn(GameObject blood, Vector3 pos)
        {
            try
            {
                if (!CrashSkipPatch.ArmsGate) return;
                if (CrashSkipPatch.ArmsCount > 0 && (!CrashSkipPatch.ArmsOnce || !_spawned))
                {
                    Ctx ctx = new Ctx();
                    ctx.Blood = blood;
                    ctx.Pos = pos;
                    ctx.Kill = ++_seq;
                    BuildFrame(ctx);

                    for (int i = 0; i < CrashSkipPatch.ArmsCount; i++)
                    {
                        string id, path;
                        PathFor(i, out id, out path);
                        SpawnOne(ctx, i, id, path);
                    }

                    if (CrashSkipPatch.ArmsOnce) _spawned = true;
                }
            }
            catch (Exception) { }
        }

        internal static float OffsetFor(int idx)
        {
            switch (idx)
            {
                case 0: return CrashSkipPatch.ArmOffsetA;
                case 1: return CrashSkipPatch.ArmOffsetB;
                case 2: return CrashSkipPatch.ArmOffsetC;
                case 3: return CrashSkipPatch.ArmOffsetD;
                default: return 0f;
            }
        }

        private static void PathFor(int idx, out string id, out string path)
        {
            switch (idx)
            {
                case 0: id = "A"; path = CrashSkipPatch.ArmPathBlood; return;
                case 1: id = "B"; path = CrashSkipPatch.ArmPathBlood; return;
                case 2: id = "C"; path = CrashSkipPatch.ArmPathSmoke; return;
                case 3: id = "D"; path = CrashSkipPatch.ArmPathExplosion; return;
                default: id = "?"; path = ""; return;
            }
        }

        private static void BuildFrame(Ctx c)
        {
            c.Cam = null; c.Right = Vector3.right; c.Up = Vector3.up;
            c.Dist = 0f; c.ViewH = CrashSkipPatch.ArmUnitMin; c.Unit = CrashSkipPatch.ArmUnitFrac * CrashSkipPatch.ArmUnitMin; c.Axis = "fallback";
            try
            {
                try { c.Cam = Camera.main; } catch (Exception) { c.Cam = null; }
                if (c.Cam == null)
                {
                    Camera[] all = null;
                    try { all = Camera.allCameras; } catch (Exception) { all = null; }
                    float best = float.MinValue;
                    if (all != null)
                    {
                        for (int i = 0; i < all.Length; i++)
                        {
                            Camera cc = all[i];
                            if (cc == null) continue;
                            float dep = 0f;
                            try { dep = cc.depth; } catch (Exception) { dep = 0f; }
                            if (dep > best) { best = dep; c.Cam = cc; }
                        }
                    }
                }

                float fov = 0f, aspect = 0f;
                if (c.Cam != null)
                {
                    c.Axis = "cam";
                    try { c.Right = c.Cam.transform.right; } catch (Exception) { c.Right = Vector3.right; }
                    try { c.Up = c.Cam.transform.up; } catch (Exception) { c.Up = Vector3.up; }
                    c.Dist = Vector3.Distance(c.Cam.transform.position, c.Pos);
                    try { fov = c.Cam.fieldOfView; } catch (Exception) { fov = 0f; }
                    try { aspect = c.Cam.aspect; } catch (Exception) { aspect = 0f; }
                }

                if (c.Cam != null && fov > 0f && aspect > 0f)
                {
                    c.ViewH = 2f * c.Dist * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
                    c.Unit = CrashSkipPatch.ArmUnitFrac * c.ViewH * aspect;
                    if (c.Unit <= 0f) { c.ViewH = CrashSkipPatch.ArmUnitMin; c.Unit = CrashSkipPatch.ArmUnitFrac * CrashSkipPatch.ArmUnitMin; }
                }
                else
                {
                    c.ViewH = Mathf.Max(CrashSkipPatch.ArmUnitMin, CrashSkipPatch.ArmUnitFrac * c.Dist);
                    c.Unit = CrashSkipPatch.ArmUnitFrac * c.ViewH;
                }
            }
            catch (Exception)
            {
                c.Cam = null; c.Axis = "fallback"; c.Right = Vector3.right; c.Up = Vector3.up;
            }
        }

        private static void SpawnOne(Ctx c, int idx, string id, string path)
        {
            string src = "null";
            string loadText = "null";
            string err = "none";
            string axis = CrashSkipPatch.S(c.Axis);
            int psCount = 0;
            int layerBefore = int.MinValue, layerAfter = int.MinValue;
            int pad = 0;
            string padEn = "n/a";
            string sim = "n/a";
            string ro = "n/a", mode = "n/a", vis = "n/a";
            string matName = "n/a";
            int matN = 0;
            string uwBefore = "n/a", uwAfter = "n/a";
            string sz = "n/a";
            string maxPBefore = "n/a", maxPAfter = "n/a";
            string rate = "n/a", emit = "n/a";
            int parts = -1;
            string bnd = "n/a", px = "n/a";
            string camName = "n/a", camIn = "n/a", camOn = "n/a";
            GameObject go = null;
            Component[] ps = null;
            List<Material> mats = null;
            float off = OffsetFor(idx);
            Vector3 armPos = c.Pos;

            try
            {
                armPos = c.Pos + c.Right * (off * c.Unit) + c.Up * (CrashSkipPatch.ArmsLift * c.ViewH);

                GameObject prefab = null;
                try
                {
                    prefab = Resources.Load(path) as GameObject;
                    if (prefab != null) src = "res";
                }
                catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

                if (prefab == null)
                {
                    try
                    {
                        UnityEngine.Object[] all = Resources.LoadAll(path, typeof(GameObject));
                        if (all != null)
                        {
                            for (int i = 0; i < all.Length; i++)
                            {
                                GameObject g = all[i] as GameObject;
                                if (g == null) continue;
                                prefab = g; src = "resall"; break;
                            }
                        }
                    }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                if (prefab == null && (idx == 0 || idx == 1) && !BeamReflection.IsDead(c.Blood))
                {
                    prefab = c.Blood; src = "clone";
                }

                if (prefab == null) src = "null";
                else
                {
                    go = UnityEngine.Object.Instantiate(prefab, armPos, Quaternion.identity) as GameObject;
                    if (go == null)
                    {
                        src = "null";
                        if (err == "none") err = "ERR:instantiate-null";
                    }
                }
            }
            catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

            if (go != null)
            {
                try { loadText = CrashSkipPatch.S(go.name); } catch (Exception) { loadText = "n/a"; }
                try { layerBefore = go.layer; } catch (Exception) { layerBefore = int.MinValue; }

                try { pad = CrashSkipPatch.DisableAutoDestroy(go, true, out padEn); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try { ps = CrashSkipPatch.ParticleSystemsOf(go); } catch (Exception) { ps = null; }
                psCount = ps == null ? 0 : ps.Length;

                try { sz = CrashSkipPatch.RaiseStartSize(ps); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try { maxPBefore = CrashSkipPatch.MaxParticlesBefore(ps); } catch (Exception) { }
                try { maxPAfter = CrashSkipPatch.RaiseMaxParticles(ps); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                if (CrashSkipPatch.ArmsRate > 0f)
                {
                    try { rate = CrashSkipPatch.ArmsForceRate(ps, CrashSkipPatch.ArmsRate); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }
                if (CrashSkipPatch.ArmsBurst > 0)
                {
                    try { emit = CrashSkipPatch.ArmsBurstEmit(ps, CrashSkipPatch.ArmsBurst); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                try { CrashSkipPatch.ForcePlayAll(ps); } catch (Exception) { }

                if (CrashSkipPatch.ArmsSimWorld)
                {
                    try { sim = CrashSkipPatch.ArmsSetSimWorld(ps); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                try { layerAfter = CrashSkipPatch.SetLayerRecursive(go); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                Vector3 armScale = CrashSkipPatch.ArmsScaleTransform ? new Vector3(CrashSkipPatch.ArmsScale, CrashSkipPatch.ArmsScale, CrashSkipPatch.ArmsScale) : Vector3.one;
                if (armScale != Vector3.one)
                {
                    try { go.transform.localScale = armScale; } catch (Exception) { }
                }

                mats = new List<Material>();
                try
                {
                    CrashSkipPatch.ArmMaterialOverride(ps, idx == 1 && CrashSkipPatch.ArmsOverrideUnderwater, mats,
                                                       out matName, out matN, out uwBefore, out uwAfter);
                }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try { CrashSkipPatch.ArmRenderFlags(ps, out ro, out mode, out vis); } catch (Exception) { }
                try { CrashSkipPatch.ArmPixelAndBounds(ps, c.Cam, out bnd, out px); } catch (Exception) { }
                try
                {
                    camName = c.Cam == null ? "none" : CrashSkipPatch.S(c.Cam.name);
                    int finalLayer = layerAfter == int.MinValue ? layerBefore : layerAfter;
                    camIn = (c.Cam != null && finalLayer >= 0 && finalLayer < 32
                             && (c.Cam.cullingMask & (1 << finalLayer)) != 0) ? "T" : "F";
                    camOn = CrashSkipPatch.InView(c.Cam, armPos) ? "T" : "F";
                }
                catch (Exception) { }

                parts = CrashSkipPatch.SumParticles(ps);

                try
                {
                    while (_list.Count >= CrashSkipPatch.ArmsMaxLive && _list.Count > 0)
                    {
                        Entry oldest = _list[0];
                        _list.RemoveAt(0);
                        Kill(oldest, "cap");
                    }
                    Entry en = new Entry();
                    en.Go = go;
                    en.Ps = ps;
                    en.Mats = mats;
                    en.Ref = c.Cam;
                    en.T0 = Time.realtimeSinceStartup;
                    en.Deadline = en.T0 + CrashSkipPatch.ArmsLifeSeconds;
                    en.ProbeIdx = 0;
                    en.Kill = c.Kill;
                    en.Id = id;
                    en.MatName = matName;
                    en.Uw = uwAfter;
                    en.Sz = sz;
                    _list.Add(en);

                    try { UnityEngine.Object.Destroy(go, CrashSkipPatch.ArmsLifeSeconds); } catch (Exception) { }
                    for (int i = 0; mats != null && i < mats.Count; i++)
                    {
                        try { UnityEngine.Object.Destroy(mats[i], CrashSkipPatch.ArmsLifeSeconds + 1f); } catch (Exception) { }
                    }
                }
                catch (Exception) { }
            }

            try
            {
                BeamLog.Info("crashskip arm: "
                             + "kill=" + c.Kill.ToString(CultureInfo.InvariantCulture)
                             + " id=" + id
                             + " path=" + CrashSkipPatch.S(path)
                             + " src=" + src
                             + " load=" + loadText
                             + " ps=" + psCount.ToString(CultureInfo.InvariantCulture)
                             + " off=" + CrashSkipPatch.F3(off)
                             + " pos=(" + CrashSkipPatch.V(armPos) + ")"
                             + " dist=" + CrashSkipPatch.F1(c.Dist)
                             + " layer=" + CrashSkipPatch.LayerText(layerBefore)
                                       + "->" + CrashSkipPatch.LayerText(layerAfter)
                             + " pad=" + pad.ToString(CultureInfo.InvariantCulture)
                             + " padEn=" + CrashSkipPatch.S(padEn)
                             + " sim=" + sim
                             + " ro=" + ro
                             + " mode=" + mode
                             + " mat=" + CrashSkipPatch.S(matName)
                             + " matN=" + matN.ToString(CultureInfo.InvariantCulture)
                             + " uw=" + uwBefore + "->" + uwAfter
                             + " sz=" + sz
                             + " maxP=" + maxPBefore + "->" + maxPAfter
                             + " rate=" + rate
                             + " emit=" + emit
                             + " parts=" + parts.ToString(CultureInfo.InvariantCulture)
                             + " bnd=" + bnd
                             + " px=" + px
                             + " cam=" + camName + ":in=" + camIn + ":on=" + camOn
                             + " axis=" + axis
                             + " err=" + err);
            }
            catch (Exception) { }
        }

        internal static void Tick()
        {
            if (_list.Count == 0) return;
            try
            {
                float now = Time.realtimeSinceStartup;
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        Entry e = _list[i];
                        if (e == null) { _list.RemoveAt(i); continue; }
                        if (BeamReflection.IsDead(e.Go)) { _list.RemoveAt(i); Kill(e, "gone"); continue; }
                        if (now >= e.Deadline) { _list.RemoveAt(i); Kill(e, null); continue; }

                        while (e.ProbeIdx < CrashSkipPatch.ArmProbes.Length && now - e.T0 >= CrashSkipPatch.ArmProbes[e.ProbeIdx])
                        {
                            Probe(e);
                            e.ProbeIdx++;
                        }
                    }
                    catch (Exception) { try { _list.RemoveAt(i); } catch (Exception) { } }
                }
            }
            catch (Exception) { }
        }

        private static void Probe(Entry e)
        {
            try
            {
                int layer = int.MinValue;
                try { layer = e.Go.layer; } catch (Exception) { layer = int.MinValue; }

                string vis = "n/a", ro = "n/a", mode = "n/a";
                try { CrashSkipPatch.ArmRenderFlags(e.Ps, out ro, out mode, out vis); } catch (Exception) { }

                string bnd, px;
                CrashSkipPatch.ArmPixelAndBounds(e.Ps, e.Ref, out bnd, out px);
                string csim = CrashSkipPatch.SimSpaceText(e.Ps);

                BeamLog.Info("crashskip arm t+2: "
                             + "kill=" + e.Kill.ToString(CultureInfo.InvariantCulture)
                             + " id=" + CrashSkipPatch.S(e.Id)
                             + " act=" + CrashSkipPatch.ActiveOf(e.Go)
                             + " par=" + CrashSkipPatch.Paren(e.Go)
                             + " layer=" + CrashSkipPatch.LayerText(layer)
                             + " parts=" + CrashSkipPatch.SumParticles(e.Ps)
                             + " vis=" + vis
                             + " ro=" + ro
                             + " mode=" + mode
                             + " csim=" + csim
                             + " bnd=" + bnd
                             + " px=" + px
                             + " mat=" + CrashSkipPatch.S(e.MatName)
                             + " uw=" + CrashSkipPatch.S(e.Uw)
                             + " sz=" + SzAfter(e.Sz));
            }
            catch (Exception) { }
        }

        private static string SzAfter(string sz)
        {
            try
            {
                if (string.IsNullOrEmpty(sz)) return "n/a";
                int k = sz.LastIndexOf("->", StringComparison.Ordinal);
                if (k < 0) return sz;
                return sz.Substring(k + 2);
            }
            catch (Exception) { return "n/a"; }
        }

        private static void Kill(Entry e, string why)
        {
            try
            {
                if (e == null) return;
                if (e.Go != null && !BeamReflection.IsDead(e.Go))
                {
                    try { UnityEngine.Object.Destroy(e.Go); } catch (Exception) { }
                }
                if (e.Mats != null)
                {
                    for (int i = 0; i < e.Mats.Count; i++)
                    {
                        try
                        {
                            Material m = e.Mats[i];
                            if (m != null) UnityEngine.Object.Destroy(m);
                        }
                        catch (Exception) { }
                    }
                    e.Mats.Clear();
                }
            }
            catch (Exception) { }
        }

        private static Component FirstAlive(Component[] ps)
        {
            if (ps == null) return null;
            for (int i = 0; i < ps.Length; i++)
            {
                Component p = ps[i];
                if (!BeamReflection.IsDead(p)) return p;
            }
            return null;
        }
    }

    internal static class CrashSkipV39
    {
        private sealed class Arm
        {
            internal string Id;
            internal string Row;
            internal string Code;
            internal string Path;
            internal float Offset;
            internal float Lift;
            internal float SizeFloor;
            internal float Rate;
            internal bool Layer;
            internal bool Play;
        }

        private sealed class Entry
        {
            internal GameObject Go;
            internal Component[] Ps;
            internal Camera Ref;
            internal float T0;
            internal float Deadline;
            internal int ProbeIdx;
            internal int Kill;
            internal string Id;
            internal string Row;
        }

        private sealed class PEntry
        {
            internal GameObject Go;
            internal Component[] Ps;
            internal Camera Ref;
            internal float T0;
            internal float Deadline;
            internal int ProbeIdx;
            internal int Kill;
        }

        private sealed class Ctx
        {
            internal Vector3 Pos;
            internal Camera Cam;
            internal Vector3 Right;
            internal Vector3 Up;
            internal float Dist;
            internal float Unit;
            internal float ViewH;
            internal string Axis;
            internal int Kill;
        }

        private static readonly List<Entry> _ladder = new List<Entry>();
        private static readonly List<PEntry> _prod = new List<PEntry>();
        private static int _ladderSeq;
        private static bool _ladderDone;
        private static int _prodSeq;

        private static Arm ArmFor(int idx)
        {
            try
            {
                Arm a = new Arm();
                a.Path = CrashSkipPatch.ArmPathBlood;
                a.Code = "0"; a.Offset = 0f; a.Lift = CrashSkipPatch.V39LiftLo;
                a.SizeFloor = 0f; a.Rate = 0f; a.Layer = false; a.Play = false;

                switch (idx)
                {
                    case 0:
                        a.Id = "W1"; a.Row = "W"; a.Code = "LPSzR"; a.Offset = CrashSkipPatch.V39WOffset1;
                        a.SizeFloor = 2.0f; a.Rate = 20f; a.Layer = true; a.Play = true; return a;
                    case 1:
                        a.Id = "W2"; a.Row = "W"; a.Code = "LPSz"; a.Offset = CrashSkipPatch.V39WOffset2;
                        a.SizeFloor = 2.0f; a.Layer = true; a.Play = true; return a;
                    case 2:
                        a.Id = "W3"; a.Row = "W"; a.Code = "LP"; a.Offset = CrashSkipPatch.V39WOffset3;
                        a.Layer = true; a.Play = true; return a;
                    case 3:
                        a.Id = "W4"; a.Row = "W"; a.Code = "L"; a.Offset = CrashSkipPatch.V39WOffset4;
                        a.Layer = true; return a;
                    case 4:
                        a.Id = "W5"; a.Row = "W"; a.Code = "0"; a.Offset = CrashSkipPatch.V39WOffset5;
                        return a;
                    case 5:
                        a.Id = "S1"; a.Row = "S"; a.Code = "LP"; a.Offset = CrashSkipPatch.V39SOffset1;
                        a.Lift = CrashSkipPatch.V39LiftHi; a.Layer = true; a.Play = true; return a;
                    case 6:
                        a.Id = "S2"; a.Row = "S"; a.Code = "LPSz"; a.Offset = CrashSkipPatch.V39SOffset2;
                        a.Lift = CrashSkipPatch.V39LiftHi; a.SizeFloor = CrashSkipPatch.V39SSize2;
                        a.Layer = true; a.Play = true; return a;
                    case 7:
                        a.Id = "S3"; a.Row = "S"; a.Code = "LPSz"; a.Offset = CrashSkipPatch.V39SOffset3;
                        a.Lift = CrashSkipPatch.V39LiftHi; a.SizeFloor = CrashSkipPatch.V39SSize3;
                        a.Layer = true; a.Play = true; return a;
                    default: return null;
                }
            }
            catch (Exception) { return null; }
        }

        internal static void SpawnLadder(GameObject blood, Vector3 pos)
        {
            try
            {
                if (!CrashSkipPatch.V39Gate) return;
                if (CrashSkipPatch.V39Once && _ladderDone) return;

                Ctx c = new Ctx();
                c.Pos = pos;
                c.Kill = ++_ladderSeq;
                BuildFrame39(c);

                for (int i = 0; i < CrashSkipPatch.V39N; i++)
                {
                    Arm a = ArmFor(i);
                    if (a == null) continue;
                    SpawnOne39(c, i, a);
                }

                if (CrashSkipPatch.V39Once) _ladderDone = true;
            }
            catch (Exception) { }
        }

        internal static void SpawnProd(GameObject blood, Vector3 pos)
        {
            try
            {
                if (!CrashSkipPatch.ProdGate) return;
                if (Flag39(CrashSkipPatch.ProdOnce) && _prodSeq > 0) return;

                Ctx c = new Ctx();
                c.Pos = pos;
                c.Kill = ++_prodSeq;
                BuildFrame39(c);
                SpawnProdOne(c);
            }
            catch (Exception) { }
        }

        internal static void Tick()
        {
            TickLadder();
            TickProd();
        }

        private static void TickLadder()
        {
            if (_ladder.Count == 0) return;
            try
            {
                float now = Time.realtimeSinceStartup;
                for (int i = _ladder.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        Entry e = _ladder[i];
                        if (e == null) { _ladder.RemoveAt(i); continue; }
                        if (BeamReflection.IsDead(e.Go)) { _ladder.RemoveAt(i); Kill39(e.Go); continue; }
                        if (now >= e.Deadline) { _ladder.RemoveAt(i); Kill39(e.Go); continue; }

                        while (e.ProbeIdx < CrashSkipPatch.V39Probes.Length
                               && now - e.T0 >= CrashSkipPatch.V39Probes[e.ProbeIdx])
                        {
                            Probe39(e);
                            e.ProbeIdx++;
                        }
                    }
                    catch (Exception) { try { _ladder.RemoveAt(i); } catch (Exception) { } }
                }
            }
            catch (Exception) { }
        }

        private static void TickProd()
        {
            if (_prod.Count == 0) return;
            try
            {
                float now = Time.realtimeSinceStartup;
                for (int i = _prod.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        PEntry e = _prod[i];
                        if (e == null) { _prod.RemoveAt(i); continue; }
                        if (BeamReflection.IsDead(e.Go)) { _prod.RemoveAt(i); Kill39(e.Go); continue; }
                        if (now >= e.Deadline) { _prod.RemoveAt(i); Kill39(e.Go); continue; }

                        while (e.ProbeIdx < CrashSkipPatch.ProdProbes.Length
                               && now - e.T0 >= CrashSkipPatch.ProdProbes[e.ProbeIdx])
                        {
                            ProbeProd39(e);
                            e.ProbeIdx++;
                        }
                    }
                    catch (Exception) { try { _prod.RemoveAt(i); } catch (Exception) { } }
                }
            }
            catch (Exception) { }
        }

        private static void BuildFrame39(Ctx c)
        {
            c.Cam = null; c.Right = Vector3.right; c.Up = Vector3.up;
            c.Dist = 0f; c.ViewH = CrashSkipPatch.V39UnitMin;
            c.Unit = CrashSkipPatch.V39UnitFrac * CrashSkipPatch.V39UnitMin; c.Axis = "fallback";
            try
            {
                try { c.Cam = Camera.main; } catch (Exception) { c.Cam = null; }
                if (c.Cam == null)
                {
                    Camera[] all = null;
                    try { all = Camera.allCameras; } catch (Exception) { all = null; }
                    float best = float.MinValue;
                    if (all != null)
                    {
                        for (int i = 0; i < all.Length; i++)
                        {
                            Camera cc = all[i];
                            if (cc == null) continue;
                            float dep = 0f;
                            try { dep = cc.depth; } catch (Exception) { dep = 0f; }
                            if (dep > best) { best = dep; c.Cam = cc; }
                        }
                    }
                }

                float fov = 0f, aspect = 0f;
                if (c.Cam != null)
                {
                    c.Axis = "cam";
                    try { c.Right = c.Cam.transform.right; } catch (Exception) { c.Right = Vector3.right; }
                    try { c.Up = c.Cam.transform.up; } catch (Exception) { c.Up = Vector3.up; }
                    c.Dist = Vector3.Distance(c.Cam.transform.position, c.Pos);
                    try { fov = c.Cam.fieldOfView; } catch (Exception) { fov = 0f; }
                    try { aspect = c.Cam.aspect; } catch (Exception) { aspect = 0f; }
                }

                if (c.Cam != null && fov > 0f && aspect > 0f)
                {
                    c.ViewH = 2f * c.Dist * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
                    c.Unit = CrashSkipPatch.V39UnitFrac * c.ViewH * aspect;
                    if (c.Unit <= 0f)
                    {
                        c.ViewH = CrashSkipPatch.V39UnitMin;
                        c.Unit = CrashSkipPatch.V39UnitFrac * CrashSkipPatch.V39UnitMin;
                    }
                }
                else
                {
                    c.ViewH = Mathf.Max(CrashSkipPatch.V39UnitMin, CrashSkipPatch.V39UnitFrac * c.Dist);
                    c.Unit = CrashSkipPatch.V39UnitFrac * c.ViewH;
                }
            }
            catch (Exception)
            {
                c.Cam = null; c.Axis = "fallback"; c.Right = Vector3.right; c.Up = Vector3.up;
            }
        }

        private static void SpawnOne39(Ctx c, int idx, Arm a)
        {
            string src = "null";
            string loadText = "null";
            string err = "none";
            string axis = CrashSkipPatch.S(c.Axis);
            int psCount = 0;
            int layerBefore = int.MinValue, layerAfter = int.MinValue;
            string szObs = "n/a", szW = "skip";
            string rateObs = "n/a", rateW = "skip";
            string maxPBefore = "n/a", maxPW = "skip";
            string playBefore = "n/a", playAfter = "n/a";
            int parts = -1;
            string bnd = "n/a", px = "n/a";
            string camName = "n/a", camIn = "n/a", camOn = "n/a";
            GameObject go = null;
            Component[] ps = null;
            Vector3 armPos = c.Pos;

            try
            {
                armPos = c.Pos + c.Right * (a.Offset * c.Unit) + c.Up * (a.Lift * c.ViewH);

                GameObject prefab = null;
                try
                {
                    prefab = Resources.Load(a.Path) as GameObject;
                    if (prefab != null) src = "res";
                }
                catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

                if (prefab == null)
                {
                    try
                    {
                        UnityEngine.Object[] all = Resources.LoadAll(a.Path, typeof(GameObject));
                        if (all != null)
                        {
                            for (int i = 0; i < all.Length; i++)
                            {
                                GameObject g = all[i] as GameObject;
                                if (g == null) continue;
                                prefab = g; src = "resall"; break;
                            }
                        }
                    }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                if (prefab == null) src = "null";
                else
                {
                    go = UnityEngine.Object.Instantiate(prefab, armPos, Quaternion.identity) as GameObject;
                    if (go == null)
                    {
                        src = "null";
                        if (err == "none") err = "ERR:instantiate-null";
                    }
                }
            }
            catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

            if (go != null)
            {
                try { loadText = CrashSkipPatch.S(go.name); } catch (Exception) { loadText = "n/a"; }
                try { layerBefore = go.layer; } catch (Exception) { layerBefore = int.MinValue; }

                string padEnTxt = "n/a";
                try { CrashSkipPatch.DisableAutoDestroy(go, true, out padEnTxt); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try { ps = CrashSkipPatch.ParticleSystemsOf(go); } catch (Exception) { ps = null; }
                psCount = ps == null ? 0 : ps.Length;

                szObs      = BeforeArrow39(CrashSkipPatch.V39RaiseSize(ps, 0f));
                maxPBefore = CrashSkipPatch.MaxParticlesBefore(ps);
                rateObs    = CrashSkipPatch.V39RateText(ps);
                playBefore = PlayState39(ps);

                if (a.SizeFloor > 0f)
                {
                    szW = "err";
                    try { szW = AfterArrow39(CrashSkipPatch.V39RaiseSize(ps, a.SizeFloor)); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                if (CrashSkipPatch.ProdMaxP > 0)
                {
                    maxPW = "err";
                    try { maxPW = MaxP39(ps, CrashSkipPatch.ProdMaxP); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                if (a.Rate > 0f)
                {
                    rateW = "err";
                    try { rateW = CrashSkipPatch.ArmsForceRate(ps, a.Rate); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                playAfter = playBefore;
                if (a.Play)
                {
                    try { CrashSkipPatch.ForcePlayAll(ps); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                    playAfter = PlayState39(ps);
                }

                layerAfter = layerBefore;
                if (a.Layer)
                {
                    try { layerAfter = CrashSkipPatch.SetLayerRecursive(go); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                try { CrashSkipPatch.ArmPixelAndBounds(ps, c.Cam, out bnd, out px); } catch (Exception) { }
                try
                {
                    camName = c.Cam == null ? "none" : CrashSkipPatch.S(c.Cam.name);
                    int finalLayer = layerAfter == int.MinValue ? layerBefore : layerAfter;
                    camIn = (c.Cam != null && finalLayer >= 0 && finalLayer < 32
                             && (c.Cam.cullingMask & (1 << finalLayer)) != 0) ? "T" : "F";
                    camOn = CrashSkipPatch.InView(c.Cam, armPos) ? "T" : "F";
                }
                catch (Exception) { }
                parts = CrashSkipPatch.SumParticles(ps);

                try
                {
                    while (_ladder.Count >= CrashSkipPatch.V39MaxLive && _ladder.Count > 0)
                    {
                        Entry oldest = _ladder[0];
                        _ladder.RemoveAt(0);
                        Kill39(oldest.Go);
                    }
                    Entry en = new Entry();
                    en.Go = go;
                    en.Ps = ps;
                    en.Ref = c.Cam;
                    en.T0 = Time.realtimeSinceStartup;
                    en.Deadline = en.T0 + CrashSkipPatch.V39LifeSeconds;
                    en.ProbeIdx = 0;
                    en.Kill = c.Kill;
                    en.Id = a.Id;
                    en.Row = a.Row;
                    _ladder.Add(en);

                    try { UnityEngine.Object.Destroy(go, CrashSkipPatch.V39LifeSeconds); } catch (Exception) { }
                }
                catch (Exception) { }
            }

            try
            {
                BeamLog.Info("crashskip v39: "
                             + "kill=" + c.Kill.ToString(CultureInfo.InvariantCulture)
                             + " id=" + a.Id
                             + " row=" + a.Row
                             + " w=" + CrashSkipPatch.S(a.Code)
                             + " path=" + CrashSkipPatch.S(a.Path)
                             + " src=" + src
                             + " load=" + loadText
                             + " ps=" + psCount.ToString(CultureInfo.InvariantCulture)
                             + " off=" + CrashSkipPatch.F3(a.Offset)
                             + " pos=(" + CrashSkipPatch.V(armPos) + ")"
                             + " dist=" + CrashSkipPatch.F1(c.Dist)
                             + " layer=" + CrashSkipPatch.LayerText(layerBefore)
                                       + "->" + CrashSkipPatch.LayerText(layerAfter)
                             + " sz=" + szObs + "->" + szW
                             + " rate=" + rateObs + ":" + rateW
                             + " maxP=" + maxPBefore + "->" + maxPW
                             + " play=" + playBefore + ":" + playAfter
                             + " parts=" + parts.ToString(CultureInfo.InvariantCulture)
                             + " bnd=" + bnd
                             + " px=" + px
                             + " cam=" + camName + ":in=" + camIn + ":on=" + camOn
                             + " axis=" + axis
                             + " err=" + err);
            }
            catch (Exception) { }
        }

        private static void SpawnProdOne(Ctx c)
        {
            string err = "none";
            int psCount = 0;
            int layerBefore = int.MinValue, layerAfter = int.MinValue;
            string szObs = "n/a", szW = "skip";
            string rateObs = "n/a", rateW = "skip";
            string maxPBefore = "n/a", maxPW = "skip";
            string playBefore = "n/a", playAfter = "n/a";
            int parts = -1;
            string bnd = "n/a", px = "n/a";
            string camName = "n/a", camIn = "n/a", camOn = "n/a";
            GameObject go = null;
            Component[] ps = null;
            Vector3 prodPos = c.Pos;

            try
            {
                GameObject prefab = null;
                try { prefab = Resources.Load(CrashSkipPatch.ArmPathBlood) as GameObject; }
                catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

                if (prefab == null)
                {
                    try
                    {
                        UnityEngine.Object[] all = Resources.LoadAll(CrashSkipPatch.ArmPathBlood, typeof(GameObject));
                        if (all != null)
                        {
                            for (int i = 0; i < all.Length; i++)
                            {
                                GameObject g = all[i] as GameObject;
                                if (g == null) continue;
                                prefab = g; break;
                            }
                        }
                    }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                if (prefab != null)
                {
                    go = UnityEngine.Object.Instantiate(prefab, prodPos, Quaternion.identity) as GameObject;
                    if (go == null && err == "none") err = "ERR:instantiate-null";
                }
            }
            catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

            if (go != null)
            {
                try { layerBefore = go.layer; } catch (Exception) { layerBefore = int.MinValue; }

                string padEnTxt = "n/a";
                try { CrashSkipPatch.DisableAutoDestroy(go, true, out padEnTxt); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try { ps = CrashSkipPatch.ParticleSystemsOf(go); } catch (Exception) { ps = null; }
                psCount = ps == null ? 0 : ps.Length;

                szObs      = BeforeArrow39(CrashSkipPatch.V39RaiseSize(ps, 0f));
                maxPBefore = CrashSkipPatch.MaxParticlesBefore(ps);
                rateObs    = CrashSkipPatch.V39RateText(ps);
                playBefore = PlayState39(ps);

                if (Positive39(CrashSkipPatch.ProdSizeFloor))
                {
                    szW = "err";
                    try { szW = AfterArrow39(CrashSkipPatch.V39RaiseSize(ps, CrashSkipPatch.ProdSizeFloor)); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }
                if (CrashSkipPatch.ProdMaxP > 0)
                {
                    maxPW = "err";
                    try { maxPW = MaxP39(ps, CrashSkipPatch.ProdMaxP); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }
                if (Positive39(CrashSkipPatch.ProdRate))
                {
                    rateW = "err";
                    try { rateW = CrashSkipPatch.ArmsForceRate(ps, CrashSkipPatch.ProdRate); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }
                playAfter = playBefore;
                if (CrashSkipPatch.ProdForcePlay)
                {
                    try { CrashSkipPatch.ForcePlayAll(ps); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                    playAfter = PlayState39(ps);
                }
                layerAfter = layerBefore;
                if (CrashSkipPatch.ProdLayerTo9)
                {
                    try { layerAfter = CrashSkipPatch.SetLayerRecursive(go); }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                try { CrashSkipPatch.ArmPixelAndBounds(ps, c.Cam, out bnd, out px); } catch (Exception) { }
                try
                {
                    camName = c.Cam == null ? "none" : CrashSkipPatch.S(c.Cam.name);
                    int finalLayer = layerAfter == int.MinValue ? layerBefore : layerAfter;
                    camIn = (c.Cam != null && finalLayer >= 0 && finalLayer < 32
                             && (c.Cam.cullingMask & (1 << finalLayer)) != 0) ? "T" : "F";
                    camOn = CrashSkipPatch.InView(c.Cam, prodPos) ? "T" : "F";
                }
                catch (Exception) { }
                parts = CrashSkipPatch.SumParticles(ps);
            }

            try
            {
                if (go != null)
                {
                    while (_prod.Count >= CrashSkipPatch.ProdMaxLive && _prod.Count > 0)
                    {
                        PEntry oldest = _prod[0];
                        _prod.RemoveAt(0);
                        Kill39(oldest.Go);
                    }
                    PEntry en = new PEntry();
                    en.Go = go;
                    en.Ps = ps;
                    en.Ref = c.Cam;
                    en.T0 = Time.realtimeSinceStartup;
                    en.Deadline = en.T0 + CrashSkipPatch.ProdLifeSeconds;
                    en.ProbeIdx = 0;
                    en.Kill = c.Kill;
                    _prod.Add(en);

                    try { UnityEngine.Object.Destroy(go, CrashSkipPatch.ProdLifeSeconds); } catch (Exception) { }
                }
            }
            catch (Exception) { }

            try
            {
                BeamLog.Info("crashskip prod: "
                             + "kill=" + c.Kill.ToString(CultureInfo.InvariantCulture)
                             + " pos=(" + CrashSkipPatch.V(prodPos) + ")"
                             + " off=" + CrashSkipPatch.F3(0f)
                             + " layer=" + CrashSkipPatch.LayerText(layerBefore)
                                       + "->" + CrashSkipPatch.LayerText(layerAfter)
                             + " ps=" + psCount.ToString(CultureInfo.InvariantCulture)
                             + " sz=" + szObs + "->" + szW
                             + " rate=" + rateObs + ":" + rateW
                             + " maxP=" + maxPBefore + "->" + maxPW
                             + " play=" + playBefore + ":" + playAfter
                             + " live=" + _prod.Count.ToString(CultureInfo.InvariantCulture)
                             + " parts=" + parts.ToString(CultureInfo.InvariantCulture)
                             + " bnd=" + bnd
                             + " px=" + px
                             + " cam=" + camName + ":in=" + camIn + ":on=" + camOn
                             + " err=" + err);
            }
            catch (Exception) { }
        }

        private static void Probe39(Entry e)
        {
            try
            {
                int layer = int.MinValue;
                try { layer = e.Go.layer; } catch (Exception) { layer = int.MinValue; }

                string vis = "n/a", ro = "n/a", mode = "n/a";
                try { CrashSkipPatch.ArmRenderFlags(e.Ps, out ro, out mode, out vis); } catch (Exception) { }

                string bnd, px;
                CrashSkipPatch.ArmPixelAndBounds(e.Ps, e.Ref, out bnd, out px);
                string csim = CrashSkipPatch.SimSpaceText(e.Ps);

                BeamLog.Info("crashskip v39 t+2: "
                             + "kill=" + e.Kill.ToString(CultureInfo.InvariantCulture)
                             + " id=" + CrashSkipPatch.S(e.Id)
                             + " row=" + CrashSkipPatch.S(e.Row)
                             + " act=" + CrashSkipPatch.ActiveOf(e.Go)
                             + " par=" + CrashSkipPatch.Paren(e.Go)
                             + " layer=" + CrashSkipPatch.LayerText(layer)
                             + " parts=" + CrashSkipPatch.SumParticles(e.Ps)
                             + " vis=" + vis
                             + " ro=" + ro
                             + " mode=" + mode
                             + " csim=" + csim
                             + " bnd=" + bnd
                             + " px=" + px
                             + " sz=" + BeforeArrow39(CrashSkipPatch.V39RaiseSize(e.Ps, 0f))
                             + " rate=" + CrashSkipPatch.V39RateText(e.Ps));
            }
            catch (Exception) { }
        }

        private static void ProbeProd39(PEntry e)
        {
            try
            {
                string head;
                if (CrashSkipPatch.ProdProbes[e.ProbeIdx] < 1f) head = "crashskip prod t+0.5: ";
                else                                          head = "crashskip prod t+2: ";

                int layer = int.MinValue;
                try { layer = e.Go.layer; } catch (Exception) { layer = int.MinValue; }

                string vis = "n/a", ro = "n/a", mode = "n/a";
                try { CrashSkipPatch.ArmRenderFlags(e.Ps, out ro, out mode, out vis); } catch (Exception) { }

                string bnd, px;
                CrashSkipPatch.ArmPixelAndBounds(e.Ps, e.Ref, out bnd, out px);
                string csim = CrashSkipPatch.SimSpaceText(e.Ps);

                BeamLog.Info(head
                             + "kill=" + e.Kill.ToString(CultureInfo.InvariantCulture)
                             + " act=" + CrashSkipPatch.ActiveOf(e.Go)
                             + " par=" + CrashSkipPatch.Paren(e.Go)
                             + " layer=" + CrashSkipPatch.LayerText(layer)
                             + " parts=" + CrashSkipPatch.SumParticles(e.Ps)
                             + " vis=" + vis
                             + " csim=" + csim
                             + " bnd=" + bnd
                             + " px=" + px
                             + " sz=" + BeforeArrow39(CrashSkipPatch.V39RaiseSize(e.Ps, 0f)));
            }
            catch (Exception) { }
        }

        private static bool Flag39(bool flag) { return flag; }

        private static bool Positive39(float v) { return v > 0f; }

        private static string BeforeArrow39(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s)) return "n/a";
                int k = s.LastIndexOf("->", StringComparison.Ordinal);
                if (k < 0) return s;
                return s.Substring(0, k);
            }
            catch (Exception) { return "n/a"; }
        }

        private static string AfterArrow39(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s)) return "n/a";
                int k = s.LastIndexOf("->", StringComparison.Ordinal);
                if (k < 0) return s;
                return s.Substring(k + 2);
            }
            catch (Exception) { return "n/a"; }
        }

        private static object Call39(MethodInfo m, object instance)
        {
            if (m == null || instance == null) return null;
            try { return m.Invoke(instance, null); }
            catch (Exception) { return null; }
        }

        private static string PlayState39(Component[] ps)
        {
            try
            {
                Component p = FirstAlive39(ps);
                if (p == null) return "n/a";
                object v = Call39(CrashSkipPatch.PsGetIsPlaying, p);
                if (v is bool) return ((bool)v) ? "True" : "False";
                return "n/a";
            }
            catch (Exception) { return "n/a"; }
        }

        private static string MaxP39(Component[] ps, int floor)
        {
            string outStr = "n/a";
            if (ps == null) return outStr;
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    if (CrashSkipPatch.PsGetMain == null || CrashSkipPatch.MainGetMaxParticles == null) continue;

                    object mn = Call39(CrashSkipPatch.PsGetMain, p);
                    object curBox = Call39(CrashSkipPatch.MainGetMaxParticles, mn);
                    if (!(curBox is int)) continue;

                    if ((int)curBox < floor && CrashSkipPatch.MainSetMaxParticles != null)
                        CrashSkipPatch.MainSetMaxParticles.Invoke(mn, new object[] { floor });

                    object mn2 = Call39(CrashSkipPatch.PsGetMain, p);
                    object back = Call39(CrashSkipPatch.MainGetMaxParticles, mn2);
                    if (back is int && outStr == "n/a") outStr = ((int)back).ToString(CultureInfo.InvariantCulture);
                }
                catch (Exception) { }
            }
            return outStr;
        }

        private static Component FirstAlive39(Component[] ps)
        {
            if (ps == null) return null;
            for (int i = 0; i < ps.Length; i++)
            {
                Component p = ps[i];
                if (!BeamReflection.IsDead(p)) return p;
            }
            return null;
        }

        private static void Kill39(GameObject go)
        {
            try
            {
                if (go != null && !BeamReflection.IsDead(go)) UnityEngine.Object.Destroy(go);
            }
            catch (Exception) { }
        }
    }

    internal static class CrashSkipPix
    {
        private sealed class Arm
        {
            internal string Id;
            internal string Kind;
            internal float Offset;
        }

        private sealed class Entry
        {
            internal GameObject Go;
            internal Component[] Ps;
            internal Renderer Rend;
            internal Camera Cam;
            internal float T0;
            internal string Id;
            internal int Kill;
            internal Group Grp;
            internal List<Material> Insts;
            internal bool MatErr;
            internal bool Finished;
            internal bool WaitLogged;
            internal int Waits;
        }

        private sealed class Group
        {
            internal int Kill;
            internal int Arms;
            internal int Done;
            internal bool AnySample;
            internal Renderer BodyRend;
            internal bool SpawnOk;
            internal int SpawnDiff = -1;
            internal float SpawnLumAvg, SpawnLumMax;
            internal string SpawnRect = "n/a";
            internal int SpawnPx = -1;
            internal string SpawnOn = "n/a";
            internal bool SampleOk;
            internal int SampleDiff = -1;
            internal float SampleLumAvg, SampleLumMax;
            internal string SampleRect = "n/a";
            internal int SamplePx = -1;
            internal string Ctrl = "n/a";
            internal string Src = "n/a";
            internal string ErrSnap;
        }

        private sealed class Ctx
        {
            internal Vector3 Pos;
            internal Camera Cam;
            internal Vector3 Right;
            internal Vector3 Up;
            internal float Dist;
            internal float Unit;
            internal float ViewH;
            internal string Axis;
            internal int Kill;
        }

        private static readonly List<Entry> _list = new List<Entry>();
        private static readonly List<Group> _groups = new List<Group>();
        private static int _pixSeq;

        internal static int KillSeq42 { get { return _pixSeq; } }
        private static bool _envDone;
        private static int _warnCount;
        private static int _waitCount;
        private static int _capWarnCount;

        internal static Material MatC;
        internal static string MatCSrc = "MISS";
        internal static Shader ShaderC2;

        private static RenderTexture _rt;
        private static Texture2D _tex;
        private static Color32[] _bufA, _bufB;
        private static int _rtW, _rtH;
        private static string _rtSrc = "n/a";

        private static bool Flag41(bool flag) { return flag; }

        private static object Call41(MethodInfo m, object instance)
        {
            if (m == null || instance == null) return null;
            try { return m.Invoke(instance, null); }
            catch (Exception) { return null; }
        }

        private static string Sanitize41(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s)) return "n/a";
                string t = s.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
                if (t.Length > 96) t = t.Substring(0, 96) + "…";
                return t;
            }
            catch (Exception) { return "n/a"; }
        }

        private static string Half41(string s, bool before)
        {
            try
            {
                if (string.IsNullOrEmpty(s)) return "n/a";
                int k = s.LastIndexOf("->", StringComparison.Ordinal);
                if (k < 0) return s;
                return before ? s.Substring(0, k) : s.Substring(k + 2);
            }
            catch (Exception) { return "n/a"; }
        }

        private static Component FirstAlive41(Component[] ps)
        {
            if (ps == null) return null;
            for (int i = 0; i < ps.Length; i++)
            {
                Component p = ps[i];
                if (!BeamReflection.IsDead(p)) return p;
            }
            return null;
        }

        private static Renderer RendererOf41(Component p)
        {
            try
            {
                if (p == null) return null;
                Renderer r = Call41(CrashSkipPatch.PsGetRenderer, p) as Renderer;
                if (r != null) return r;
                if (CrashSkipPatch.PsRendererType == null) return null;
                return p.GetComponent(CrashSkipPatch.PsRendererType) as Renderer;
            }
            catch (Exception) { return null; }
        }

        private static Renderer WhaleRenderer41(object ac)
        {
            try
            {
                Component c = ac as Component;
                if (c == null) return null;
                Component[] all = null;
                try { all = c.GetComponentsInChildren(typeof(Renderer), true); }
                catch (Exception) { all = null; }
                if (all == null) return null;
                for (int i = 0; i < all.Length; i++)
                {
                    try
                    {
                        Renderer r = all[i] as Renderer;
                        if (r == null) continue;
                        if (!r.enabled) continue;
                        if (BeamReflection.IsDead(r.gameObject)) continue;
                        return r;
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
            return null;
        }

        private static void BuildFrame41(Ctx c)
        {
            c.Cam = null; c.Right = Vector3.right; c.Up = Vector3.up;
            c.Dist = 0f; c.ViewH = CrashSkipPatch.V39UnitMin;
            c.Unit = CrashSkipPatch.V39UnitFrac * CrashSkipPatch.V39UnitMin; c.Axis = "fallback";
            try
            {
                try { c.Cam = Camera.main; } catch (Exception) { c.Cam = null; }
                if (c.Cam == null)
                {
                    Camera[] all = null;
                    try { all = Camera.allCameras; } catch (Exception) { all = null; }
                    float best = float.MinValue;
                    if (all != null)
                    {
                        for (int i = 0; i < all.Length; i++)
                        {
                            Camera cc = all[i];
                            if (cc == null) continue;
                            float dep = 0f;
                            try { dep = cc.depth; } catch (Exception) { dep = 0f; }
                            if (dep > best) { best = dep; c.Cam = cc; }
                        }
                    }
                }

                float fov = 0f, aspect = 0f;
                if (c.Cam != null)
                {
                    c.Axis = "cam";
                    try { c.Right = c.Cam.transform.right; } catch (Exception) { c.Right = Vector3.right; }
                    try { c.Up = c.Cam.transform.up; } catch (Exception) { c.Up = Vector3.up; }
                    c.Dist = Vector3.Distance(c.Cam.transform.position, c.Pos);
                    try { fov = c.Cam.fieldOfView; } catch (Exception) { fov = 0f; }
                    try { aspect = c.Cam.aspect; } catch (Exception) { aspect = 0f; }
                }

                if (c.Cam != null && fov > 0f && aspect > 0f)
                {
                    c.ViewH = 2f * c.Dist * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
                    c.Unit = CrashSkipPatch.V39UnitFrac * c.ViewH * aspect;
                    if (c.Unit <= 0f)
                    {
                        c.ViewH = CrashSkipPatch.V39UnitMin;
                        c.Unit = CrashSkipPatch.V39UnitFrac * CrashSkipPatch.V39UnitMin;
                    }
                }
                else
                {
                    c.ViewH = Mathf.Max(CrashSkipPatch.V39UnitMin, CrashSkipPatch.V39UnitFrac * c.Dist);
                    c.Unit = CrashSkipPatch.V39UnitFrac * c.ViewH;
                }
            }
            catch (Exception)
            {
                c.Cam = null; c.Axis = "fallback"; c.Right = Vector3.right; c.Up = Vector3.up;
            }
        }

        internal static void ResolveMatC()
        {
            if (!Flag41(CrashSkipPatch.PixGate)) return;
            try
            {
                if (MatC == null)
                {
                    for (int i = 0; i < CrashSkipPatch.PixMatCPaths.Length; i++)
                    {
                        Material m = null;
                        try { m = Resources.Load(CrashSkipPatch.PixMatCPaths[i]) as Material; }
                        catch (Exception) { m = null; }
                        if (m == null) continue;
                        MatC = m;
                        MatCSrc = "res:" + i.ToString(CultureInfo.InvariantCulture) + ":" + CrashSkipPatch.S(m.name);
                        break;
                    }
                }

                if (MatC == null)
                {
                    for (int i = 0; i < CrashSkipPatch.PixScanPaths.Length; i++)
                    {
                        UnityEngine.Object[] all = null;
                        try { all = Resources.LoadAll(CrashSkipPatch.PixScanPaths[i], typeof(Material)); }
                        catch (Exception) { all = null; }
                        if (all == null) continue;

                        Material pick = null; string pickName = null;
                        int hits = 0;
                        for (int k = 0; k < all.Length; k++)
                        {
                            Material mm = all[k] as Material;
                            if (mm == null) continue;
                            string nm = null;
                            try { nm = mm.name; } catch (Exception) { nm = null; }
                            if (string.IsNullOrEmpty(nm)) continue;
                            if (!nm.StartsWith(CrashSkipPatch.PixMatCName, StringComparison.OrdinalIgnoreCase)) continue;
                            hits++;
                            if (pick == null) { pick = mm; pickName = nm; continue; }
                            bool pickUw = pickName.IndexOf("_underwater", StringComparison.OrdinalIgnoreCase) >= 0;
                            bool thisUw = nm.IndexOf("_underwater", StringComparison.OrdinalIgnoreCase) >= 0;
                            if (pickUw && !thisUw) { pick = mm; pickName = nm; }
                        }
                        if (pick != null)
                        {
                            MatC = pick;
                            MatCSrc = ((hits > 1) ? ("scan:AMBIG:" + hits.ToString(CultureInfo.InvariantCulture) + ":") : "scan:")
                                      + CrashSkipPatch.S(pickName);
                            break;
                        }
                    }
                }
            }
            catch (Exception) { }
            if (MatC == null) MatCSrc = "MISS";

            try { if (ShaderC2 == null) ShaderC2 = Shader.Find(CrashSkipPatch.PixMatC2Unlit); }
            catch (Exception) { ShaderC2 = null; }
        }

        private static string ApplyMat41(Component[] ps, Material src, List<Material> insts, out string matB)
        {
            matB = "n/a";
            if (ps == null) return "ERR:no-ps";
            if (src == null) return "ERR:no-src";
            if (CrashSkipPatch.PixSetMaterial == null) return "ERR:no-setter";

            int n = 0;
            for (int i = 0; i < ps.Length; i++)
            {
                try
                {
                    Component p = ps[i];
                    if (BeamReflection.IsDead(p)) continue;
                    Renderer r = RendererOf41(p);
                    if (r == null) continue;

                    Material copy = null;
                    try { copy = new Material(src); } catch (Exception) { copy = null; }
                    if (copy == null) continue;

                    try { CrashSkipPatch.PixSetMaterial.Invoke(r, new object[] { copy }); }
                    catch (Exception) { try { UnityEngine.Object.Destroy(copy); } catch (Exception) { } continue; }

                    Material back = Call41(CrashSkipPatch.RendGetMaterial, r) as Material;
                    if (insts != null)
                    {
                        insts.Add(copy);
                        if (back != null && !object.ReferenceEquals(back, copy)) insts.Add(back);
                    }
                    string nm = null;
                    if (back != null) { try { nm = back.name; } catch (Exception) { nm = null; } }
                    if (string.IsNullOrEmpty(nm)) { try { nm = copy.name; } catch (Exception) { nm = null; } }
                    if (matB == "n/a" && !string.IsNullOrEmpty(nm)) matB = CrashSkipPatch.S(nm);
                    n++;
                }
                catch (Exception) { }
            }
            if (n == 0) return "ERR:no-renderer";
            return "OK:" + n.ToString(CultureInfo.InvariantCulture);
        }

        private static string EnsureFb41(Camera cam)
        {
            _rtSrc = "n/a";
            int w = 0, h = 0;
            try
            {
                w = (int)(cam.pixelWidth * CrashSkipPatch.PixRtScale);
                h = (int)(cam.pixelHeight * CrashSkipPatch.PixRtScale);
                if (w < 1) w = 1;
                if (h < 1) h = 1;
                if (w > CrashSkipPatch.PixRtMaxW)
                {
                    float k = (float)CrashSkipPatch.PixRtMaxW / (float)w;
                    w = CrashSkipPatch.PixRtMaxW;
                    h = (int)(h * k);
                    if (h < 1) h = 1;
                }
            }
            catch (Exception) { return "ERR:cam-size"; }

            if (_rt != null && _tex != null && _rtW == w && _rtH == h) { _rtSrc = "reuse"; return "none"; }

            try { if (_rt != null) { try { _rt.Release(); } catch (Exception) { } UnityEngine.Object.Destroy(_rt); } }
            catch (Exception) { }
            try { if (_tex != null) UnityEngine.Object.Destroy(_tex); } catch (Exception) { }
            _rt = null; _tex = null; _bufA = null; _bufB = null;

            try
            {
                _rt = new RenderTexture(w, h, 24);
                if (_rt == null) return "ERR:rt-null";
                _rt.enableRandomWrite = false;
                if (!_rt.Create()) return "ERR:rt-create";
                _tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                if (_tex == null) return "ERR:tex-null";
                _bufA = new Color32[w * h];
                _bufB = new Color32[w * h];
                _rtW = w; _rtH = h; _rtSrc = "new";
                return "none";
            }
            catch (Exception e)
            {
                _rt = null; _tex = null; _bufA = null; _bufB = null;
                return "ERR:" + Sanitize41(e.Message);
            }
        }

        private static string RenderCam41(Camera cam)
        {
            try
            {
                RenderTexture save = cam.targetTexture;
                try
                {
                    cam.targetTexture = _rt;
                    cam.Render();
                }
                finally
                {
                    try { cam.targetTexture = save; } catch (Exception) { }
                }
                return "none";
            }
            catch (Exception e) { return Sanitize41(e.Message); }
        }

        private static string Capture41(Color32[] dst)
        {
            try
            {
                RenderTexture.active = _rt;
                _tex.ReadPixels(new Rect(0f, 0f, (float)_rtW, (float)_rtH), 0, 0);
                _tex.Apply();
                Color32[] got = _tex.GetPixels32();
                if (got == null || dst == null || got.Length < _rtW * _rtH) return "ERR:readback";
                Array.Copy(got, dst, _rtW * _rtH);
                return "none";
            }
            catch (Exception e) { return Sanitize41(e.Message); }
            finally { try { RenderTexture.active = null; } catch (Exception) { } }
        }

        private static bool SetRo41(Renderer r, bool v)
        {
            try
            {
                if (r == null || CrashSkipPatch.PixSetForceRenderingOff == null) return false;
                CrashSkipPatch.PixSetForceRenderingOff.Invoke(r, new object[] { v });
                return true;
            }
            catch (Exception) { return false; }
        }

        private static bool GetRo41(Renderer r)
        {
            object v = Call41(CrashSkipPatch.RendGetForceRenderingOff, r);
            return (v is bool) && (bool)v;
        }

        private static Rect RectOf41(Renderer[] rs, Camera cam, out string pxTxt, out string bndTxt)
        {
            pxTxt = "n/a"; bndTxt = "n/a";
            Rect rect = new Rect(0f, 0f, 0f, 0f);
            try
            {
                float minX = float.MaxValue, minY = float.MaxValue;
                float maxX = float.MinValue, maxY = float.MinValue;
                bool any = false;

                for (int k = 0; k < rs.Length; k++)
                {
                    Renderer r = rs[k];
                    if (r == null || BeamReflection.IsDead(r)) continue;
                    Bounds b = r.bounds;
                    if (bndTxt == "n/a")
                    {
                        bndTxt = "(" + CrashSkipPatch.F1(b.center.x) + "," + CrashSkipPatch.F1(b.center.y) + ","
                                 + CrashSkipPatch.F1(b.center.z) + "|" + CrashSkipPatch.F1(b.size.x) + ","
                                 + CrashSkipPatch.F1(b.size.y) + "," + CrashSkipPatch.F1(b.size.z) + ")";
                    }
                    float h = b.size.y;
                    Vector3 vpc = cam.WorldToViewportPoint(b.center);
                    float denom = 2f * vpc.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                    if (pxTxt == "n/a" && denom > 0f && h > 0f) pxTxt = CrashSkipPatch.F1(h / denom * cam.pixelHeight);

                    for (int i = 0; i < 8; i++)
                    {
                        Vector3 corner = new Vector3(
                            ((i & 1) == 0) ? b.min.x : b.max.x,
                            ((i & 2) == 0) ? b.min.y : b.max.y,
                            ((i & 4) == 0) ? b.min.z : b.max.z);
                        Vector3 vp = cam.WorldToViewportPoint(corner);
                        if (vp.z <= 0f) continue;
                        float sx = vp.x * (float)_rtW;
                        float sy = vp.y * (float)_rtH;
                        if (sx < minX) minX = sx;
                        if (sx > maxX) maxX = sx;
                        if (sy < minY) minY = sy;
                        if (sy > maxY) maxY = sy;
                        any = true;
                    }
                }
                if (!any || maxX <= minX || maxY <= minY) return rect;

                minX -= CrashSkipPatch.PixRectPad; minY -= CrashSkipPatch.PixRectPad;
                maxX += CrashSkipPatch.PixRectPad; maxY += CrashSkipPatch.PixRectPad;
                if (minX < 0f) minX = 0f;
                if (minY < 0f) minY = 0f;
                if (maxX > (float)_rtW) maxX = (float)_rtW;
                if (maxY > (float)_rtH) maxY = (float)_rtH;
                float w = Mathf.Round(maxX - minX);
                float h2 = Mathf.Round(maxY - minY);
                if (w < 1f || h2 < 1f) return rect;
                rect = new Rect(Mathf.Round(minX), Mathf.Round(minY), w, h2);
                return rect;
            }
            catch (Exception) { return new Rect(0f, 0f, 0f, 0f); }
        }

        private static string RectText41(Rect r)
        {
            return CrashSkipPatch.F1(r.width) + "x" + CrashSkipPatch.F1(r.height)
                 + "@" + CrashSkipPatch.F1(r.x) + "," + CrashSkipPatch.F1(r.y);
        }

        private static string AbPair41(Renderer[] rs, Camera cam, out int diff, out float lumAvg, out float lumMax,
                                       out string rectTxt, out string pxTxt, out string bndTxt)
        {
            diff = -1; lumAvg = 0f; lumMax = 0f; rectTxt = "n/a"; pxTxt = "n/a"; bndTxt = "n/a";
            try
            {
                if (cam == null || rs == null || rs.Length == 0) return "ERR:no-target";
                if (CrashSkipPatch.PixSetForceRenderingOff == null) return "ERR:no-setRO";
                if (!cam.enabled) return "ERR:cam-disabled";

                string fberr = EnsureFb41(cam);
                if (fberr != "none") return fberr;

                Rect rect = RectOf41(rs, cam, out pxTxt, out bndTxt);
                rectTxt = RectText41(rect);
                if (rect.width <= 0f || rect.height <= 0f) return "ERR:rect-degenerate";
                int n = (int)(rect.width * rect.height);
                if (_bufA == null || _bufB == null || n > _bufA.Length) return "ERR:buf-size";

                bool[] was = new bool[rs.Length];
                for (int i = 0; i < rs.Length; i++)
                {
                    was[i] = GetRo41(rs[i]);
                    SetRo41(rs[i], true);
                }

                string err = "none";
                try
                {
                    err = RenderCam41(cam);
                    if (err == "none") err = Capture41(_bufA);
                    if (err != "none") return err;

                    for (int i = 0; i < rs.Length; i++) SetRo41(rs[i], false);
                    err = RenderCam41(cam);
                    if (err == "none") err = Capture41(_bufB);
                    if (err != "none") return err;
                }
                finally
                {
                    for (int i = 0; i < rs.Length; i++) SetRo41(rs[i], was[i]);
                }

                int x0 = (int)rect.x, y0 = (int)rect.y;
                int rw = (int)rect.width, rh = (int)rect.height;
                if (x0 < 0) { rw += x0; x0 = 0; }
                if (y0 < 0) { rh += y0; y0 = 0; }
                if (x0 + rw > _rtW) rw = _rtW - x0;
                if (y0 + rh > _rtH) rh = _rtH - y0;
                if (rw < 1 || rh < 1) return "ERR:rect-degenerate";

                int cnt = 0; float sum = 0f; float mx = 0f;
                for (int y = 0; y < rh; y++)
                {
                    int row = (y0 + y) * _rtW;
                    for (int x = 0; x < rw; x++)
                    {
                        int i = row + x0 + x;
                        Color32 a = _bufA[i], b = _bufB[i];
                        int d = Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
                        if (d <= CrashSkipPatch.PixEps) continue;
                        cnt++;
                        float dl = 0.299f * (b.r - a.r) + 0.587f * (b.g - a.g) + 0.114f * (b.b - a.b);
                        sum += dl;
                        if (Mathf.Abs(dl) > Mathf.Abs(mx)) mx = dl;
                    }
                }
                diff = cnt;
                if (cnt > 0) lumAvg = sum / (float)cnt;
                lumMax = mx;
                return "none";
            }
            catch (Exception e) { return Sanitize41(e.Message); }
        }

        private static string ParticleSummary41(Component[] ps)
        {
            try
            {
                Component p = FirstAlive41(ps);
                if (p == null) return "col=n/a csize=n/a aN=n/a n=0";
                if (CrashSkipPatch.PixGetParticles == null || CrashSkipPatch.GetParticleCount == null)
                    return "col=n/a csize=n/a aN=n/a n=0";

                object pc = Call41(CrashSkipPatch.GetParticleCount, p);
                if (!(pc is int)) return "col=n/a csize=n/a aN=n/a n=0";
                int count = (int)pc;
                if (count <= 0) return "col=n/a csize=n/a aN=n/a n=0";
                if (count > 4096) count = 4096;
                if (CrashSkipPatch.PixParticleArrayType == null) return "col=n/a csize=n/a aN=n/a n=" + count.ToString(CultureInfo.InvariantCulture);

                Array arr = null;
                try { arr = Array.CreateInstance(CrashSkipPatch.PixParticleArrayType.GetElementType(), count); }
                catch (Exception) { arr = null; }
                if (arr == null) return "col=n/a csize=n/a aN=n/a n=" + count.ToString(CultureInfo.InvariantCulture);

                object rv = null;
                try { rv = CrashSkipPatch.PixGetParticles.Invoke(p, new object[] { arr }); }
                catch (Exception) { rv = null; }
                if (!(rv is int)) return "col=n/a csize=n/a aN=n/a n=" + count.ToString(CultureInfo.InvariantCulture);
                int got = (int)rv;
                if (got <= 0) return "col=n/a csize=n/a aN=n/a n=0";

                string col = "n/a", csize = "n/a";
                int aN = 0;
                for (int i = 0; i < got; i++)
                {
                    object pt = arr.GetValue(i);
                    if (pt == null) continue;
                    if (col == "n/a" && CrashSkipPatch.PixParticleGetCurrentColor != null)
                    {
                        object c = null;
                        try { c = CrashSkipPatch.PixParticleGetCurrentColor.Invoke(pt, new object[] { p }); }
                        catch (Exception) { c = null; }
                        Color32 c32 = (c is Color32) ? (Color32)c : default(Color32);
                        if (c != null)
                        {
                            col = "(" + c32.r.ToString(CultureInfo.InvariantCulture) + "," + c32.g.ToString(CultureInfo.InvariantCulture)
                                + "," + c32.b.ToString(CultureInfo.InvariantCulture) + "," + c32.a.ToString(CultureInfo.InvariantCulture) + ")";
                            if (c32.a > 2) aN++;
                        }
                    }
                    if (csize == "n/a" && CrashSkipPatch.PixParticleGetCurrentSize != null)
                    {
                        object s = null;
                        try { s = CrashSkipPatch.PixParticleGetCurrentSize.Invoke(pt, new object[] { p }); }
                        catch (Exception) { s = null; }
                        if (s is float) csize = CrashSkipPatch.F3((float)s);
                        else if (s != null) { try { csize = CrashSkipPatch.F3(Convert.ToSingle(s)); } catch (Exception) { csize = "n/a"; } }
                    }
                }
                return "col=" + col + " csize=" + csize + " aN=" + aN.ToString(CultureInfo.InvariantCulture)
                     + " n=" + got.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception) { return "col=n/a csize=n/a aN=n/a n=0"; }
        }

        private static void Warn41(string body)
        {
            try
            {
                if (_warnCount >= 3) return;
                _warnCount++;
                BeamLog.Info("FWpix warn: " + Sanitize41(body));
            }
            catch (Exception) { }
        }

        internal static void CapWarn41(string body)
        {
            try
            {
                if (_capWarnCount >= CrashSkipPatch.MistCapWarn) return;
                _capWarnCount++;
                BeamLog.Info("FWmist warn: " + Sanitize41(body));
            }
            catch (Exception) { }
        }

        private static void Wait41(Entry e, string reason, float t)
        {
            try
            {
                if (_waitCount >= 8) return;
                if (e != null && e.Waits >= 2) return;
                if (e != null) e.Waits++;
                _waitCount++;
                BeamLog.Info("FWpix wait: "
                             + "arm=" + CrashSkipPatch.S(e == null ? "n/a" : e.Id)
                             + " kill=" + (e == null ? "n/a" : e.Kill.ToString(CultureInfo.InvariantCulture))
                             + " t=" + CrashSkipPatch.F3(t)
                             + " reason=" + reason);
            }
            catch (Exception) { }
        }

        private static void Drop41(int kill, string id, string reason, float t)
        {
            try
            {
                BeamLog.Info("FWpix drop: "
                             + "arm=" + CrashSkipPatch.S(id)
                             + " kill=" + kill.ToString(CultureInfo.InvariantCulture)
                             + " t=" + CrashSkipPatch.F3(t)
                             + " reason=" + reason);
            }
            catch (Exception) { }
        }

        private static void Arm41(Ctx c, Arm a, string src, string mat2src, string matB, string sz, string rate,
                                  int layerBefore, int layerAfter, Vector3 pos, string bnd, string px,
                                  int parts, string roWas, string err)
        {
            try
            {
                BeamLog.Info("FWpix arm: "
                             + "id=" + CrashSkipPatch.S(a.Id)
                             + " kill=" + c.Kill.ToString(CultureInfo.InvariantCulture)
                             + " src=" + src
                             + " mat2src=" + mat2src
                             + " matB=" + matB
                             + " sz=" + sz
                             + " rate=" + rate
                             + " layer=" + CrashSkipPatch.LayerText(layerBefore) + "->" + CrashSkipPatch.LayerText(layerAfter)
                             + " pos=(" + CrashSkipPatch.V(pos) + ")"
                             + " bnd=" + bnd
                             + " px=" + px
                             + " parts=" + parts.ToString(CultureInfo.InvariantCulture)
                             + " roWas=" + roWas
                             + " err=" + err);
            }
            catch (Exception) { }
        }

        private static void ArmT41(Entry e, float t)
        {
            try
            {
                int layer = int.MinValue;
                try { layer = e.Go.layer; } catch (Exception) { layer = int.MinValue; }

                string vis = "n/a", ro = "n/a", mode = "n/a";
                try { CrashSkipPatch.ArmRenderFlags(e.Ps, out ro, out mode, out vis); } catch (Exception) { }

                string bnd, px;
                try { CrashSkipPatch.ArmPixelAndBounds(e.Ps, e.Cam, out bnd, out px); }
                catch (Exception) { bnd = "n/a"; px = "n/a"; }

                string onTxt = "F";
                try
                {
                    bool on = InView41(e);
                    onTxt = on ? "T" : "F";
                }
                catch (Exception) { }

                BeamLog.Info("FWpix arm t+2: "
                             + "arm=" + CrashSkipPatch.S(e.Id)
                             + " kill=" + e.Kill.ToString(CultureInfo.InvariantCulture)
                             + " t=" + CrashSkipPatch.F3(t)
                             + " parts=" + CrashSkipPatch.SumParticles(e.Ps)
                             + " layer=" + CrashSkipPatch.LayerText(layer)
                             + " vis=" + vis
                             + " on=" + onTxt
                             + " vp=" + Vp41(e)
                             + " bnd=" + bnd
                             + " px=" + px
                             + " ro=" + ro
                             + " " + ParticleSummary41(e.Ps));
            }
            catch (Exception) { }
        }

        private static void Diff41(string id, int kill, float t, string rectTxt, string pxTxt, string bndTxt,
                                  int diff, float lumMax, float lumAvg, string ctrl, string verdict, string src,
                                  string err)
        {
            try
            {
                float pct = -1f;
                try
                {
                    string head = rectTxt;
                    int at = head.IndexOf('@');
                    if (at > 0) head = head.Substring(0, at);
                    string[] wh = head.Split('x');
                    float w = 0f, h = 0f;
                    if (wh.Length == 2)
                    {
                        w = float.Parse(wh[0], CultureInfo.InvariantCulture);
                        h = float.Parse(wh[1], CultureInfo.InvariantCulture);
                    }
                    if (w > 0f && h > 0f && diff >= 0) pct = (float)diff / (w * h) * 100f;
                }
                catch (Exception) { pct = -1f; }

                BeamLog.Info("FWpix diff: "
                             + "id=" + CrashSkipPatch.S(id)
                             + " kill=" + kill.ToString(CultureInfo.InvariantCulture)
                             + " t=" + CrashSkipPatch.F3(t)
                             + " rect=" + rectTxt
                             + " px=" + pxTxt
                             + " bnd=" + bndTxt
                             + " diff=" + diff.ToString(CultureInfo.InvariantCulture)
                             + " diffPct=" + (pct < 0f ? "n/a" : CrashSkipPatch.F3(pct))
                             + " dLumMax=" + CrashSkipPatch.F3(lumMax)
                             + " dLumAvg=" + CrashSkipPatch.F3(lumAvg)
                             + " ctrl=" + ctrl
                             + " rt=" + _rtW.ToString(CultureInfo.InvariantCulture) + "x" + _rtH.ToString(CultureInfo.InvariantCulture)
                             + " fb=" + _rtSrc
                             + " verdict=" + verdict
                             + " src=" + src
                             + " err=" + err);
            }
            catch (Exception) { }
        }

        private static void Env41(Camera cam)
        {
            try
            {
                string fog = "n/a", fogMode = "n/a", fogDen = "n/a", fogCol = "n/a";
                string ambMode = "n/a", ambLight = "n/a", ambInt = "n/a";
                try { fog = RenderSettings.fog ? "True" : "False"; } catch (Exception) { }
                try { fogMode = RenderSettings.fogMode.ToString(); } catch (Exception) { }
                try { fogDen = CrashSkipPatch.F3(RenderSettings.fogDensity); } catch (Exception) { }
                try { fogCol = C41(RenderSettings.fogColor); } catch (Exception) { }
                try { ambMode = RenderSettings.ambientMode.ToString(); } catch (Exception) { }
                try { ambLight = C41(RenderSettings.ambientLight); } catch (Exception) { }
                try { ambInt = CrashSkipPatch.F3(RenderSettings.ambientIntensity); } catch (Exception) { }

                string clear = "n/a", depthTex = "n/a", path = "n/a", hdr = "n/a", msaa = "n/a";
                string tex = "n/a", en = "n/a", cd32 = "n/a";
                try { clear = cam.clearFlags.ToString(); } catch (Exception) { }
                try { depthTex = cam.depthTextureMode.ToString(); } catch (Exception) { }
                try { path = cam.renderingPath.ToString(); } catch (Exception) { }
                try { hdr = cam.allowHDR ? "True" : "False"; } catch (Exception) { }
                try { msaa = cam.allowMSAA ? "True" : "False"; } catch (Exception) { }
                try
                {
                    RenderTexture tt = cam.targetTexture;
                    tex = (tt == null) ? "none" : (tt.width.ToString(CultureInfo.InvariantCulture) + "x"
                                                   + tt.height.ToString(CultureInfo.InvariantCulture));
                }
                catch (Exception) { }
                try { en = cam.enabled ? "True" : "False"; } catch (Exception) { }
                try
                {
                    float[] cds = cam.layerCullDistances;
                    if (cds != null)
                    {
                        System.Text.StringBuilder sb = new System.Text.StringBuilder();
                        for (int i = 0; i < cds.Length; i++)
                        {
                            if (i > 0) sb.Append(",");
                            sb.Append(cds[i].ToString("F0", CultureInfo.InvariantCulture));
                        }
                        cd32 = sb.ToString();
                    }
                }
                catch (Exception) { }

                string rp = "n/a";
                try { rp = CrashSkipPatch.RenderPipelineName(); } catch (Exception) { }
                string time = "n/a";
                try { time = CrashSkipPatch.F3(Time.realtimeSinceStartup); } catch (Exception) { }

                BeamLog.Info("FWpix env: "
                             + "fog=" + fog
                             + " fogMode=" + fogMode
                             + " fogDensity=" + fogDen
                             + " fogColor=" + fogCol
                             + " ambMode=" + ambMode
                             + " ambLight=" + ambLight
                             + " ambInt=" + ambInt
                             + " clear=" + clear
                             + " depthTex=" + depthTex
                             + " path=" + path
                             + " hdr=" + hdr
                             + " msaa=" + msaa
                             + " tex=" + tex
                             + " en=" + en
                             + " cd32=" + cd32
                             + " rp=" + rp
                             + " time=" + time);
            }
            catch (Exception) { }
        }

        private static string C41(Color c)
        {
            try
            {
                return "(" + CrashSkipPatch.F3(c.r) + "," + CrashSkipPatch.F3(c.g) + ","
                     + CrashSkipPatch.F3(c.b) + "," + CrashSkipPatch.F3(c.a) + ")";
            }
            catch (Exception) { return "n/a"; }
        }

        private static Vector3 RefPoint41(Entry e)
        {
            try
            {
                if (e != null && e.Rend != null && !BeamReflection.IsDead(e.Rend)) return e.Rend.bounds.center;
            }
            catch (Exception) { }
            try { if (e != null && e.Go != null) return e.Go.transform.position; } catch (Exception) { }
            return Vector3.zero;
        }

        private static bool InView41(Entry e)
        {
            try { return CrashSkipPatch.InView(e == null ? null : e.Cam, RefPoint41(e)); }
            catch (Exception) { return false; }
        }

        private static string Vp41(Entry e)
        {
            try
            {
                if (e == null || e.Cam == null) return "n/a";
                Vector3 vp = e.Cam.WorldToViewportPoint(RefPoint41(e));
                return "(" + CrashSkipPatch.F3(vp.x) + "," + CrashSkipPatch.F3(vp.y) + "," + CrashSkipPatch.F3(vp.z) + ")";
            }
            catch (Exception) { return "n/a"; }
        }

        private static void Kill41(GameObject go, List<Material> insts)
        {
            try { if (go != null && !BeamReflection.IsDead(go)) UnityEngine.Object.Destroy(go); }
            catch (Exception) { }
            if (insts == null) return;
            for (int i = 0; i < insts.Count; i++)
            {
                try
                {
                    Material m = insts[i];
                    if (m != null) UnityEngine.Object.Destroy(m);
                }
                catch (Exception) { }
            }
        }

        internal static void Spawn(object ac, GameObject blood, Vector3 pos)
        {
            try
            {
                if (!Flag41(CrashSkipPatch.PixGate)) { _pixSeq++; return; }
                if (Flag41(CrashSkipPatch.PixOnce) && _pixSeq > 0) return;
                if (!Flag41(CrashSkipPatch.PixArmGate)) { _pixSeq++; return; }
                if (_pixSeq >= CrashSkipPatch.PixMaxSamples)
                {
                    CapWarn41("sample cap reached (PixMaxSamples=" + CrashSkipPatch.PixMaxSamples.ToString(CultureInfo.InvariantCulture) + ")");
                    return;
                }
                _pixSeq++;
                int kill = _pixSeq;

                if (Flag41(CrashSkipPatch.MistCtrlGate) && CrashSkipMist.CtrlTxt42 != "OK")
                {
                    try { SelfCheck42(); } catch (Exception) { }
                }

                Ctx c = new Ctx();
                c.Pos = pos;
                c.Kill = kill;
                BuildFrame41(c);

                Group g = new Group();
                g.Kill = kill;
                _groups.Add(g);

                try
                {
                    g.BodyRend = WhaleRenderer41(ac);
                    if (g.BodyRend != null && c.Cam != null)
                    {
                        g.SpawnOn = CrashSkipPatch.InView(c.Cam, g.BodyRend.bounds.center) ? "T" : "F";
                        int d; float la, lm; string rt2, pxt, bnd;
                        string err = AbPair41(new Renderer[] { g.BodyRend }, c.Cam, out d, out la, out lm, out rt2, out pxt, out bnd);
                        if (err == "none" && d >= 0)
                        {
                            g.SpawnOk = true;
                            g.SpawnDiff = d; g.SpawnLumAvg = la; g.SpawnLumMax = lm; g.SpawnRect = rt2; g.SpawnPx = -1;
                            try { g.SpawnPx = (int)float.Parse(pxt, CultureInfo.InvariantCulture); } catch (Exception) { g.SpawnPx = -1; }
                        }
                    }
                }
                catch (Exception) { }

                Arm aT = new Arm();  aT.Id = "T";  aT.Kind = "asset"; aT.Offset = CrashSkipPatch.PixOffsetT;
                Arm aC = new Arm();  aC.Id = "C";  aC.Kind = "matC";  aC.Offset = CrashSkipPatch.PixOffsetC;
                Arm aC2 = new Arm(); aC2.Id = "C2"; aC2.Kind = "matC2"; aC2.Offset = CrashSkipPatch.PixOffsetC2;

                if (MatC == null) ResolveMatC();

                SpawnOne41(c, aT, aC, g, false);
                SpawnOne41(c, aC, aC, g, false);
                SpawnOne41(c, aC2, aC, g, false);
            }
            catch (Exception) { }
        }

        private static void SpawnOne41(Ctx c, Arm a, Arm srcArm, Group g, bool unused)
        {
            string src = "null", loadText = "null", err = "none";
            string mat2src = "asset";
            string matB = "n/a";
            int psCount = 0;
            int layerBefore = int.MinValue, layerAfter = int.MinValue;
            string szObs = "n/a", szW = "skip";
            string rateObs = "n/a", rateW = "skip";
            string playBefore = "n/a", playAfter = "n/a";
            int parts = -1;
            string bnd = "n/a", px = "n/a";
            string roWas = "n/a";
            GameObject go = null;
            Component[] ps = null;
            List<Material> insts = new List<Material>();
            Renderer rend = null;
            bool matErr = false;
            Vector3 armPos = c.Pos;

            try
            {
                armPos = c.Pos + c.Right * (a.Offset * c.Unit) + c.Up * (CrashSkipPatch.PixLift * c.ViewH);

                GameObject prefab = null;
                try
                {
                    prefab = Resources.Load(CrashSkipPatch.ArmPathBlood) as GameObject;
                    if (prefab != null) src = "res";
                }
                catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

                if (prefab == null)
                {
                    try
                    {
                        UnityEngine.Object[] all = Resources.LoadAll(CrashSkipPatch.ArmPathBlood, typeof(GameObject));
                        if (all != null)
                        {
                            for (int i = 0; i < all.Length; i++)
                            {
                                GameObject gg = all[i] as GameObject;
                                if (gg == null) continue;
                                prefab = gg; src = "resall"; break;
                            }
                        }
                    }
                    catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                }

                if (prefab == null) src = "null";
                else
                {
                    go = UnityEngine.Object.Instantiate(prefab, armPos, Quaternion.identity) as GameObject;
                    if (go == null) { src = "null"; if (err == "none") err = "ERR:instantiate-null"; }
                }
            }
            catch (Exception e) { err = CrashSkipPatch.ErrText(e); }

            if (go != null)
            {
                try { loadText = CrashSkipPatch.S(go.name); } catch (Exception) { loadText = "n/a"; }
                try { layerBefore = go.layer; } catch (Exception) { layerBefore = int.MinValue; }

                try { CrashSkipPatch.DisableAutoDestroy(go, true, out loadText); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try { ps = CrashSkipPatch.ParticleSystemsOf(go); } catch (Exception) { ps = null; }
                psCount = ps == null ? 0 : ps.Length;

                szObs   = Half41(CrashSkipPatch.V39RaiseSize(ps, 0f), true);
                rateObs = CrashSkipPatch.V39RateText(ps);
                playBefore = PlayState41(ps);

                szW = "err";
                try { szW = Half41(CrashSkipPatch.V39RaiseSize(ps, CrashSkipPatch.PixTSize), false); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                rateW = "err";
                try { rateW = CrashSkipPatch.ArmsForceRate(ps, CrashSkipPatch.PixTRate); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try { CrashSkipPatch.ForcePlayAll(ps); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }
                playAfter = PlayState41(ps);

                layerAfter = layerBefore;
                try { layerAfter = CrashSkipPatch.SetLayerRecursive(go); }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); }

                try
                {
                    if (a.Kind == "matC")
                    {
                        if (MatC == null) { mat2src = "ERR:no-matC"; matErr = true; }
                        else
                        {
                            string why;
                            string st = ApplyMat41(ps, MatC, insts, out matB);
                            if (st.StartsWith("OK", StringComparison.Ordinal)) mat2src = MatCSrc;
                            else { mat2src = "ERR:" + st; matErr = true; }
                            why = st;
                            if (why == null) why = "?";
                        }
                    }
                    else if (a.Kind == "matC2")
                    {
                        Material srcMat = null;
                        try
                        {
                            Renderer wr = g == null ? null : g.BodyRend;
                            if (wr != null && !BeamReflection.IsDead(wr))
                            {
                                Material sm = Call41(CrashSkipPatch.RendGetSharedMaterial, wr) as Material;
                                if (sm != null) { srcMat = sm; mat2src = "whale"; }
                            }
                        }
                        catch (Exception) { }
                        if (srcMat == null)
                        {
                            if (ShaderC2 == null) { try { ShaderC2 = Shader.Find(CrashSkipPatch.PixMatC2Unlit); } catch (Exception) { ShaderC2 = null; } }
                            if (ShaderC2 != null)
                            {
                                try { srcMat = new Material(ShaderC2); } catch (Exception) { srcMat = null; }
                                if (srcMat != null) mat2src = "unlitcolor";
                            }
                        }
                        if (srcMat == null) mat2src = "ERR:no-src";
                        else
                        {
                            string st = ApplyMat41(ps, srcMat, insts, out matB);
                            if (!st.StartsWith("OK", StringComparison.Ordinal)) { mat2src = "ERR:" + st; matErr = true; }
                            if (mat2src == "unlitcolor" && srcMat != null) insts.Add(srcMat);
                        }
                    }
                }
                catch (Exception e) { if (err == "none") err = CrashSkipPatch.ErrText(e); matErr = true; }

                try { CrashSkipPatch.ArmPixelAndBounds(ps, c.Cam, out bnd, out px); } catch (Exception) { }
                parts = CrashSkipPatch.SumParticles(ps);
                try
                {
                    Component p0 = FirstAlive41(ps);
                    if (p0 != null) rend = RendererOf41(p0);
                }
                catch (Exception) { rend = null; }
                roWas = (rend == null) ? "n/a" : (GetRo41(rend) ? "True" : "False");

                try
                {
                    while (_list.Count >= CrashSkipPatch.PixMaxLive && _list.Count > 0)
                    {
                        Entry oldest = _list[0];
                        _list.RemoveAt(0);
                        Kill41(oldest.Go, oldest.Insts);
                        Evict41(oldest);
                    }
                    Entry e = new Entry();
                    if (g != null && g.ErrSnap == null)
                        g.ErrSnap = Flag41(CrashSkipPatch.MistErrSnap) ? (g.BodyRend == null ? "no-renderer" : "none") : "n/a";
                    e.Go = go; e.Ps = ps; e.Rend = rend; e.Cam = c.Cam;
                    e.T0 = Time.realtimeSinceStartup;
                    e.Id = a.Id; e.Kill = c.Kill; e.Grp = g; e.Insts = insts; e.MatErr = matErr;
                    _list.Add(e);
                    if (g != null) g.Arms++;

                    try { UnityEngine.Object.Destroy(go, CrashSkipPatch.PixLifeSeconds); } catch (Exception) { }
                    for (int i = 0; i < insts.Count; i++)
                    {
                        try { UnityEngine.Object.Destroy(insts[i], CrashSkipPatch.PixLifeSeconds + 1f); } catch (Exception) { }
                    }
                }
                catch (Exception) { }
            }

            Arm41(c, a, src, mat2src, matB, szObs + "->" + szW, rateObs + ":" + rateW,
                  layerBefore, layerAfter, armPos, bnd, px, parts, roWas, err);

            if (go == null || rend == null)
            {
                if (g != null) { g.Done++; if (go == null) g.Arms++; }
                Drop41(c.Kill, a.Id, go == null ? "err" : "noParts", 0f);
            }
        }

        private static string PlayState41(Component[] ps)
        {
            try
            {
                Component p = FirstAlive41(ps);
                if (p == null) return "n/a";
                object v = Call41(CrashSkipPatch.PsGetIsPlaying, p);
                if (v is bool) return ((bool)v) ? "True" : "False";
                return "n/a";
            }
            catch (Exception) { return "n/a"; }
        }

        internal static void Tick()
        {
            try
            {
                if (!Flag41(CrashSkipPatch.PixGate)) return;

                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    Entry e = _list[i];
                    bool dead = false;
                    try { dead = e.Go == null || BeamReflection.IsDead(e.Go); } catch (Exception) { dead = true; }

                    if (!e.Finished)
                    {
                        if (dead) Finish41(e, "err", 0f);
                        else TickOne41(e);
                    }
                    if (e.Finished && dead) _list.RemoveAt(i);
                }

                for (int i = _groups.Count - 1; i >= 0; i--)
                {
                    Group g = _groups[i];
                    if (g.Done >= g.Arms && g.Arms > 0) { Conclude41(g); _groups.RemoveAt(i); }
                }
            }
            catch (Exception) { }
        }

        private static void TickOne41(Entry e)
        {
            try
            {
                float t = 0f;
                try { t = Time.realtimeSinceStartup - e.T0; } catch (Exception) { t = 0f; }

                if (t >= CrashSkipPatch.PixLifeSeconds) { Finish41(e, "neverOn", t); return; }
                if (t < CrashSkipPatch.PixMinT)
                {
                    if (!e.WaitLogged) { e.WaitLogged = true; Wait41(e, "tooEarly", t); }
                    return;
                }
                if (e.Cam == null || !e.Cam.enabled) { Wait41(e, "camOff", t); return; }
                if (!InView41(e)) { Wait41(e, "notOn", t); return; }

                Sample41(e, t);
            }
            catch (Exception) { }
        }

        private static void Finish41(Entry e, string reason, float t)
        {
            try
            {
                if (e == null || e.Finished) return;
                e.Finished = true;
                int parts = CrashSkipPatch.SumParticles(e.Ps);
                if (reason == "neverOn" && parts <= 0) reason = "noParts";
                Drop41(e.Kill, e.Id, reason, t);
                if (e.Grp != null) e.Grp.Done++;
            }
            catch (Exception) { }
        }

        private static void Sample41(Entry e, float t)
        {
            int diff = -1; float lumAvg = 0f, lumMax = 0f;
            string rectTxt = "n/a", pxTxt = "n/a", bndTxt = "n/a";
            string err = "none";
            try
            {
                ArmT41(e, t);

                Mist41(e, t);

                if (!_envDone) { _envDone = true; Env41(e.Cam); }

                if (e.Grp != null && e.Grp.Ctrl == "n/a") Body41(e.Grp, e.Cam);
                string ctrl = (e.Grp == null) ? "n/a" : e.Grp.Ctrl;

                Renderer[] rs = (e.Rend == null) ? new Renderer[0] : new Renderer[] { e.Rend };
                err = AbPair41(rs, e.Cam, out diff, out lumAvg, out lumMax, out rectTxt, out pxTxt, out bndTxt);

                string verdict;
                if (ctrl != "OK") verdict = "INVALID";
                else if (err != "none") verdict = "INVALID";
                else if (e.MatErr) verdict = "INVALID";
                else if (diff == 0) verdict = "NOTDRAWN";
                else if (lumAvg <= CrashSkipPatch.PixDarkLum) verdict = "DARK";
                else verdict = "DRAWN";

                Diff41(e.Id, e.Kill, t, rectTxt, pxTxt, bndTxt, diff, lumMax, lumAvg, ctrl, verdict, "arm",
                       err == "none" ? (e.MatErr ? "mat2src" : "none") : err);

                e.Finished = true;
                if (e.Grp != null) { e.Grp.Done++; e.Grp.AnySample = true; }
            }
            catch (Exception ex)
            {
                try { Diff41(e.Id, e.Kill, t, rectTxt, pxTxt, bndTxt, diff, lumMax, lumAvg, "n/a", "INVALID", "arm", Sanitize41(ex.Message)); }
                catch (Exception) { }
                try { e.Finished = true; if (e.Grp != null) e.Grp.Done++; } catch (Exception) { }
            }
        }

        private static void Body41(Group g, Camera cam)
        {
            try
            {
                if (g == null) return;
                bool live = false;
                try { live = g.BodyRend != null && !BeamReflection.IsDead(g.BodyRend); }
                catch (Exception) { live = false; }

                if (live)
                {
                    int d; float la, lm; string rt2, pxt, bnd;
                    string err = AbPair41(new Renderer[] { g.BodyRend }, cam, out d, out la, out lm, out rt2, out pxt, out bnd);
                    if (err == "none" && d >= 0)
                    {
                        g.SampleOk = true;
                        g.SampleDiff = d; g.SampleLumAvg = la; g.SampleLumMax = lm;
                        g.SampleRect = rt2; g.SamplePx = -1;
                        try { g.SamplePx = (int)float.Parse(pxt, CultureInfo.InvariantCulture); } catch (Exception) { g.SamplePx = -1; }
                    }
                }

                int d2 = -1; float a2 = 0f, m2 = 0f; string r2 = "n/a"; int p2 = -1; string src = "n/a";
                if (g.SampleOk) { d2 = g.SampleDiff; a2 = g.SampleLumAvg; m2 = g.SampleLumMax; r2 = g.SampleRect; p2 = g.SamplePx; src = "sample"; }
                else if (g.SpawnOk) { d2 = g.SpawnDiff; a2 = g.SpawnLumAvg; m2 = g.SpawnLumMax; r2 = g.SpawnRect; p2 = g.SpawnPx; src = "spawn"; }

                g.Ctrl = (d2 >= CrashSkipPatch.PixCtrlMin) ? "OK" : "BROKEN";
                if (Flag41(CrashSkipPatch.MistCtrlGate)) g.Ctrl = CtrlSess42();
                g.Src = src;
                if (g.Ctrl != "OK") Warn41("instrument control failed (ctrl=BROKEN)");
            }
            catch (Exception) { if (g != null) { g.Ctrl = "BROKEN"; g.Src = "err"; } }
        }

        private static bool _self42;

        private static string CtrlSess42()
        {
            try
            {
                if (!Flag41(CrashSkipPatch.MistCtrlGate)) return "n/a";
                string s = CrashSkipMist.CtrlTxt42;
                if (string.IsNullOrEmpty(s)) return "BROKEN";
                if (s == "n/a" || s == "off") return "BROKEN";
                return s;
            }
            catch (Exception) { return "BROKEN"; }
        }

        internal static void SelfCheck42()
        {
            if (!Flag41(CrashSkipPatch.MistCtrlGate)) return;
            try
            {
                if (_self42) return;
                Ctx c = new Ctx();
                c.Pos = Vector3.zero;
                BuildFrame41(c);
                Camera cam = c.Cam;
                if (cam == null || !cam.enabled) { CrashSkipMist.CtrlTxt42 = "PENDING"; return; }

                GameObject ball = null;
                Material unlit = null;
                try
                {
                    ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    if (ball == null) { CrashSkipMist.CtrlTxt42 = "BROKEN"; return; }
                    try { ball.transform.position = cam.transform.position + cam.transform.forward * CrashSkipPatch.MistCtrlDist; }
                    catch (Exception) { }
                    try { ball.transform.localScale = Vector3.one * CrashSkipPatch.MistCtrlScale; } catch (Exception) { }
                    try { CrashSkipPatch.SetLayerRecursive(ball); } catch (Exception) { }

                    Shader sh = null;
                    try { sh = Shader.Find(CrashSkipPatch.PixMatC2Unlit); } catch (Exception) { sh = null; }
                    if (sh != null) { try { unlit = new Material(sh); } catch (Exception) { unlit = null; } }

                    Renderer rend = null;
                    try { rend = ball.GetComponent(typeof(Renderer)) as Renderer; } catch (Exception) { rend = null; }
                    if (rend == null || unlit == null)
                    {
                        CrashSkipMist.CtrlTxt42 = "BROKEN";
                        Warn41("self-check control could not be built (no renderer/material)");
                        return;
                    }
                    if (CrashSkipPatch.PixSetMaterial != null)
                    {
                        try { CrashSkipPatch.PixSetMaterial.Invoke(rend, new object[] { unlit }); } catch (Exception) { }
                    }

                    float t0 = 0f;
                    try { t0 = Time.realtimeSinceStartup; } catch (Exception) { t0 = 0f; }

                    int d = -1; float la = 0f, lm = 0f;
                    string rt2, pxt, bnd;
                    string err = AbPair41(new Renderer[] { rend }, cam, out d, out la, out lm, out rt2, out pxt, out bnd);
                    string verdict;
                    if (err != "none") verdict = "INVALID";
                    else if (d == 0) verdict = "NOTDRAWN";
                    else if (la <= CrashSkipPatch.PixDarkLum) verdict = "DARK";
                    else verdict = "DRAWN";
                    Diff41("CTRL", 0, t0, rt2, pxt, bnd, d, lm, la, "OK", verdict, "self", err);

                    bool ok = (err == "none") && (d >= CrashSkipPatch.PixCtrlMin);
                    CrashSkipMist.CtrlPx42 = pxt;
                    CrashSkipMist.CtrlRt42 = _rtW.ToString(CultureInfo.InvariantCulture) + "x" + _rtH.ToString(CultureInfo.InvariantCulture);
                    CrashSkipMist.CtrlTxt42 = ok ? "OK" : "BROKEN";

                    int dn = -1; float lan = 0f, lmn = 0f;
                    string rtn, pxn, bndn;
                    string errn = NullPair42(new Renderer[] { rend }, cam, out dn, out lan, out lmn, out rtn, out pxn, out bndn);
                    string verdictn;
                    if (errn != "none") verdictn = "INVALID";
                    else if (dn == 0) verdictn = "NOTDRAWN";
                    else verdictn = "DRAWN";
                    Diff41("NUL", 0, t0, rtn, pxn, bndn, dn, lmn, lan, ok ? "OK" : "BROKEN", verdictn, "self", errn);

                    _self42 = true;
                    if (!ok) Warn41("instrument control failed (ctrl=BROKEN)");
                }
                catch (Exception)
                {
                    CrashSkipMist.CtrlTxt42 = "BROKEN";
                }
                finally
                {
                    try { if (ball != null) UnityEngine.Object.Destroy(ball); } catch (Exception) { }
                    try { if (unlit != null) UnityEngine.Object.Destroy(unlit); } catch (Exception) { }
                }
            }
            catch (Exception) { }
        }

        private static string NullPair42(Renderer[] rs, Camera cam, out int diff, out float lumAvg, out float lumMax,
                                         out string rectTxt, out string pxTxt, out string bndTxt)
        {
            diff = -1; lumAvg = 0f; lumMax = 0f; rectTxt = "n/a"; pxTxt = "n/a"; bndTxt = "n/a";
            try
            {
                if (cam == null || rs == null || rs.Length == 0) return "ERR:no-target";
                if (!cam.enabled) return "ERR:cam-disabled";

                string fberr = EnsureFb41(cam);
                if (fberr != "none") return fberr;

                Rect rect = RectOf41(rs, cam, out pxTxt, out bndTxt);
                rectTxt = RectText41(rect);
                if (rect.width <= 0f || rect.height <= 0f) return "ERR:rect-degenerate";
                int n = (int)(rect.width * rect.height);
                if (_bufA == null || _bufB == null || n > _bufA.Length) return "ERR:buf-size";

                string err = RenderCam41(cam);
                if (err == "none") err = Capture41(_bufA);
                if (err != "none") return err;
                err = RenderCam41(cam);
                if (err == "none") err = Capture41(_bufB);
                if (err != "none") return err;

                int x0 = (int)rect.x, y0 = (int)rect.y;
                int rw = (int)rect.width, rh = (int)rect.height;
                if (x0 < 0) { rw += x0; x0 = 0; }
                if (y0 < 0) { rh += y0; y0 = 0; }
                if (x0 + rw > _rtW) rw = _rtW - x0;
                if (y0 + rh > _rtH) rh = _rtH - y0;
                if (rw < 1 || rh < 1) return "ERR:rect-degenerate";

                int cnt = 0; float sum = 0f; float mx = 0f;
                for (int y = 0; y < rh; y++)
                {
                    int row = (y0 + y) * _rtW;
                    for (int x = 0; x < rw; x++)
                    {
                        int i = row + x0 + x;
                        Color32 a = _bufA[i], b = _bufB[i];
                        int dd = Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
                        if (dd <= CrashSkipPatch.PixEps) continue;
                        cnt++;
                        float dl = 0.299f * (b.r - a.r) + 0.587f * (b.g - a.g) + 0.114f * (b.b - a.b);
                        sum += dl;
                        if (Mathf.Abs(dl) > Mathf.Abs(mx)) mx = dl;
                    }
                }
                diff = cnt;
                if (cnt > 0) lumAvg = sum / (float)cnt;
                lumMax = mx;
                return "none";
            }
            catch (Exception e) { return Sanitize41(e.Message); }
        }

        private static void Mist41(Entry e, float t)
        {
            try
            {
                if (!Flag41(CrashSkipPatch.MistMeasGate)) return;
                if (!CrashSkipMist.Spawned42) return;
                if (CrashSkipMist.Kill42 != e.Kill) return;

                Renderer mr = CrashSkipMist.Rend42;
                if (mr == null) return;
                bool dead = false;
                try { dead = BeamReflection.IsDead(mr); } catch (Exception) { dead = true; }
                if (dead) return;

                int diff = -1; float la = 0f, lm = 0f;
                string rt2, pxt, bnd;
                string err = AbPair41(new Renderer[] { mr }, e.Cam, out diff, out la, out lm, out rt2, out pxt, out bnd);

                string ctrl = CtrlSess42();
                string verdict;
                if (ctrl != "OK") verdict = "INVALID";
                else if (err != "none") verdict = "INVALID";
                else if (diff == 0) verdict = "NOTDRAWN";
                else if (la <= CrashSkipPatch.PixDarkLum) verdict = "DARK";
                else verdict = "DRAWN";

                Diff41("MIST", e.Kill, t, rt2, pxt, bnd, diff, lm, la, ctrl, verdict, "mist", err);
                CrashSkipMist.MeasLine(e.Kill);
            }
            catch (Exception) { }
        }

        private static void Evict41(Entry e)
        {
            try
            {
                if (e == null) return;
                float t = 0f;
                try { t = Time.realtimeSinceStartup - e.T0; } catch (Exception) { t = 0f; }
                Drop41(e.Kill, e.Id, "evicted", t);
                if (!e.Finished)
                {
                    e.Finished = true;
                    if (e.Grp != null) e.Grp.Done++;
                }
            }
            catch (Exception) { }
        }

        private static void Conclude41(Group g)
        {
            try
            {
                if (g == null) return;
                int d = g.SampleOk ? g.SampleDiff : g.SpawnDiff;
                float la = g.SampleOk ? g.SampleLumAvg : g.SpawnLumAvg;
                float lm = g.SampleOk ? g.SampleLumMax : g.SpawnLumMax;
                string rt2 = g.SampleOk ? g.SampleRect : g.SpawnRect;
                string px2 = "n/a";
                int p2 = g.SampleOk ? g.SamplePx : g.SpawnPx;
                if (p2 >= 0) px2 = p2.ToString(CultureInfo.InvariantCulture);

                string verdict;
                if (g.Ctrl != "OK") verdict = "INVALID";
                else if (d < 0) verdict = "INVALID";
                else if (d == 0) verdict = "NOTDRAWN";
                else if (la <= CrashSkipPatch.PixDarkLum) verdict = "DARK";
                else verdict = "DRAWN";

                Diff41("BODY", g.Kill, -1f, rt2 == null ? "n/a" : rt2, px2, "n/a",
                       d, lm, la, g.Ctrl == "n/a" ? "n/a" : g.Ctrl, verdict, g.Src,
                       ErrText42(g));
            }
            catch (Exception) { }
        }

        private static string ErrText42(Group g)
        {
            try
            {
                if (g == null) return "no-renderer";
                if (Flag41(CrashSkipPatch.MistErrSnap)) return string.IsNullOrEmpty(g.ErrSnap) ? "n/a" : g.ErrSnap;
                return (g.BodyRend == null) ? "no-renderer" : "none";
            }
            catch (Exception) { return "n/a"; }
        }
    }

    internal static class CrashSkipMist
    {
        internal static Renderer Rend42;
        internal static int Kill42;
        internal static bool Spawned42;
        internal static string UwTxt42 = "n/a";
        internal static float GameUw42 = float.NaN;
        internal static float AssetUw42 = float.NaN;
        internal static string CtrlTxt42 = "n/a";
        internal static string CtrlPx42 = "n/a";
        internal static string CtrlRt42 = "n/a";

        private static GameObject _prefab42;
        private static Component[] _ps42;
        private static float _y42 = float.NaN;
        private static float _t042;
        private static float _assetUwCached42 = float.NaN;
        private static string _refs42;

        private static bool Flag42(bool flag) { return flag; }

        private static object Call42(MethodInfo m, object instance)
        {
            if (m == null || instance == null) return null;
            try { return m.Invoke(instance, null); }
            catch (Exception) { return null; }
        }

        private static string San42(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s)) return "n/a";
                string t = s.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
                if (t.Length > 96) t = t.Substring(0, 96);
                return t;
            }
            catch (Exception) { return "n/a"; }
        }

        private static string I42(int v) { return v.ToString(CultureInfo.InvariantCulture); }
        private static string Fx42(float v)
        {
            try { return CrashSkipPatch.F3(v); }
            catch (Exception) { return "n/a"; }
        }

        private static GameObject Prefab42()
        {
            if (_prefab42 != null) return _prefab42;
            try
            {
                string path = (CrashSkipPatch.MistMode == 1) ? CrashSkipPatch.MistPathAir : CrashSkipPatch.ArmPathBlood;
                GameObject pf = null;
                try { pf = Resources.Load(path) as GameObject; } catch (Exception) { pf = null; }
                if (pf == null)
                {
                    try
                    {
                        UnityEngine.Object[] all = Resources.LoadAll(path, typeof(GameObject));
                        if (all != null)
                        {
                            for (int i = 0; i < all.Length; i++)
                            {
                                GameObject gg = all[i] as GameObject;
                                if (gg != null) { pf = gg; break; }
                            }
                        }
                    }
                    catch (Exception) { }
                }
                _prefab42 = pf;
            }
            catch (Exception) { _prefab42 = null; }
            return _prefab42;
        }

        private static Renderer RendOf42(Component[] ps)
        {
            try
            {
                if (ps == null) return null;
                for (int i = 0; i < ps.Length; i++)
                {
                    Component p = ps[i];
                    if (p == null || BeamReflection.IsDead(p)) continue;
                    Renderer r = Call42(CrashSkipPatch.PsGetRenderer, p) as Renderer;
                    if (r == null && CrashSkipPatch.PsRendererType != null)
                    {
                        try { r = p.GetComponent(CrashSkipPatch.PsRendererType) as Renderer; }
                        catch (Exception) { r = null; }
                    }
                    if (r != null) return r;
                }
            }
            catch (Exception) { }
            return null;
        }

        private static Material SharedOf42(GameObject go)
        {
            try
            {
                Component[] ps = (go == null) ? null : CrashSkipPatch.ParticleSystemsOf(go);
                Renderer r = RendOf42(ps);
                if (r == null) return null;
                return Call42(CrashSkipPatch.RendGetSharedMaterial, r) as Material;
            }
            catch (Exception) { return null; }
        }

        private static float ReadUw42(Material m)
        {
            try
            {
                if (m == null) return float.NaN;
                if (!m.HasProperty(CrashSkipPatch.PNUnderwater)) return float.NaN;
                return m.GetFloat(CrashSkipPatch.PNUnderwater);
            }
            catch (Exception) { return float.NaN; }
        }

        private static float AssetUwRead42()
        {
            if (!float.IsNaN(_assetUwCached42)) return _assetUwCached42;
            float v = float.NaN;
            try
            {
                GameObject pf = Prefab42();
                v = ReadUw42(SharedOf42(pf));
            }
            catch (Exception) { v = float.NaN; }
            if (!float.IsNaN(v)) _assetUwCached42 = v;
            return v;
        }

        private static string CurveText42(object curve)
        {
            try
            {
                if (curve == null) return "n/a";
                object mo = Call42(CrashSkipPatch.CurveGetMode, curve);
                string modeName = "n/a";
                if (mo != null) { try { modeName = mo.ToString(); } catch (Exception) { modeName = "n/a"; } }
                if (string.IsNullOrEmpty(modeName)) modeName = "n/a";
                if (modeName == "n/a") return "n/a";

                float val = 0f; bool got = false;
                if (string.Equals(modeName, "Constant", StringComparison.Ordinal))
                {
                    object c = Call42(CrashSkipPatch.CurveGetConstant, curve);
                    if (c is float) { val = (float)c; got = true; }
                }
                if (!got && CrashSkipPatch.CurveEvaluate != null)
                {
                    try
                    {
                        object e = CrashSkipPatch.CurveEvaluate.Invoke(curve, new object[] { 0f });
                        if (e is float) { val = (float)e; got = true; }
                    }
                    catch (Exception) { }
                }
                if (!got) return "n/a";
                return modeName + ":" + Fx42(val);
            }
            catch (Exception) { return "n/a"; }
        }

        private static string SizeText42(Component[] ps)
        {
            try
            {
                Component p = First42(ps);
                if (p == null) return "n/a";
                object mn = Call42(CrashSkipPatch.PsGetMain, p);
                object cur = Call42(CrashSkipPatch.MainGetStartSize, mn);
                return CurveText42(cur);
            }
            catch (Exception) { return "n/a"; }
        }

        private static string MaxPText42(Component[] ps)
        {
            try
            {
                Component p = First42(ps);
                if (p == null) return "n/a";
                object mn = Call42(CrashSkipPatch.PsGetMain, p);
                object v = Call42(CrashSkipPatch.MainGetMaxParticles, mn);
                if (v is int) return I42((int)v);
                return "n/a";
            }
            catch (Exception) { return "n/a"; }
        }

        private static Component First42(Component[] ps)
        {
            if (ps == null) return null;
            for (int i = 0; i < ps.Length; i++)
            {
                Component p = ps[i];
                if (!BeamReflection.IsDead(p)) return p;
            }
            return null;
        }

        private static void SkipLine42(int kill, float y)
        {
            try
            {
                BeamLog.Info("FWmist skip: "
                             + "kill=" + I42(kill)
                             + " reason=belowWater"
                             + " y=" + Fx42(y));
            }
            catch (Exception) { }
        }

        private static void SpawnLine42(int kill, float y, Vector3 p, GameObject go, Component[] ps,
                                        string mat, int lay, float uw0, float uw1)
        {
            try
            {
                string nm = "n/a";
                try { if (go != null) nm = San42(go.name); } catch (Exception) { nm = "n/a"; }
                BeamLog.Info("FWmist spawn: "
                             + "kill=" + I42(kill)
                             + " y=" + Fx42(y)
                             + " pos=(" + CrashSkipPatch.V(p) + ")"
                             + " go=" + nm
                             + " ps=" + I42(ps == null ? 0 : ps.Length)
                             + " mat=" + mat
                             + " uw=" + Fx42(uw0) + "->" + Fx42(uw1)
                             + " lay=" + CrashSkipPatch.LayerText(lay)
                             + " life=" + I42((int)CrashSkipPatch.MistLifeSeconds)
                             + " src=OK");
            }
            catch (Exception) { }
        }

        private static void Fail42(int kill, string why)
        {
            try { CrashSkipPix.CapWarn41("mist not spawned kill=" + I42(kill) + " reason=" + San42(why)); }
            catch (Exception) { }
        }

        private static void MeasLine42(int kill)
        {
            try
            {
                string now = "broken";
                try
                {
                    bool alive = Rend42 != null && !BeamReflection.IsDead(Rend42)
                                 && !BeamReflection.IsDead(Rend42.gameObject);
                    now = alive ? "alive" : "broken";
                }
                catch (Exception) { now = "broken"; }

                float alive42 = float.NaN;
                try { alive42 = Time.realtimeSinceStartup - _t042; } catch (Exception) { alive42 = float.NaN; }

                string rate = "n/a";
                try { rate = CrashSkipPatch.V39RateText(_ps42); } catch (Exception) { rate = "n/a"; }

                BeamLog.Info("FWmist meas: "
                             + "kill=" + I42(kill)
                             + " mode=" + I42(CrashSkipPatch.MistMode)
                             + " uw=" + (string.IsNullOrEmpty(UwTxt42) ? "n/a" : UwTxt42)
                             + " sz=" + SizeText42(_ps42)
                             + " rate=" + rate
                             + " maxP=" + MaxPText42(_ps42)
                             + " y=" + Fx42(_y42)
                             + " life=" + I42((int)CrashSkipPatch.MistLifeSeconds)
                             + " now=" + now
                             + " alive=" + Fx42(alive42)
                             + " game_uw=" + Fx42(GameUw42)
                             + " asset_uw=" + Fx42(AssetUw42));
            }
            catch (Exception) { }
        }

        internal static void MeasLine(int kill) { MeasLine42(kill); }

        internal static string MistRefsText()
        {
            const string head = "FWmist refs: ";
            try
            {
                if (!string.IsNullOrEmpty(_refs42)) return _refs42;
                bool gate = Flag42(CrashSkipPatch.MistGate);
                string load = "off", pre = "n/a";
                if (gate)
                {
                    GameObject pf = Prefab42();
                    load = (pf == null) ? "ERR" : "OK";
                    if (pf != null) { try { pre = San42(pf.name); } catch (Exception) { pre = "n/a"; } }
                }
                string ctrl = "off";
                string px = "n/a", rt = "n/a";
                if (Flag42(CrashSkipPatch.MistCtrlGate))
                {
                    try { CrashSkipPix.SelfCheck42(); } catch (Exception) { }
                    ctrl = string.IsNullOrEmpty(CtrlTxt42) ? "n/a" : CtrlTxt42;
                    px = CtrlPx42; rt = CtrlRt42;
                }
                _refs42 = head
                          + "gate=" + (gate ? "T" : "F")
                          + " mode=" + I42(CrashSkipPatch.MistMode)
                          + " load=" + load
                          + " prefab=" + pre
                          + " ctrl=" + ctrl
                          + " px=" + px
                          + " rt=" + rt;
                return _refs42;
            }
            catch (Exception) { return head + "gate=T mode=0 load=ERR prefab=n/a ctrl=n/a px=n/a rt=n/a"; }
        }

        internal static void Spawn(GameObject blood, Vector3 pos)
        {
            int kill = 0;
            try
            {
                if (!Flag42(CrashSkipPatch.MistGate)) return;
                kill = CrashSkipPix.KillSeq42;

                Vector3 p = pos;
                Quaternion rot = Quaternion.identity;
                Vector3 scale = Vector3.one;
                try
                {
                    if (blood != null)
                    {
                        p = blood.transform.position;
                        rot = blood.transform.rotation;
                        scale = blood.transform.lossyScale;
                    }
                }
                catch (Exception) { }

                if (!(p.y > CrashSkipPatch.MistWaterY))
                {
                    SkipLine42(kill, p.y);
                    return;
                }

                GameObject prefab = Prefab42();
                if (prefab == null) { Fail42(kill, "ERR:load"); return; }

                GameObject go = null;
                try { go = UnityEngine.Object.Instantiate(prefab, p, rot) as GameObject; }
                catch (Exception e) { Fail42(kill, "ERR:instantiate:" + CrashSkipPatch.ErrText(e)); return; }
                if (go == null) { Fail42(kill, "ERR:instantiate-null"); return; }

                Material copy = null;
                try
                {
                    try { go.transform.SetParent(null, true); } catch (Exception) { }
                    try { go.transform.localScale = scale; } catch (Exception) { }

                    string padTxt = "n/a";
                    try { CrashSkipPatch.DisableAutoDestroy(go, true, out padTxt); } catch (Exception) { }
                    Component[] ps = null;
                    try { ps = CrashSkipPatch.ParticleSystemsOf(go); } catch (Exception) { ps = null; }
                    try { CrashSkipPatch.ForcePlayAll(ps); } catch (Exception) { }

                    int lay0 = int.MinValue;
                    try { lay0 = CrashSkipPatch.SetLayerRecursive(go); } catch (Exception) { lay0 = int.MinValue; }

                    Renderer rend = RendOf42(ps);
                    string bad = null;
                    Material shared = null;
                    if (rend == null) bad = "ERR:no-renderer";
                    else
                    {
                        shared = Call42(CrashSkipPatch.RendGetSharedMaterial, rend) as Material;
                        if (shared == null) bad = "ERR:no-material";
                        else
                        {
                            bool has = false;
                            try { has = shared.HasProperty(CrashSkipPatch.PNUnderwater); } catch (Exception) { has = false; }
                            if (!has) bad = "ERR:no-uw-prop";
                        }
                    }

                    float uw0 = float.NaN, uw1 = float.NaN;
                    string matB = "n/a";
                    if (bad == null)
                    {
                        try { copy = new Material(shared); } catch (Exception) { copy = null; }
                        if (copy == null) bad = "ERR:clone";
                    }
                    if (bad == null)
                    {
                        try { uw0 = copy.GetFloat(CrashSkipPatch.PNUnderwater); } catch (Exception) { uw0 = float.NaN; }
                        try { copy.SetFloat(CrashSkipPatch.PNUnderwater, 0f); } catch (Exception) { }
                        try { uw1 = copy.GetFloat(CrashSkipPatch.PNUnderwater); } catch (Exception) { uw1 = float.NaN; }
                        if (!(uw1 < 0.5f)) bad = "ERR:write-not-landed";
                    }
                    if (bad == null)
                    {
                        string st = SetMat42(rend, copy, shared);
                        if (st != "OK")
                        {
                            bad = st;
                        }
                        else
                        {
                            try { matB = San42(copy.name); } catch (Exception) { matB = "n/a"; }
                        }
                    }

                    if (bad != null)
                    {
                        try { if (go != null) UnityEngine.Object.Destroy(go); } catch (Exception) { }
                        try { if (copy != null) UnityEngine.Object.Destroy(copy); } catch (Exception) { }
                        Fail42(kill, bad);
                        return;
                    }

                    try { GameUw42 = ReadUw42(SharedOf42(blood)); } catch (Exception) { GameUw42 = float.NaN; }
                    try { AssetUw42 = AssetUwRead42(); } catch (Exception) { AssetUw42 = float.NaN; }

                    UwTxt42 = Fx42(uw0) + "->" + Fx42(uw1);
                    Rend42 = rend; Kill42 = kill; Spawned42 = true; _ps42 = ps; _y42 = p.y;
                    try { _t042 = Time.realtimeSinceStartup; } catch (Exception) { _t042 = 0f; }

                    SpawnLine42(kill, p.y, p, go, ps, matB, lay0, uw0, uw1);
                    try { MeasLine42(kill); } catch (Exception) { }

                    try { UnityEngine.Object.Destroy(go, CrashSkipPatch.MistLifeSeconds); } catch (Exception) { }
                    try { UnityEngine.Object.Destroy(copy, CrashSkipPatch.MistLifeSeconds + 1f); } catch (Exception) { }
                }
                catch (Exception e)
                {
                    try { if (go != null) UnityEngine.Object.Destroy(go); } catch (Exception) { }
                    try { if (copy != null) UnityEngine.Object.Destroy(copy); } catch (Exception) { }
                    Fail42(kill, "ERR:throw:" + CrashSkipPatch.ErrText(e));
                }
            }
            catch (Exception) { }
        }

        private static string SetMat42(Renderer rend, Material copy, Material protect)
        {
            try
            {
                if (rend == null || copy == null) return "ERR:no-target";
                if (CrashSkipPatch.PixSetMaterial == null) return "ERR:no-setter";
                try { CrashSkipPatch.PixSetMaterial.Invoke(rend, new object[] { copy }); }
                catch (Exception) { return "ERR:invoke"; }

                Material back = Call42(CrashSkipPatch.RendGetSharedMaterial, rend) as Material;
                if (back != null && !object.ReferenceEquals(back, copy) && !object.ReferenceEquals(back, protect))
                {
                    bool sameName = false;
                    try { sameName = string.Equals(back.name, copy.name, StringComparison.Ordinal); }
                    catch (Exception) { sameName = false; }
                    if (sameName)
                    {
                        try { UnityEngine.Object.Destroy(back, CrashSkipPatch.MistLifeSeconds + 1f); } catch (Exception) { }
                    }
                }
                return "OK";
            }
            catch (Exception) { return "ERR:throw"; }
        }
    }
}
