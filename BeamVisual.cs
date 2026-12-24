using System;
using UnityEngine;

namespace FlyingWhale.BeamAC
{
    internal static class BeamVisual
    {
        internal const float TargetPixels = 1.2f;

        internal const float MinWidthM = 0.001116f;

        internal const float MaxWidthM = 0.02679f;

        internal static readonly Color StartColor = new Color(0.88f, 0.10f, 0.10f, 1f);
        internal static readonly Color EndColor = new Color(1.00f, 0.45f, 0.12f, 1f);

        internal static float ComputeWidth(Camera cam, Vector3 point, out float worldPerPixel, out bool fromCamera)
        {
            const float fallback = MinWidthM / TargetPixels;
            worldPerPixel = fallback;
            fromCamera = false;

            try
            {
                if (cam == null) return MinWidthM;

                float screenH = cam.pixelHeight;
                if (screenH < 1f) return MinWidthM;

                float h;
                if (cam.orthographic)
                {
                    h = cam.orthographicSize * 2f;
                }
                else
                {
                    h = 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)
                        * Vector3.Distance(cam.transform.position, point);
                }

                if (!(h > 0f) || float.IsNaN(h) || float.IsInfinity(h)) return MinWidthM;

                worldPerPixel = h / screenH;
                fromCamera = true;

                float raw = worldPerPixel * TargetPixels;
                if (float.IsNaN(raw) || float.IsInfinity(raw)) { fromCamera = false; worldPerPixel = fallback; return MinWidthM; }
                return Clamp(raw);
            }
            catch (Exception)
            {
                fromCamera = false;
                worldPerPixel = fallback;
                return MinWidthM;
            }
        }

        private static float Clamp(float w)
        {
            if (w < MinWidthM) return MinWidthM;
            if (w > MaxWidthM) return MaxWidthM;
            return w;
        }
    }
}
