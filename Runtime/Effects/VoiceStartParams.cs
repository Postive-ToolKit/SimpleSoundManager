using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    public struct VoiceStartParams
    {
        public AudioClip Clip;
        public float Pitch;
        public float Volume;
        public float Delay;
        public float StartTime;
        public float FadeIn;
        public FadeCurveType FadeInCurve;
    }
}
