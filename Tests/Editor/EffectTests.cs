using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class EffectTests
    {
        private GameObject _go;
        private AudioSource _source;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("EffectVoice");
            _source = _go.AddComponent<AudioSource>();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_go);

        [Test]
        public void StartDelay_AddsDelay()
        {
            var p = new VoiceStartParams { Delay = 0.1f };
            new StartDelayEffect(0.25f).OnBeforePlay(ref p);
            Assert.That(p.Delay, Is.EqualTo(0.35f).Within(0.0001f));
        }

        [Test]
        public void StartOffset_Normalized_UsesClipLength()
        {
            var p = new VoiceStartParams { Clip = AudioClip.Create("c", 88200, 1, 44100, false) };
            new StartOffsetEffect(0.5f, normalized: true).OnBeforePlay(ref p);
            Assert.That(p.StartTime, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void StartOffset_Seconds_IsClampedInsideClip()
        {
            var p = new VoiceStartParams { Clip = AudioClip.Create("c", 44100, 1, 44100, false) };
            new StartOffsetEffect(5f, normalized: false).OnBeforePlay(ref p);
            Assert.That(p.StartTime, Is.LessThan(1f));
        }

        [Test]
        public void FadeIn_SetsLongestFade()
        {
            var p = new VoiceStartParams { FadeIn = 0.1f };
            new FadeInEffect(0.4f, FadeCurveType.EqualPower).OnBeforePlay(ref p);
            Assert.That(p.FadeIn, Is.EqualTo(0.4f));
            Assert.That(p.FadeInCurve, Is.EqualTo(FadeCurveType.EqualPower));
        }

        [Test]
        public void LowPass_ApplyEnablesAndConfigures_ResetDisables()
        {
            var effect = new LowPassEffect(1200f, 2f);
            effect.Apply(_source);
            var filter = _go.GetComponent<AudioLowPassFilter>();
            Assert.That(filter, Is.Not.Null);
            Assert.That(filter.enabled, Is.True);
            Assert.That(filter.cutoffFrequency, Is.EqualTo(1200f));
            effect.Reset(_source);
            Assert.That(filter.enabled, Is.False);
        }

        [Test]
        public void Apply_Twice_ReusesFilterComponent()
        {
            var effect = new EchoEffect(300f, 0.4f, 1f, 1f);
            effect.Apply(_source);
            effect.Apply(_source);
            Assert.That(_go.GetComponents<AudioEchoFilter>().Length, Is.EqualTo(1));
        }
    }
}
