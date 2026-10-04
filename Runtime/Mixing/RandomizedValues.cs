using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Mixing
{
    /// <summary>Randomization that is always centered on the base value.</summary>
    public static class RandomizedValues
    {
        public static float Volume(float baseVolume, float variance, float random01)
        {
            var offset = Mathf.Lerp(-variance, variance, Mathf.Clamp01(random01));
            return Mathf.Clamp01(baseVolume * (1f + offset));
        }

        public static float Pitch(float basePitch, float semitones, float random01)
        {
            var offset = Mathf.Lerp(-semitones, semitones, Mathf.Clamp01(random01));
            return Mathf.Clamp(basePitch * Mathf.Pow(2f, offset / 12f), -3f, 3f);
        }
    }
}
