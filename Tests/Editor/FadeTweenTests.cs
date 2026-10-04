using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class FadeTweenTests
    {
        [Test]
        public void Hold_ReturnsValueAndIsInactive()
        {
            var tween = FadeTween.Hold(0.4f);
            Assert.That(tween.Value, Is.EqualTo(0.4f));
            Assert.That(tween.IsActive, Is.False);
        }

        [Test]
        public void Linear_Midpoint_IsHalfway()
        {
            var tween = FadeTween.Start(0f, 1f, 2f, FadeCurveType.Linear);
            tween.Tick(1f, 1f);
            Assert.That(tween.Value, Is.EqualTo(0.5f).Within(0.0001f));
        }

        [Test]
        public void EqualPower_Midpoint_BothDirectionsAreAbout0707()
        {
            var fadeIn = FadeTween.Start(0f, 1f, 1f, FadeCurveType.EqualPower);
            var fadeOut = FadeTween.Start(1f, 0f, 1f, FadeCurveType.EqualPower);
            fadeIn.Tick(0.5f, 0.5f);
            fadeOut.Tick(0.5f, 0.5f);
            Assert.That(fadeIn.Value, Is.EqualTo(0.7071f).Within(0.001f));
            Assert.That(fadeOut.Value, Is.EqualTo(0.7071f).Within(0.001f));
        }

        [Test]
        public void ZeroDuration_ReturnsTargetImmediately()
        {
            var tween = FadeTween.Start(1f, 0.2f, 0f);
            Assert.That(tween.Value, Is.EqualTo(0.2f));
            Assert.That(tween.IsActive, Is.False);
        }

        [Test]
        public void Tick_ClampsAtEnd()
        {
            var tween = FadeTween.Start(0f, 1f, 1f, FadeCurveType.Linear);
            tween.Tick(5f, 5f);
            Assert.That(tween.Value, Is.EqualTo(1f));
            Assert.That(tween.IsActive, Is.False);
        }

        [Test]
        public void ScaledTime_IgnoresUnscaledDelta()
        {
            var tween = FadeTween.Start(0f, 1f, 1f, FadeCurveType.Linear, null, useScaledTime: true);
            tween.Tick(1f, 0f);
            Assert.That(tween.Value, Is.EqualTo(0f));
            tween.Tick(0f, 0.25f);
            Assert.That(tween.Value, Is.EqualTo(0.25f).Within(0.0001f));
        }

        [Test]
        public void DownwardFade_FromPartialValue_StartsAtThatValue()
        {
            var tween = FadeTween.Start(0.6f, 0f, 1f, FadeCurveType.EqualPower);
            Assert.That(tween.Value, Is.EqualTo(0.6f).Within(0.0001f));
        }
    }
}
