using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Data
{
    /// <summary>Converts v1 absolute random ranges into v2 base value + variance.</summary>
    public static class SoundDataMigration
    {
        public const int CurrentVersion = 3;

        public static void VolumeFromV1(bool useRandom, float volume, Vector2 range,
            out float baseVolume, out float variance)
        {
            if (!useRandom)
            {
                baseVolume = volume;
                variance = 0f;
                return;
            }
            var min = Mathf.Min(range.x, range.y);
            var max = Mathf.Max(range.x, range.y);
            baseVolume = (min + max) * 0.5f;
            variance = baseVolume > 0f ? Mathf.Clamp01((max - min) / (max + min)) : 0f;
        }

        public static void PitchFromV1(bool useRandom, float pitch, Vector2 range,
            out float basePitch, out float semitones)
        {
            if (!useRandom)
            {
                basePitch = pitch;
                semitones = 0f;
                return;
            }
            var min = Mathf.Min(range.x, range.y);
            var max = Mathf.Max(range.x, range.y);
            basePitch = (min + max) * 0.5f;
            semitones = basePitch > 0f && max > 0f
                ? Mathf.Clamp(12f * Mathf.Log(max / basePitch, 2f), 0f, 12f)
                : 0f;
        }
    }
}
