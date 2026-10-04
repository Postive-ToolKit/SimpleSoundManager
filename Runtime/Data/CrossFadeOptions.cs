using System;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Data
{
    public enum CrossFadeMode
    {
        Simultaneous = 0,
        OutThenIn = 1
    }

    public enum CrossFadeStart
    {
        Restart = 0,
        SyncPosition = 1
    }

    [Serializable]
    public struct CrossFadeOptions
    {
        [Min(0f)] public float Duration;
        public FadeCurveType Curve;
        public AnimationCurve CustomCurve;
        public CrossFadeMode Mode;
        [Min(0f)] public float Gap;
        public CrossFadeStart StartTime;
        public bool RestartIfSame;
        public bool UseScaledTime;

        public static CrossFadeOptions Default => new CrossFadeOptions
        {
            Duration = 1f,
            Curve = FadeCurveType.EqualPower
        };
    }
}
