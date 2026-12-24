using System;
using UnityEngine;

namespace FlyingWhale.BeamAC
{
    internal sealed class BeamInstance
    {
        private readonly object _weaponSystem;
        private readonly object _ciws;

        private readonly Transform _gunTransform;
        private readonly Transform _baseTransform;
        private readonly bool _anchorsResolved;

        private LineRenderer _lr;
        private int _failCount;
        private bool _instanceDisabled;
        private bool _degradedLogged;

        private AnimationCurve _widthCurve;
        private Keyframe[] _widthKeys;
        private bool _widthLogged;
        private bool _widthFailLogged;

        private Material _mat;
        private string _matShader = "NONE";
        private int _matPriority;
        private string _matPath = "none";
        private string _matBlend = "default-material";

        internal object WeaponObject { get { return _weaponSystem; } }

        private BeamInstance(object weaponSystem)
        {
            _weaponSystem = weaponSystem;
            _ciws = BeamReflection.GetObject(BeamFields.WsCIWS, weaponSystem);

            object gunObject = BeamReflection.GetObject(BeamFields.CiwsGunObject, _ciws);
            _gunTransform = TransformOf(gunObject);

            Transform baseT = TransformOf(BeamReflection.GetObject(BeamFields.CiwsBaseObject, _ciws));
            if (baseT == null) baseT = TransformOf(BeamReflection.GetObject(BeamFields.WsBaseObject, weaponSystem));
            _baseTransform = baseT;

            _anchorsResolved = (_gunTransform != null) || (_baseTransform != null);
        }

        internal static BeamInstance Create(object weaponSystem, Transform parent)
        {
            BeamInstance inst = null;
            try
            {
                inst = new BeamInstance(weaponSystem);
                if (!inst.BuildRenderer(parent))
                {
                    BeamLog.Warn("instance not created: LineRenderer 建不出来");
                    return null;
                }
                return inst;
            }
            catch (Exception e)
            {
                BeamFuse.Fail("BeamInstance.Create", e);
                if (inst != null) inst.Destroy();
                return null;
            }
        }

        private bool BuildRenderer(Transform parent)
        {
            try
            {
                GameObject go = new GameObject("FlyingWhaleBeamLine");
                if (parent != null && !BeamReflection.IsDead(parent))
                {
                    go.transform.SetParent(parent, false);
                }

                LineRenderer lr = go.AddComponent<LineRenderer>();
                if (lr == null) return false;

                lr.useWorldSpace = true;
                lr.positionCount = 2;
                lr.numCapVertices = 2;
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                _widthKeys = new Keyframe[2];
                _widthKeys[0] = new Keyframe(0f, BeamVisual.MinWidthM);
                _widthKeys[1] = new Keyframe(1f, BeamVisual.MinWidthM);
                _widthCurve = new AnimationCurve(_widthKeys);
                lr.widthCurve = _widthCurve;
                lr.widthMultiplier = 1f;

                lr.startColor = BeamVisual.StartColor;
                lr.endColor = BeamVisual.EndColor;

                BeamMaterial.Info info = BeamMaterial.Create();
                _matShader = info.ShaderName;
                _matPriority = info.Priority;
                _matPath = info.ColorPath;
                _matBlend = info.Blend;
                if (info.Mat != null)
                {
                    _mat = info.Mat;
                    lr.sharedMaterial = _mat;
                }

                lr.enabled = false;

                _lr = lr;
                return true;
            }
            catch (Exception e)
            {
                BeamFuse.Fail("BeamInstance.BuildRenderer", e);
                return false;
            }
        }

        internal bool Render()
        {
            if (_instanceDisabled) return true;

            try
            {
                if (_weaponSystem == null) return false;

                if (_lr == null) return false;

                if (_anchorsResolved
                    && BeamReflection.IsDead(_gunTransform)
                    && BeamReflection.IsDead(_baseTransform))
                {
                    Destroy();
                    return false;
                }

                bool firing;
                if (!BeamReflection.TryGetBool(BeamFields.WsIsFiring, _weaponSystem, out firing))
                {
                    if (!BeamReflection.TryGetBool(BeamFields.CiwsIsFiring, _ciws, out firing)) firing = false;
                }
                if (!firing)
                {
                    Hide();
                    return true;
                }

                Vector3 muzzle;
                int muzzleLevel = ResolveMuzzle(out muzzle);
                if (muzzleLevel == 0)
                {
                    Hide();
                    return true;
                }
                if (muzzleLevel >= 2) LogDegradedOnce(muzzleLevel);

                Vector3 end;
                bool targetDestroyed;
                if (!TryTargetClosest(out end, out targetDestroyed))
                {
                    if (targetDestroyed)
                    {
                        Hide();
                        return true;
                    }
                    if (!TryTargetAimPosition(out end))
                    {
                        Hide();
                        return true;
                    }
                }

                _lr.SetPosition(0, muzzle);
                _lr.SetPosition(1, end);
                ApplyWidth(muzzle, end);
                if (!_lr.enabled) _lr.enabled = true;
                return true;
            }
            catch (Exception e)
            {
                _failCount++;
                if (_failCount == 1 || _failCount == 3)
                {
                    BeamLog.Warn("render exception #" + _failCount + ": " + e.GetType().Name + ": " + e.Message);
                }
                BeamFuse.Fail("BeamInstance.Render", e);
                Hide();
                if (_failCount >= 3)
                {
                    _instanceDisabled = true;
                    BeamLog.Warn("instance permanently disabled after 3 exceptions (beam stays hidden for this weapon)");
                }
                return true;
            }
        }

        private void ApplyWidth(Vector3 a, Vector3 b)
        {
            try
            {
                Camera cam = BeamCamera.Resolve();

                float uppA, uppB;
                bool fromCamA, fromCamB;
                float wA = BeamVisual.ComputeWidth(cam, a, out uppA, out fromCamA);
                float wB = BeamVisual.ComputeWidth(cam, b, out uppB, out fromCamB);

                ApplyWidthRaw(wA, wB);
                LogWidthOnce(cam, a, b, uppA, uppB, wA, wB, fromCamA, fromCamB);
            }
            catch (Exception e)
            {
                if (!_widthFailLogged)
                {
                    _widthFailLogged = true;
                    BeamLog.Warn("width calc FAILED (falling back to fixed " + Mm(BeamVisual.MinWidthM)
                                 + "mm, beam keeps rendering): " + e.GetType().Name + ": " + e.Message);
                }
                try { ApplyWidthRaw(BeamVisual.MinWidthM, BeamVisual.MinWidthM); } catch (Exception) { }
            }
        }

        private void ApplyWidthRaw(float wA, float wB)
        {
            _widthKeys[0].value = wA;
            _widthKeys[1].value = wB;

            float slope = wB - wA;
            _widthKeys[0].outTangent = slope;
            _widthKeys[1].inTangent = slope;

            _widthCurve.keys = _widthKeys;
            _lr.widthMultiplier = 1f;
            _lr.widthCurve = _widthCurve;
        }

        private void LogWidthOnce(Camera cam, Vector3 a, Vector3 b,
                                  float uppA, float uppB, float wA, float wB, bool fromCamA, bool fromCamB)
        {
            if (_widthLogged) return;
            _widthLogged = true;
            try
            {
                string src = cam == null ? "NONE"
                           : (BeamCamera.LastSource == BeamCamera.SourceMain ? "main" : "other");
                BeamLog.Info("width: cam=" + src
                             + " fov=" + (cam == null ? "-" : cam.fieldOfView.ToString("F2"))
                             + " screenH=" + (cam == null ? "-" : cam.pixelHeight.ToString())
                             + " ortho=" + (cam == null ? "-" : cam.orthographic.ToString())
                             + " | A " + EndToken(cam, a, uppA, wA, fromCamA)
                             + " | B " + EndToken(cam, b, uppB, wB, fromCamB)
                             + " | keys=[" + Mm(wA) + "," + Mm(wB) + "]mm"
                             + " mult=" + _lr.widthMultiplier.ToString("F2")
                             + " targetPx=" + BeamVisual.TargetPixels.ToString("F2")
                             + " clamp=[" + Mm(BeamVisual.MinWidthM) + "," + Mm(BeamVisual.MaxWidthM) + "]mm"
                             + " | colors " + BeamVisual.StartColor + " -> " + BeamVisual.EndColor
                             + " | mat shader=" + _matShader
                             + " prio=" + _matPriority
                             + " colorPath=" + _matPath
                             + " blend=" + _matBlend);
            }
            catch (Exception) { }
        }

        private static string EndToken(Camera cam, Vector3 point, float upp, float w, bool fromCamera)
        {
            if (!fromCamera) return "[fixed-fallback] w=" + Mm(w) + "mm";

            float raw = upp * BeamVisual.TargetPixels;
            string mark = raw < BeamVisual.MinWidthM ? "MIN" : (raw > BeamVisual.MaxWidthM ? "MAX" : "in-range");
            float d = 0f;
            try { d = Vector3.Distance(cam.transform.position, point); } catch (Exception) { }
            return "d=" + d.ToString("F2") + "m"
                   + " upp=" + (upp * 1000f).ToString("F5") + "mm/px"
                   + " raw=" + Mm(raw) + "mm"
                   + " w=" + Mm(w) + "mm[" + mark + "]";
        }

        private static string Mm(float metres)
        {
            return (metres * 1000f).ToString("F3");
        }

        private int ResolveMuzzle(out Vector3 muzzle)
        {
            muzzle = Vector3.zero;

            if (_gunTransform != null)
            {
                Vector3 local;
                if (BeamReflection.TryGetVector3(BeamFields.CiwsEffectPosition, _ciws, out local))
                {
                    muzzle = _gunTransform.TransformPoint(local);
                    return 1;
                }
                muzzle = _gunTransform.position;
                return 2;
            }

            if (_baseTransform != null)
            {
                muzzle = _baseTransform.position;
                return 3;
            }

            return 0;
        }

        private bool TryTargetClosest(out Vector3 end, out bool targetDestroyed)
        {
            end = Vector3.zero;
            targetDestroyed = false;

            object target = BeamReflection.GetObject(BeamFields.WsClosestTarget, _weaponSystem);
            if (BeamReflection.IsDead(target)) return false;

            if (BeamReflection.TryInvokeBool(BeamFields.ObjGetIsDestroyed, target, false))
            {
                targetDestroyed = true;
                return false;
            }

            Vector3 p;
            if (!BeamReflection.TryInvokeVector3(BeamFields.ObjGetUnityPosition, target, out p)) return false;
            if (IsZero(p)) return false;

            end = p;
            return true;
        }

        private bool TryTargetAimPosition(out Vector3 end)
        {
            end = Vector3.zero;
            Vector3 aim;
            if (!BeamReflection.TryGetVector3(BeamFields.WsAimPosition, _weaponSystem, out aim)) return false;
            if (IsZero(aim)) return false;
            end = aim;
            return true;
        }

        private static bool IsZero(Vector3 v)
        {
            return v.x == 0f && v.y == 0f && v.z == 0f;
        }

        private void LogDegradedOnce(int level)
        {
            if (_degradedLogged) return;
            _degradedLogged = true;
            BeamLog.Warn("DEGRADED: muzzle from level L" + level
                         + " (L1 = gunObject.TransformPoint(_effectPosition) unavailable);"
                         + " gunTransform=" + (BeamReflection.IsDead(_gunTransform) ? "NULL" : "OK")
                         + " baseTransform=" + (BeamReflection.IsDead(_baseTransform) ? "NULL" : "OK"));
        }

        private void Hide()
        {
            try
            {
                if (_lr != null && _lr.enabled) _lr.enabled = false;
            }
            catch (Exception) { }
        }

        internal void Destroy()
        {
            try
            {
                if (_lr != null)
                {
                    GameObject go = _lr.gameObject;
                    _lr = null;
                    if (go != null) UnityEngine.Object.Destroy(go);
                }
            }
            catch (Exception) { }

            try
            {
                Material m = _mat;
                if (m != null)
                {
                    _mat = null;
                    UnityEngine.Object.Destroy(m);
                }
                else
                {
                    _mat = null;
                }
            }
            catch (Exception) { }
        }

        private static Transform TransformOf(object o)
        {
            try
            {
                if (o == null) return null;
                GameObject g = o as GameObject;
                if (g != null) return g.transform;
                Component c = o as Component;
                if (c != null) return c.transform;
                return null;
            }
            catch (Exception) { return null; }
        }
    }

    internal static class BeamCamera
    {
        internal const int SourceNone = 0;
        internal const int SourceMain = 1;
        internal const int SourceOther = 2;

        private const int ScanIntervalFrames = 60;

        private static Camera _cached;
        private static int _cachedSource = SourceNone;
        private static int _nextScanFrame;
        private static bool _nullWarned;
        private static bool _otherLogged;
        private static bool _errorLogged;

        internal static int LastSource;

        internal static bool IsUsable(Camera camera)
        {
            return camera != null && camera.isActiveAndEnabled
                && camera.cameraType == CameraType.Game
                && camera.pixelHeight > 0 && camera.pixelWidth > 0
                && (camera.cullingMask & 1) != 0;
        }

        internal static Camera Resolve()
        {
            try
            {
                Camera main = Camera.main;
                if (IsUsable(main))
                {
                    _cached = main;
                    _cachedSource = SourceMain;
                    LastSource = SourceMain;
                    return main;
                }

                Camera cached = _cached;
                if (IsUsable(cached))
                {
                    LastSource = _cachedSource;
                    return cached;
                }

                if (Time.frameCount >= _nextScanFrame)
                {
                    _nextScanFrame = Time.frameCount + ScanIntervalFrames;

                    Camera[] all = Camera.allCameras;
                    for (int i = 0; i < all.Length; i++)
                    {
                        Camera c = all[i];
                        if (IsUsable(c))
                        {
                            _cached = c;
                            _cachedSource = SourceOther;
                            LastSource = SourceOther;
                            if (!_otherLogged)
                            {
                                _otherLogged = true;
                                BeamLog.Warn("camera: Camera.main unavailable -> using camera '"
                                             + BeamReflection.NameOrNull(c) + "' as main");
                            }
                            return c;
                        }
                    }

                    LastSource = SourceNone;
                    if (!_nullWarned)
                    {
                        _nullWarned = true;
                        BeamLog.Warn("camera: NONE (Camera.main=null and no enabled camera) -> fixed fallback width "
                                     + (BeamVisual.MinWidthM * 1000f).ToString("F3") + "mm");
                    }
                }
                else
                {
                    LastSource = SourceNone;
                }

                return null;
            }
            catch (Exception e)
            {
                LastSource = SourceNone;
                if (!_errorLogged)
                {
                    _errorLogged = true;
                    BeamLog.Warn("camera resolve FAILED (fixed fallback width, beam keeps rendering): "
                                 + e.GetType().Name + ": " + e.Message);
                }
                return null;
            }
        }
    }
}
