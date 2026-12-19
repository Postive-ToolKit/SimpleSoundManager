using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed partial class SoundSystemTests
    {
        private GameObject _root;
        private TestLibrary _library;
        private MemoryStore _store;
        private SoundSystem _system;
        private bool _sourcesPlaying;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("SoundRoot");
            _library = new TestLibrary();
            _store = new MemoryStore();
            _sourcesPlaying = true;
        }

        [TearDown]
        public void TearDown()
        {
            _system?.Dispose();
            _system = null;
            Object.DestroyImmediate(_root);
        }

        private SoundSystem Create(int poolMax = 8, SoundChannel master = null, SoundChannel defaultChannel = null,
            params SoundChannel[] channels)
        {
            _system = new SoundSystem(
                new SoundSystemSettings(null, channels, master, defaultChannel, 0, poolMax, true),
                _library, _store, _root.transform, _ => _sourcesPlaying);
            return _system;
        }

        private void Tick(float seconds) => _system.Tick(seconds, seconds);

        [Test]
        public void Play_UnknownKey_ReturnsInvalidHandle()
        {
            Create();
            Assert.That(_system.Play("missing").IsValid, Is.False);
        }

        [Test]
        public void Play_AppliesBaseVolumeAndLoop()
        {
            Create();
            _library.Add(TestSounds.Sound("a", volume: 0.6f, loop: true));
            var handle = _system.Play("a");
            Assert.That(handle.IsValid, Is.True);
            Assert.That(handle.Source.volume, Is.EqualTo(0.6f).Within(0.0001f));
            Assert.That(handle.Source.loop, Is.True);
            Assert.That(handle.State, Is.EqualTo(VoiceState.Playing));
        }

        [Test]
        public void Cooldown_IgnoresRepeatWithinWindow()
        {
            Create();
            _library.Add(TestSounds.Sound("hit", cooldown: 0.05f));
            Assert.That(_system.Play("hit").IsValid, Is.True);
            Tick(0.02f);
            Assert.That(_system.Play("hit").IsValid, Is.False);
            Tick(0.05f);
            Assert.That(_system.Play("hit").IsValid, Is.True);
        }

        [Test]
        public void MaxInstances_StopsOldestVoice()
        {
            Create();
            _library.Add(TestSounds.Sound("hit", maxInstances: 2));
            var first = _system.Play("hit");
            _system.Play("hit");
            _system.Play("hit");
            Assert.That(first.IsValid, Is.False);
            Assert.That(_system.ActiveVoiceCount, Is.EqualTo(2));
        }

        [Test]
        public void PoolMax_StealsOldestNonExclusiveVoice()
        {
            var bgm = TestSounds.Channel("bgm", exclusive: true);
            Create(poolMax: 2, channels: bgm);
            _library.Add(TestSounds.Sound("music", bgm, loop: true));
            _library.Add(TestSounds.Sound("a"));
            _library.Add(TestSounds.Sound("b"));
            var music = _system.Play("music");
            Tick(0.1f);
            var a = _system.Play("a");
            Tick(0.1f);
            var b = _system.Play("b");
            Assert.That(music.IsValid, Is.True);
            Assert.That(a.IsValid, Is.False);
            Assert.That(b.IsValid, Is.True);
        }

        [Test]
        public void Suppress_LowersAndRestoresChannelGain()
        {
            var bgm = TestSounds.Channel("bgm");
            Create(channels: bgm);
            _library.Add(TestSounds.Sound("music", bgm, loop: true));
            var handle = _system.Play("music");
            var suppression = _system.Suppress(TestSounds.Preset(bgm, 0.35f, 0.25f, 0.5f));
            Tick(0.25f);
            Assert.That(handle.Source.volume, Is.EqualTo(0.35f).Within(0.001f));
            suppression.Dispose();
            Tick(0.5f);
            Assert.That(handle.Source.volume, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void Suppress_ReleasedMidFade_ReturnsToFullGain()
        {
            var bgm = TestSounds.Channel("bgm");
            Create(channels: bgm);
            var suppression = _system.Suppress(TestSounds.Preset(bgm, 0.35f, 0.25f, 0.5f));
            Tick(0.1f);
            suppression.Dispose();
            suppression.Dispose();
            Tick(0.5f);
            Assert.That(_system.GetChannelGain(bgm), Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void Mute_UserAndSystemAreSeparate()
        {
            var sfx = TestSounds.Channel("sfx");
            Create(channels: sfx);
            var systemMute = _system.PushSystemMute(sfx);
            Assert.That(_system.IsMuted(sfx), Is.True);
            _system.SetMuted(sfx, true);
            systemMute.Dispose();
            Assert.That(_system.IsMuted(sfx), Is.True);
            _system.SetMuted(sfx, false);
            Assert.That(_system.IsMuted(sfx), Is.False);
            Assert.That(_store.Mutes["sfx"], Is.False);
        }

        [Test]
        public void MasterGain_AppliesToOtherChannelsWithoutMixer()
        {
            var master = TestSounds.Channel("master");
            var sfx = TestSounds.Channel("sfx");
            Create(master: master, channels: sfx);
            _library.Add(TestSounds.Sound("a", sfx, loop: true));
            var handle = _system.Play("a");
            _system.SetVolume(master, 0.5f);
            _system.SetVolume(sfx, 0.5f);
            Tick(0.01f);
            Assert.That(handle.Source.volume, Is.EqualTo(0.25f).Within(0.001f));
        }

        [Test]
        public void Persistence_RestoresVolumeAndMute()
        {
            var sfx = TestSounds.Channel("sfx");
            Create(channels: sfx);
            _system.SetVolume(sfx, 0.3f);
            _system.SetMuted(sfx, true);
            _system.Dispose();
            Assert.That(_store.FlushCount, Is.GreaterThan(0));

            Create(channels: sfx);
            Assert.That(_system.GetVolume(sfx), Is.EqualTo(0.3f).Within(0.0001f));
            Assert.That(_system.IsMuted(sfx), Is.True);
        }

        [Test]
        public void Persistence_ClampsCorruptedValues()
        {
            var sfx = TestSounds.Channel("sfx");
            var bgm = TestSounds.Channel("bgm");
            _store.Volumes["sfx"] = float.NaN;
            _store.Volumes["bgm"] = 4f;
            Create(channels: new[] { sfx, bgm });
            Assert.That(_system.GetVolume(sfx), Is.EqualTo(1f));
            Assert.That(_system.GetVolume(bgm), Is.EqualTo(1f));
        }

        [Test]
        public void Exclusive_AutoCrossFades()
        {
            var bgm = TestSounds.Channel("bgm", exclusive: true,
                crossFade: new CrossFadeOptions { Duration = 1f });
            Create(channels: bgm);
            _library.Add(TestSounds.Sound("main", bgm, loop: true));
            _library.Add(TestSounds.Sound("dungeon", bgm, loop: true));
            var main = _system.Play("main");
            Tick(1f);
            Assert.That(main.Source.volume, Is.EqualTo(1f).Within(0.001f));
            var dungeon = _system.Play("dungeon");
            Tick(0.5f);
            Assert.That(main.Source.volume, Is.EqualTo(0.7071f).Within(0.001f));
            Assert.That(dungeon.Source.volume, Is.EqualTo(0.7071f).Within(0.001f));
            Assert.That(main.IsPlaying, Is.False);
            Tick(0.5f);
            Assert.That(main.IsValid, Is.False);
            Assert.That(dungeon.Source.volume, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void Exclusive_SameKey_ReturnsExistingVoice()
        {
            var bgm = TestSounds.Channel("bgm", exclusive: true);
            Create(channels: bgm);
            _library.Add(TestSounds.Sound("main", bgm, loop: true));
            var first = _system.Play("main");
            var second = _system.Play("main");
            Assert.That(second.Source, Is.SameAs(first.Source));
            Assert.That(_system.ActiveVoiceCount, Is.EqualTo(1));
        }

        [Test]
        public void Exclusive_NaturalEnd_AllowsSameKeyAgain()
        {
            var bgm = TestSounds.Channel("bgm", exclusive: true);
            Create(channels: bgm);
            _library.Add(TestSounds.Sound("jingle", bgm));
            var first = _system.Play("jingle");
            _sourcesPlaying = false;
            Tick(0.1f);
            Assert.That(first.IsValid, Is.False);
            _sourcesPlaying = true;
            Assert.That(_system.Play("jingle").IsValid, Is.True);
        }

        [Test]
        public void NaturalEnd_ReleasesVoice()
        {
            Create();
            _library.Add(TestSounds.Sound("a"));
            var handle = _system.Play("a");
            _sourcesPlaying = false;
            Tick(0.1f);
            Assert.That(handle.IsValid, Is.False);
            Assert.That(_system.ActiveVoiceCount, Is.EqualTo(0));
        }

        [Test]
        public void ApplicationPaused_DoesNotReleaseVoices()
        {
            Create();
            _library.Add(TestSounds.Sound("a"));
            var handle = _system.Play("a");
            _system.SetApplicationPaused(true);
            _sourcesPlaying = false;
            Tick(0.1f);
            Assert.That(handle.IsValid, Is.True);
        }

        [Test]
        public void StartDelayEffect_WaitsBeforePlaying()
        {
            Create();
            _library.Add(TestSounds.Sound("a", effects: new SoundEffect[] { new StartDelayEffect(0.2f) }));
            var handle = _system.Play("a");
            Assert.That(handle.State, Is.EqualTo(VoiceState.Waiting));
            Tick(0.1f);
            Assert.That(handle.State, Is.EqualTo(VoiceState.Waiting));
            Tick(0.11f);
            Assert.That(handle.State, Is.EqualTo(VoiceState.Playing));
        }

        [Test]
        public void FadeOut_ReleasesAfterDuration()
        {
            Create();
            _library.Add(TestSounds.Sound("a", loop: true));
            var handle = _system.Play("a");
            handle.FadeOut(0.5f);
            Assert.That(handle.IsPlaying, Is.False);
            Tick(0.25f);
            Assert.That(handle.Source.volume, Is.EqualTo(0.5f).Within(0.001f));
            Tick(0.25f);
            Assert.That(handle.IsValid, Is.False);
        }

        [Test]
        public void HandleCrossFadeTo_OnNonExclusiveChannel_SwapsVoices()
        {
            Create();
            _library.Add(TestSounds.Sound("rain", loop: true));
            _library.Add(TestSounds.Sound("storm", loop: true));
            var rain = _system.Play("rain");
            var storm = rain.CrossFadeTo("storm", new CrossFadeOptions { Duration = 1f });
            Tick(0.5f);
            Assert.That(rain.Source.volume, Is.EqualTo(0.7071f).Within(0.001f));
            Assert.That(storm.Source.volume, Is.EqualTo(0.7071f).Within(0.001f));
            Tick(0.5f);
            Assert.That(rain.IsValid, Is.False);
            Assert.That(storm.IsPlaying, Is.True);
        }

        [Test]
        public void StopChannel_FadesOnlyThatChannel()
        {
            var ui = TestSounds.Channel("ui");
            var combat = TestSounds.Channel("combat");
            Create(channels: new[] { ui, combat });
            _library.Add(TestSounds.Sound("click", ui, loop: true));
            _library.Add(TestSounds.Sound("hit", combat, loop: true));
            var click = _system.Play("click");
            var hit = _system.Play("hit");
            _system.StopChannel(combat, 0f);
            Assert.That(hit.IsValid, Is.False);
            Assert.That(click.IsValid, Is.True);
        }

        [Test]
        public void StaleHandle_DoesNotControlRecycledVoice()
        {
            Create(poolMax: 1);
            _library.Add(TestSounds.Sound("a", loop: true));
            _library.Add(TestSounds.Sound("b", loop: true));
            var a = _system.Play("a");
            a.Stop();
            var b = _system.Play("b");
            a.Stop();
            Assert.That(b.IsValid, Is.True);
        }
    }
}
