using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class RandomizedValuesTests
    {
        [TestCase(0f)]
        [TestCase(1f)]
        public void Volume_ZeroVariance_ReturnsBase(float random)
        {
            Assert.That(RandomizedValues.Volume(0.7f, 0f, random), Is.EqualTo(0.7f).Within(0.0001f));
        }

        [TestCase(0f, 0.4f)]
        [TestCase(0.5f, 0.5f)]
        [TestCase(1f, 0.6f)]
        public void Volume_RangeIsCenteredOnBase(float random, float expected)
        {
            Assert.That(RandomizedValues.Volume(0.5f, 0.2f, random), Is.EqualTo(expected).Within(0.0001f));
        }

        [Test]
        public void Volume_ClampsToOne()
        {
            Assert.That(RandomizedValues.Volume(1f, 0.5f, 1f), Is.EqualTo(1f));
        }

        [TestCase(0f, 0.5f)]
        [TestCase(0.5f, 1f)]
        [TestCase(1f, 2f)]
        public void Pitch_SemitoneRangeIsCenteredOnBase(float random, float expected)
        {
            Assert.That(RandomizedValues.Pitch(1f, 12f, random), Is.EqualTo(expected).Within(0.0001f));
        }

        [Test]
        public void Pitch_ClampsToThree()
        {
            Assert.That(RandomizedValues.Pitch(2f, 12f, 1f), Is.EqualTo(3f));
        }

        [TestCase(1f, 0f, 0.8f)]
        [TestCase(1f, 0.5f, 1f)]
        [TestCase(1f, 1f, 1.2f)]
        [TestCase(0.5f, 0f, 0.3f)]
        [TestCase(-2.95f, 0f, -3f)]
        [TestCase(2.95f, 1f, 3f)]
        public void LinearPitch_AddsAudioSourceUnits(float pitch, float draw, float expected)
        {
            Assert.That(RandomizedValues.LinearPitch(pitch, 0.2f, draw), Is.EqualTo(expected).Within(0.0001f));
        }

        [TestCase(0f, 0.25f)]
        [TestCase(0.5f, 0.5f)]
        [TestCase(1f, 1f)]
        public void VolumeDecibels_UsesAmplitudeGain(float draw, float expected)
        {
            Assert.That(RandomizedValues.VolumeDecibels(0.5f, 6.0206f, draw), Is.EqualTo(expected).Within(0.0001f));
        }
    }
}
