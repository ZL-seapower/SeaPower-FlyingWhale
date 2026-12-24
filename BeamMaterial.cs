using System;
using UnityEngine;

namespace FlyingWhale.BeamAC
{
    internal static class BeamMaterial
    {
        private struct Candidate
        {
            internal string Name;
            internal bool VertexColor;
            internal float TintScale;
            internal string Blend;
        }

        private static readonly Candidate[] Chain = new Candidate[]
        {
            new Candidate { Name = "Legacy Shaders/Particles/Additive",      VertexColor = true,  TintScale = 0.5f, Blend = "additive" },
            new Candidate { Name = "Legacy Shaders/Particles/Alpha Blended", VertexColor = true,  TintScale = 0.5f, Blend = "alpha" },
            new Candidate { Name = "Sprites/Default",                        VertexColor = true,  TintScale = 1.0f, Blend = "sprite-alpha" },
            new Candidate { Name = "Particles/Standard Unlit",               VertexColor = true,  TintScale = 1.0f, Blend = "standard-unlit" },
            new Candidate { Name = "Unlit/Color",                            VertexColor = false, TintScale = 1.0f, Blend = "opaque" },
        };

        private static bool _hitResolved;
        private static Shader _hitShader;
        private static string _hitName;
        private static int _hitPriority;
        private static float _hitTintScale;
        private static bool _hitVertexColor;
        private static string _hitBlend;
        private static bool _failWarned;

        internal sealed class Info
        {
            internal Material Mat;
            internal string ShaderName = "NONE";
            internal int Priority;
            internal string ColorPath = "none";
            internal string Blend = "default-material";
        }

        internal static Info Create()
        {
            Info info = new Info();
            try
            {
                if (!Resolve()) return info;
                if (_hitShader == null) return info;

                Material m = new Material(_hitShader);
                m.name = "FlyingWhale beam line (owned)";

                info.Mat = m;
                info.ShaderName = _hitName;
                info.Priority = _hitPriority;
                info.Blend = _hitBlend;

                if (_hitVertexColor)
                {
                    info.ColorPath = "vertex";
                    Color neutral = new Color(_hitTintScale, _hitTintScale, _hitTintScale, _hitTintScale);
                    if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", neutral);
                    if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
                }
                else
                {
                    info.ColorPath = "material";
                    Color c = MidColor();
                    Color tint = new Color(c.r * _hitTintScale, c.g * _hitTintScale,
                                           c.b * _hitTintScale, c.a * _hitTintScale);
                    if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", tint);
                    if (m.HasProperty("_Color")) m.SetColor("_Color", c);
                }

                return info;
            }
            catch (Exception e)
            {
                WarnOnce("material: create FAILED -> keeping Unity default line material: "
                         + e.GetType().Name + ": " + e.Message);
                return new Info();
            }
        }

        private static Color MidColor()
        {
            return Color.Lerp(BeamVisual.StartColor, BeamVisual.EndColor, 0.5f);
        }

        private static bool Resolve()
        {
            if (_hitResolved) return true;

            string tried = "";
            for (int i = 0; i < Chain.Length; i++)
            {
                Candidate c = Chain[i];
                tried += (i == 0 ? "" : ", ") + c.Name;

                Shader sh = null;
                try { sh = Shader.Find(c.Name); } catch (Exception) { sh = null; }
                if (sh == null) continue;

                _hitShader = sh;
                _hitName = c.Name;
                _hitPriority = i + 1;
                _hitTintScale = c.TintScale;
                _hitVertexColor = c.VertexColor;
                _hitBlend = c.Blend;
                _hitResolved = true;
                return true;
            }

            WarnOnce("material: NO shader found in candidate chain [" + tried
                     + "] -> keeping Unity default line material; the beam color may NOT show"
                     + " (the default line shader does not consume vertex colors, decision 145)");
            return false;
        }

        private static void WarnOnce(string msg)
        {
            if (_failWarned) return;
            _failWarned = true;
            try { BeamLog.Warn(msg); } catch (Exception) { }
        }
    }
}
