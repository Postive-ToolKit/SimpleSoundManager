using System.Collections.Generic;
using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class SuppressStackTests
    {
        private static readonly SuppressFade FadeA = new SuppressFade(0.25f, 0.5f, FadeCurveType.Linear, null);
        private static readonly SuppressFade FadeB = new SuppressFade(0.1f, 0.9f, FadeCurveType.Linear, null);
        private readonly List<SuppressChange<string>> _changes = new List<SuppressChange<string>>();

        [SetUp]
        public void SetUp() => _changes.Clear();

        private static SuppressTarget<string>[] Bgm(float gain) => new[] { new SuppressTarget<string>("bgm", gain) };

        [Test]
        public void Push_LowersTargetWithPushFadeOut()
        {
            var stack = new SuppressStack<string>();
            stack.Push(Bgm(0.35f), FadeA, _changes);
            Assert.That(_changes.Count, Is.EqualTo(1));
            Assert.That(_changes[0].Channel, Is.EqualTo("bgm"));
            Assert.That(_changes[0].Target, Is.EqualTo(0.35f));
            Assert.That(_changes[0].Duration, Is.EqualTo(0.25f));
        }

        [Test]
        public void Push_HigherTarget_ProducesNoChange()
        {
            var stack = new SuppressStack<string>();
            stack.Push(Bgm(0.35f), FadeA, _changes);
            _changes.Clear();
            stack.Push(Bgm(0.5f), FadeB, _changes);
            Assert.That(_changes, Is.Empty);
            Assert.That(stack.GetTarget("bgm"), Is.EqualTo(0.35f));
        }

        [Test]
        public void Release_RaisesTargetWithReleasedFadeIn()
        {
            var stack = new SuppressStack<string>();
            var a = stack.Push(Bgm(0.35f), FadeA, _changes);
            stack.Push(Bgm(0.5f), FadeB, _changes);
            _changes.Clear();
            Assert.That(stack.Release(a, _changes), Is.True);
            Assert.That(_changes.Count, Is.EqualTo(1));
            Assert.That(_changes[0].Target, Is.EqualTo(0.5f));
            Assert.That(_changes[0].Duration, Is.EqualTo(0.5f));
        }

        [Test]
        public void ReleaseOrder_DoesNotChangeFinalResult()
        {
            var stack = new SuppressStack<string>();
            var a = stack.Push(Bgm(0.35f), FadeA, _changes);
            var b = stack.Push(Bgm(0.2f), FadeB, _changes);
            stack.Release(b, _changes);
            Assert.That(stack.GetTarget("bgm"), Is.EqualTo(0.35f));
            _changes.Clear();
            stack.Release(a, _changes);
            Assert.That(stack.GetTarget("bgm"), Is.EqualTo(1f));
            Assert.That(_changes[0].Target, Is.EqualTo(1f));
            Assert.That(_changes[0].Duration, Is.EqualTo(0.5f));
        }

        [Test]
        public void DoubleRelease_IsSafe()
        {
            var stack = new SuppressStack<string>();
            var a = stack.Push(Bgm(0.35f), FadeA, _changes);
            stack.Release(a, _changes);
            _changes.Clear();
            Assert.That(stack.Release(a, _changes), Is.False);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void DuplicateChannelInOnePush_ProducesOneChange()
        {
            var stack = new SuppressStack<string>();
            stack.Push(new[] { new SuppressTarget<string>("bgm", 0.5f), new SuppressTarget<string>("bgm", 0.3f) }, FadeA, _changes);
            Assert.That(_changes.Count, Is.EqualTo(1));
            Assert.That(_changes[0].Target, Is.EqualTo(0.3f));
        }
    }
}
