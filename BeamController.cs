using System;
using System.Collections.Generic;
using UnityEngine;

namespace FlyingWhale.BeamAC
{
    public sealed class BeamController : MonoBehaviour
    {
        public const string WeaponName = "FlyingWhaleLaser";

        public static bool MatchesWeaponName(string name)
        {
            return LastSegment(name) == WeaponName;
        }

        public static string LastSegment(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            int i = name.LastIndexOf('.');
            if (i >= 0 && i + 1 < name.Length) return name.Substring(i + 1);
            return name;
        }

        private readonly List<BeamInstance> _instances = new List<BeamInstance>();

        internal void Register(object weaponSystem)
        {
            try
            {
                if (BeamFuse.Fatal) return;
                if (weaponSystem == null) return;

                for (int i = 0; i < _instances.Count; i++)
                {
                    if (ReferenceEquals(_instances[i].WeaponObject, weaponSystem)) return;
                }

                BeamInstance inst = BeamInstance.Create(weaponSystem, transform);
                if (inst == null) return;

                _instances.Add(inst);
                BeamLog.Info("registered beam instance (total=" + _instances.Count + ")");
            }
            catch (Exception e)
            {
                BeamFuse.Fail("BeamController.Register", e);
            }
        }

        private void Update()
        {
            try
            {
                BeamPatch.InstallDeferredSelection();

                try { CrashSkipBlood.Tick(); } catch (Exception) { }

                if (BeamFuse.Fatal) return;
                if (_instances.Count == 0) return;

                for (int i = _instances.Count - 1; i >= 0; i--)
                {
                    BeamInstance inst = _instances[i];
                    if (inst == null)
                    {
                        _instances.RemoveAt(i);
                        continue;
                    }
                    if (!inst.Render())
                    {
                        _instances.RemoveAt(i);
                    }
                }
            }
            catch (Exception e)
            {
                BeamFuse.Fail("BeamController.Update", e);
            }
        }

        private void OnDestroy()
        {
            try
            {
                for (int i = 0; i < _instances.Count; i++)
                {
                    if (_instances[i] != null) _instances[i].Destroy();
                }
                _instances.Clear();
            }
            catch (Exception) { }
        }
    }

    internal static class BeamRoot
    {
        private const string RootName = "FlyingWhaleBeamRoot";
        private static BeamController _controller;
        private static bool _failedLogged;

        internal static BeamController Ensure()
        {
            try
            {
                if (_controller != null) return _controller;
                if (BeamFuse.Fatal) return null;

                GameObject go = new GameObject(RootName);
                UnityEngine.Object.DontDestroyOnLoad(go);
                _controller = go.AddComponent<BeamController>();

                if (_controller == null)
                {
                    BeamLog.Warn("controller AddComponent returned null");
                    return null;
                }

                BeamLog.Info("controller created: " + RootName);
                return _controller;
            }
            catch (Exception e)
            {
                _controller = null;
                if (!_failedLogged)
                {
                    _failedLogged = true;
                    BeamLog.Warn("controller create FAILED (will retry on first StartFire): "
                                 + e.GetType().Name + ": " + e.Message);
                }
                return null;
            }
        }
    }
}
