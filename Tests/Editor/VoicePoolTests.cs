using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class VoicePoolTests
    {
        private GameObject _root;

        [SetUp]
        public void SetUp() => _root = new GameObject("PoolRoot");

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        [Test]
        public void Prewarm_CreatesInactiveVoices()
        {
            var pool = new VoicePool(_root.transform, 4, 8);
            Assert.That(pool.CreatedCount, Is.EqualTo(4));
            Assert.That(_root.transform.childCount, Is.EqualTo(4));
            Assert.That(_root.transform.GetChild(0).gameObject.activeSelf, Is.False);
        }

        [Test]
        public void Rent_BeyondMax_ReturnsNull()
        {
            var pool = new VoicePool(_root.transform, 0, 2);
            Assert.That(pool.Rent(), Is.Not.Null);
            Assert.That(pool.Rent(), Is.Not.Null);
            Assert.That(pool.Rent(), Is.Null);
        }

        [Test]
        public void Return_ResetsSourceStateAndBumpsGeneration()
        {
            var pool = new VoicePool(_root.transform, 0, 2);
            var voice = pool.Rent();
            var generation = voice.Generation;
            var source = voice.Source;
            var elsewhere = new GameObject("Elsewhere");
            source.clip = AudioClip.Create("c", 100, 1, 44100, false);
            source.volume = 0.2f;
            source.pitch = 2f;
            source.loop = true;
            source.spatialBlend = 1f;
            source.transform.SetParent(elsewhere.transform);
            voice.Begin("k", null, null, false, 0.5f, 0f, null);

            pool.Return(voice);

            Assert.That(source.clip, Is.Null);
            Assert.That(source.volume, Is.EqualTo(1f));
            Assert.That(source.pitch, Is.EqualTo(1f));
            Assert.That(source.loop, Is.False);
            Assert.That(source.spatialBlend, Is.EqualTo(0f));
            Assert.That(source.transform.parent, Is.SameAs(_root.transform));
            Assert.That(source.gameObject.activeSelf, Is.False);
            Assert.That(voice.State, Is.EqualTo(VoiceState.Idle));
            Assert.That(voice.Generation, Is.EqualTo(generation + 1));
            Object.DestroyImmediate(elsewhere);
        }

        [Test]
        public void FindOldestStealable_SkipsExclusiveVoices()
        {
            var pool = new VoicePool(_root.transform, 0, 3);
            var bgm = pool.Rent();
            bgm.Begin("bgm", null, null, true, 1f, 0f, null);
            var first = pool.Rent();
            first.Begin("a", null, null, false, 1f, 1f, null);
            var second = pool.Rent();
            second.Begin("b", null, null, false, 1f, 2f, null);
            Assert.That(pool.FindOldestStealable(), Is.SameAs(first));
        }

        [Test]
        public void DestroyedFreeVoice_IsSkipped()
        {
            var pool = new VoicePool(_root.transform, 1, 1);
            Object.DestroyImmediate(_root.transform.GetChild(0).gameObject);
            var voice = pool.Rent();
            Assert.That(voice, Is.Not.Null);
            Assert.That(voice.Source, Is.Not.Null);
        }

        [Test]
        public void UpdateFollow_KeepsLastPositionWhenTargetDestroyed()
        {
            var pool = new VoicePool(_root.transform, 0, 1);
            var voice = pool.Rent();
            var target = new GameObject("Target");
            target.transform.position = new Vector3(3f, 4f, 0f);
            voice.Begin("k", null, null, false, 1f, 0f, target.transform);
            voice.UpdateFollow();
            Object.DestroyImmediate(target);
            voice.UpdateFollow();
            Assert.That(voice.Source.transform.position, Is.EqualTo(new Vector3(3f, 4f, 0f)));
            pool.Return(voice);
            Assert.That(pool.Rent(), Is.SameAs(voice));
        }
    }
}
