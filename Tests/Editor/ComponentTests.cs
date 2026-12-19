using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Components;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEditor;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class ComponentTests
    {
        private GameObject _managerObject;
        private GameObject _target;

        [TearDown]
        public void TearDown()
        {
            if (_target != null) Object.DestroyImmediate(_target);
            if (_managerObject != null) Object.DestroyImmediate(_managerObject);
        }

        private SoundManager CreateManager(TestLibrary library, params Postive.SimpleSoundAssetManager.Runtime.Data.SoundChannel[] channels)
        {
            _managerObject = new GameObject("SoundManager");
            var manager = _managerObject.AddComponent<SoundManager>();
            manager.Initialize(new SoundSystemSettings(null, channels, null, null, 0, 8, false),
                library, new MemoryStore());
            return manager;
        }

        [Test]
        public void Player_OnPlayOnlyReceivesStartsRequestedByThisComponent()
        {
            var library = new TestLibrary();
            library.Add(TestSounds.Sound("hit", effects: new SoundEffect[] { new StartDelayEffect(0.25f) }));
            var manager = CreateManager(library);
            _target = new GameObject("Emitter");
            var player = _target.AddComponent<SoundPlayerComponent>();
            var starts = 0;
            player.OnPlay.AddListener(_ => starts++);
            player.PlaySoundByName("hit");
            manager.System.Play("hit");
            Assert.That(starts, Is.Zero);
            manager.System.Tick(0.25f, 0.25f);
            Assert.That(starts, Is.EqualTo(1));
            player.PlaySoundAtTransform();
            manager.System.StopAll();
            manager.System.Play("hit");
            manager.System.Tick(0.25f, 0.25f);
            Assert.That(starts, Is.EqualTo(1));
        }

        [Test]
        public void Suppressor_BeginAndEnd_DriveChannelGain()
        {
            var bgm = TestSounds.Channel("bgm");
            var manager = CreateManager(new TestLibrary(), bgm);
            _target = new GameObject("Suppressor");
            var suppressor = _target.AddComponent<SoundSuppressorComponent>();
            var so = new SerializedObject(suppressor);
            so.FindProperty("_preset").objectReferenceValue = TestSounds.Preset(bgm, 0.2f, 0f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();

            suppressor.Begin();
            manager.System.Tick(0.01f, 0.01f);
            Assert.That(manager.System.GetChannelGain(bgm), Is.EqualTo(0.2f).Within(0.001f));
            suppressor.End();
            manager.System.Tick(0.01f, 0.01f);
            Assert.That(manager.System.GetChannelGain(bgm), Is.EqualTo(1f).Within(0.001f));
            Assert.That(suppressor.IsSuppressing, Is.False);
        }

        [Test]
        public void BgmPlayer_PlayUsesExclusiveChannel()
        {
            var bgm = TestSounds.Channel("bgm", exclusive: true);
            var library = new TestLibrary();
            library.Add(TestSounds.Sound("main", bgm, loop: true));
            CreateManager(library, bgm);
            _target = new GameObject("Bgm");
            _target.SetActive(false);
            var player = _target.AddComponent<BgmPlayerComponent>();
            var so = new SerializedObject(player);
            so.FindProperty("_sound").stringValue = "main";
            so.ApplyModifiedPropertiesWithoutUndo();

            player.Play();
            Assert.That(player.Handle.IsValid, Is.True);
            player.Stop();
            Assert.That(player.Handle.IsValid, Is.False);
        }

        [Test]
        public void BgmPlayer_DisableWithoutManager_DoesNotCreateManager()
        {
            Assert.That(SoundManager.HasInstance, Is.False);
            _target = new GameObject("Bgm");
            var player = _target.AddComponent<BgmPlayerComponent>();
            Object.DestroyImmediate(_target);
            _target = null;
#if UNITY_2022_2_OR_NEWER
            Assert.That(Object.FindFirstObjectByType<SoundManager>(), Is.Null);
#else
            Assert.That(Object.FindObjectOfType<SoundManager>(), Is.Null);
#endif
        }
    }
}
