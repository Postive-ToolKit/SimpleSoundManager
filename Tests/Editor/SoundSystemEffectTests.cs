using System.Collections.Generic;
using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed partial class SoundSystemTests
    {
        [System.Serializable]
        private sealed class Probe : SoundEffect
        {
            [System.NonSerialized] public int PrepareCount;
            [System.NonSerialized] public int ApplyCount;
            [System.NonSerialized] public int PlayCount;
            [System.NonSerialized] public int ResetCount;
            public override void OnBeforePlay(ref VoiceStartParams start)
            {
                PrepareCount++;
                start.Pitch += 0.25f;
                start.Volume *= 0.5f;
            }

            public override void Apply(AudioSource source) => ApplyCount++;
            public override void OnPlay(SoundHandle handle) => PlayCount++;
            public override void Reset(AudioSource source) => ResetCount++;
        }

        [System.Serializable]
        private sealed class ClipOverride : SoundEffect
        {
            public AudioClip Replacement;
            public override void OnBeforePlay(ref VoiceStartParams start) => start.Clip = Replacement;
        }

        [Test]
        public void BeforePlay_CanCancelOrReplaceClipWithoutLeakingTheVoice()
        {
            Create(poolMax: 1);
            var data = _library.Add(TestSounds.Sound("a", effects: new SoundEffect[] { new ClipOverride(), new Probe() }));
            var probe = (Probe)data.Effects[1];
            var calls = 0;
            _system.Played += _ => calls++;
            Assert.That(_system.Play("a").IsValid, Is.False);
            Assert.That(calls, Is.Zero);
            Assert.That(probe.ApplyCount, Is.Zero);
            Assert.That(_system.ActiveVoiceCount, Is.Zero);
            var replacement = TestSounds.Sound("variant").Clip;
            ((ClipOverride)data.Effects[0]).Replacement = replacement;
            var handle = _system.Play("a");
            Assert.That(handle.Source.clip, Is.SameAs(replacement));
            Assert.That(calls, Is.EqualTo(1));
            _system.Dispose();
            Assert.That(probe.ResetCount, Is.EqualTo(1));
            Assert.That(handle.IsValid, Is.False);
        }

        [TestCase(RandomPitchMode.Pitch, 0.2f, RandomVolumeMode.Relative, 0.2f)]
        [TestCase(RandomPitchMode.Semitones, 12f, RandomVolumeMode.Decibels, 3f)]
        public void RandomEffects_SampleOnceInOrderThenKeepGainAndPitch(RandomPitchMode pitchMode,
            float pitchAmount, RandomVolumeMode volumeMode, float volumeAmount)
        {
            Create();
            var data = _library.Add(TestSounds.Sound("a", volume: 0.8f, effects: new SoundEffect[]
            {
                new Probe(), new RandomPitchEffect(pitchMode, pitchAmount), new RandomVolumeEffect(volumeMode, volumeAmount)
            }));
            var saved = Random.state;
            try
            {
                Random.InitState(167);
                _ = data.Clip;
                var pitch = ((RandomPitchEffect)data.Effects[1]).Sample(1.25f, Random.value);
                var volume = ((RandomVolumeEffect)data.Effects[2]).Sample(0.4f, Random.value);
                Random.InitState(167);
                var handle = _system.Play("a", new PlayParams { VolumeScale = 0.75f });
                Assert.That(handle.Source.pitch, Is.EqualTo(pitch).Within(0.0001f));
                Assert.That(handle.Source.volume, Is.EqualTo(volume * 0.75f).Within(0.0001f));
                handle.SetVolume(0.5f);
                Tick(0.3f);
                Assert.That(handle.Source.pitch, Is.EqualTo(pitch).Within(0.0001f));
                Assert.That(handle.Source.volume, Is.EqualTo(volume * 0.375f).Within(0.0001f));
                Assert.That(((Probe)data.Effects[0]).PrepareCount, Is.EqualTo(1));
            }
            finally { Random.state = saved; }
        }

        [Test]
        public void PlayEvent_WaitsForActualStartAndFiresOnceForLoop()
        {
            Create();
            var data = _library.Add(TestSounds.Sound("a", loop: true, effects: new SoundEffect[]
            {
                new StartDelayEffect(0.25f), new Probe(), new PlayEventEffect()
            }));
            var probe = (Probe)data.Effects[1];
            AudioSource started = null;
            var order = new List<string>();
            ((PlayEventEffect)data.Effects[2]).Started.AddListener(source =>
            {
                started = source;
                order.Add("event");
            });
            _system.Played += handle => order.Add(handle.Key + "/" + handle.State);
            var sound = _system.Play("a");
            Tick(0.1f);
            Assert.That(order, Is.Empty);
            Assert.That(probe.ApplyCount, Is.EqualTo(1));
            Assert.That(probe.PlayCount, Is.Zero);
            Tick(0.15f);
            Tick(4f);
            Assert.That(order, Is.EqualTo(new[] { "event", "a/Playing" }));
            Assert.That(started, Is.SameAs(sound.Source));
            Assert.That(probe.PlayCount, Is.EqualTo(1));
            Assert.That(sound.Data, Is.SameAs(data));
        }

        [Test]
        public void Played_SkipsRejectedCancelledAndReusedExclusiveStarts()
        {
            var channel = TestSounds.Channel("music", exclusive: true);
            Create(channels: channel);
            _library.Add(TestSounds.Sound("a", cooldown: 1f));
            _library.Add(TestSounds.Sound("b", effects: new SoundEffect[] { new StartDelayEffect(0.1f) }));
            _library.Add(TestSounds.Sound("song", channel, loop: true));
            var keys = new List<string>();
            _system.Played += h => keys.Add(h.Key);
            _system.Play("missing");
            _system.Play("a");
            _system.Play("a");
            _system.Play("b").Stop();
            _system.Play("song");
            _system.Play("song");
            Tick(1f);
            Assert.That(keys, Is.EqualTo(new[] { "a", "song" }));
        }

        [Test]
        public void EffectToggle_DoesNotChangePendingVoiceOrLeakToNextPlay()
        {
            Create(poolMax: 1);
            var data = _library.Add(TestSounds.Sound("a", effects: new SoundEffect[]
                { new StartDelayEffect(0.25f), new Probe() }));
            var probe = (Probe)data.Effects[1];
            var handle = _system.Play("a");
            probe.Enabled = false;
            Tick(0.25f);
            Assert.That(handle.Source.pitch, Is.EqualTo(1.25f).Within(0.0001f));
            Assert.That(probe.PlayCount, Is.EqualTo(1));
            var previous = handle.Source;
            handle.Stop();
            Assert.That(probe.ResetCount, Is.EqualTo(1));

            var next = _system.Play("a");
            Tick(0.25f);
            Assert.That(next.Source, Is.SameAs(previous));
            Assert.That(next.Source.pitch, Is.EqualTo(1f));
            Assert.That(next.Source.volume, Is.EqualTo(1f));
            next.Stop();
            Assert.That(probe.PrepareCount, Is.EqualTo(1));
            Assert.That(probe.ApplyCount, Is.EqualTo(1));
            Assert.That(probe.PlayCount, Is.EqualTo(1));
            Assert.That(probe.ResetCount, Is.EqualTo(1));
        }

        [TestCase(CrossFadeMode.Simultaneous)]
        [TestCase(CrossFadeMode.OutThenIn)]
        public void CrossFade_PlayEventObservesInitialGainAtScheduledStart(CrossFadeMode mode)
        {
            Create();
            _library.Add(TestSounds.Sound("old", loop: true));
            var data = _library.Add(TestSounds.Sound("new", loop: true, effects: new SoundEffect[] { new PlayEventEffect() }));
            var levels = new List<float>();
            ((PlayEventEffect)data.Effects[0]).Started.AddListener(source => levels.Add(source.volume));
            var original = _system.Play("old");
            var next = original.CrossFadeTo("new", new CrossFadeOptions
            {
                Duration = 0.5f, Mode = mode, Gap = 0.25f, UseScaledTime = true
            });
            if (mode == CrossFadeMode.OutThenIn)
            {
                _system.Tick(1f, 0f);
                Assert.That(levels, Is.Empty);
                Tick(0.5f);
                Assert.That(levels, Is.Empty);
                Tick(0.25f);
            }
            Assert.That(levels, Is.EqualTo(new[] { 0f }));
            Assert.That(next.Source.volume, Is.Zero);
            Tick(0.25f);
            Assert.That(next.Source.volume, Is.InRange(0.4f, 0.8f));
            Tick(0.25f);
            Assert.That(next.Source.volume, Is.EqualTo(1f));
            Assert.That(levels.Count, Is.EqualTo(1));
        }

        [Test]
        public void RejectedCrossFade_LeavesOriginalPlaying()
        {
            Create();
            _library.Add(TestSounds.Sound("old", loop: true));
            var original = _system.Play("old");
            Assert.That(original.CrossFadeTo("missing").IsValid, Is.False);
            Tick(2f);
            Assert.That(original.State, Is.EqualTo(VoiceState.Playing));
        }

        [TestCase(0f)]
        [TestCase(0.25f)]
        public void PlayCallback_CanReplaceItsOwnVoiceWithoutRebindingTheOldHandle(float delay)
        {
            Create(poolMax: 1);
            var data = _library.Add(TestSounds.Sound("first", effects: new SoundEffect[]
                { new StartDelayEffect(delay), new PlayEventEffect(), new Probe() }));
            _library.Add(TestSounds.Sound("next", effects: new SoundEffect[] { new StartDelayEffect(1f) }));
            SoundHandle replacement = default;
            ((PlayEventEffect)data.Effects[1]).Started.AddListener(_ => replacement = _system.Play("next"));
            var initial = _system.Play("first");
            if (delay > 0f) Tick(delay);
            Assert.That(initial.IsValid, Is.False);
            Assert.That(initial.Source, Is.Null);
            Assert.That(replacement.Key, Is.EqualTo("next"));
            Assert.That(((Probe)data.Effects[2]).PlayCount, Is.Zero);
            Assert.That(_system.ActiveVoiceCount, Is.EqualTo(1));
            Tick(0.8f);
            Assert.That(replacement.State, Is.EqualTo(VoiceState.Waiting));
            Tick(0.25f);
            Assert.That(replacement.State, Is.EqualTo(VoiceState.Playing));
        }
    }
}
