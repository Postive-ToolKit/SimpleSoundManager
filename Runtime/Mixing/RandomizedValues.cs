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

        public static float VolumeDecibels(float baseVolume, float decibels, float random01)
        {
            var offset = Mathf.Lerp(-decibels, decibels, random01);
            return Mathf.Clamp01(baseVolume * Mathf.Pow(10f, offset / 20f));
        }

        /// <summary>Adds a uniform offset in AudioSource.pitch units, independent of the base pitch.</summary>
        public static float LinearPitch(float basePitch, float amount, float random01)
        {
            return Mathf.Clamp(basePitch + Mathf.Lerp(-amount, amount, random01), -3f, 3f);
        }

        public static float Pitch(float basePitch, float semitones, float random01)
        {
            var offset = Mathf.Lerp(-semitones, semitones, Mathf.Clamp01(random01));
            return Mathf.Clamp(basePitch * Mathf.Pow(2f, offset / 12f), -3f, 3f);
        }
    }
}
