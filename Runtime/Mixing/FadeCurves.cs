using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Mixing
{
    public static class FadeCurves
    {
        /// <summary>Rising weight for normalized time t (0 → 1).</summary>
        public static float In(FadeCurveType type, float t, AnimationCurve custom = null)
        {
            t = Mathf.Clamp01(t);
            switch (type)
            {
                case FadeCurveType.Linear:
                    return t;
                case FadeCurveType.Custom:
                    return custom != null ? Mathf.Clamp01(custom.Evaluate(t)) : t;
                default:
                    return Mathf.Sin(t * Mathf.PI * 0.5f);
            }
        }
    }
}
