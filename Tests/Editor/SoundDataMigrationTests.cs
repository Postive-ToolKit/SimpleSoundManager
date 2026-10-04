using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class SoundDataMigrationTests
    {
        [Test]
        public void Volume_WithoutRandom_KeepsValue()
        {
            SoundDataMigration.VolumeFromV1(false, 0.8f, new Vector2(0.1f, 0.2f), out var baseVolume, out var variance);
            Assert.That(baseVolume, Is.EqualTo(0.8f));
            Assert.That(variance, Is.EqualTo(0f));
        }

        [Test]
        public void Volume_WithRandom_ReproducesV1RangeExactly()
        {
            SoundDataMigration.VolumeFromV1(true, 1f, new Vector2(0.6f, 1f), out var baseVolume, out var variance);
            Assert.That(baseVolume, Is.EqualTo(0.8f).Within(0.0001f));
            Assert.That(baseVolume * (1f - variance), Is.EqualTo(0.6f).Within(0.0001f));
            Assert.That(baseVolume * (1f + variance), Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void Volume_WithZeroCenter_HasNoVariance()
        {
            SoundDataMigration.VolumeFromV1(true, 1f, Vector2.zero, out var baseVolume, out var variance);
            Assert.That(baseVolume, Is.EqualTo(0f));
            Assert.That(variance, Is.EqualTo(0f));
        }

        [Test]
        public void Pitch_WithRandom_UsesCenterAndReproducesUpperBound()
        {
            SoundDataMigration.PitchFromV1(true, 1f, new Vector2(0.9f, 1.1f), out var basePitch, out var semitones);
            Assert.That(basePitch, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(basePitch * Mathf.Pow(2f, semitones / 12f), Is.EqualTo(1.1f).Within(0.0001f));
        }

        [Test]
        public void Pitch_WithNonPositiveCenter_HasNoVariance()
        {
            SoundDataMigration.PitchFromV1(true, 1f, new Vector2(-1f, 1f), out _, out var semitones);
            Assert.That(semitones, Is.EqualTo(0f));
        }
    }
}
