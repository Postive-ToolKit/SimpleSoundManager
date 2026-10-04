using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Mixing
{
    /// <summary>A value moving from From to To over Duration seconds along a fade curve.</summary>
    public struct FadeTween
    {
        public float From;
        public float To;
        public float Duration;
        public float Elapsed;
        public FadeCurveType Curve;
        public AnimationCurve CustomCurve;
        public bool UseScaledTime;

        public static FadeTween Hold(float value) => new FadeTween { From = value, To = value };

        public static FadeTween Start(float from, float to, float duration,
            FadeCurveType curve = FadeCurveType.Linear, AnimationCurve custom = null, bool useScaledTime = false)
        {
            return new FadeTween
            {
                From = from,
                To = to,
                Duration = Mathf.Max(0f, duration),
                Curve = curve,
                CustomCurve = custom,
                UseScaledTime = useScaledTime
            };
        }

        public bool IsActive => Elapsed < Duration;

        public float Value
        {
            get
            {
                if (Duration <= 0f || Elapsed >= Duration) return To;
                var progress = Elapsed / Duration;
                return To >= From
                    ? From + (To - From) * FadeCurves.In(Curve, progress, CustomCurve)
                    : To + (From - To) * FadeCurves.In(Curve, 1f - progress, CustomCurve);
            }
        }

        public float Tick(float unscaledDeltaTime, float scaledDeltaTime)
        {
            if (IsActive)
            {
                var delta = Mathf.Max(0f, UseScaledTime ? scaledDeltaTime : unscaledDeltaTime);
                Elapsed = Mathf.Min(Duration, Elapsed + delta);
            }
            return Value;
        }
    }
}
