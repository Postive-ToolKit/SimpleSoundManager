using System.Collections.Generic;
using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class ExclusiveTrackTests
    {
        private readonly List<int> _stop = new List<int>();
        private readonly List<int> _finished = new List<int>();

        [SetUp]
        public void SetUp()
        {
            _stop.Clear();
            _finished.Clear();
        }

        private static CrossFadeOptions Fade(float duration, CrossFadeMode mode = CrossFadeMode.Simultaneous, float gap = 0f)
            => new CrossFadeOptions { Duration = duration, Curve = FadeCurveType.EqualPower, Mode = mode, Gap = gap };

        [Test]
        public void StartFromSilence_FadesInOnly()
        {
            var track = new ExclusiveTrack();
            Assert.That(track.Start(1, "a", Fade(1f), _stop), Is.EqualTo(0f));
            Assert.That(track.GetGain(1), Is.EqualTo(0f));
            track.Tick(0.5f, 0.5f, _finished);
            Assert.That(track.GetGain(1), Is.EqualTo(0.7071f).Within(0.001f));
            track.Tick(0.5f, 0.5f, _finished);
            Assert.That(track.GetGain(1), Is.EqualTo(1f));
            Assert.That(_stop, Is.Empty);
        }

        [Test]
        public void CrossFade_EqualPowerMidpoint_ThenOldTrackFinishes()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            track.Start(2, "b", Fade(1f), _stop);
            track.Tick(0.5f, 0.5f, _finished);
            Assert.That(track.GetGain(1), Is.EqualTo(0.7071f).Within(0.001f));
            Assert.That(track.GetGain(2), Is.EqualTo(0.7071f).Within(0.001f));
            track.Tick(0.5f, 0.5f, _finished);
            Assert.That(_finished, Is.EqualTo(new[] { 1 }));
            Assert.That(track.Entries.Count, Is.EqualTo(1));
            Assert.That(track.Current.VoiceId, Is.EqualTo(2));
        }

        [Test]
        public void ChainedTransition_DoesNotJumpGain()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            track.Start(2, "b", Fade(1f), _stop);
            track.Tick(0.5f, 0.5f, _finished);
            var gainA = track.GetGain(1);
            var gainB = track.GetGain(2);

            track.Start(3, "c", Fade(1f), _stop);

            Assert.That(track.GetGain(1), Is.EqualTo(gainA).Within(0.0001f));
            Assert.That(track.GetGain(2), Is.EqualTo(gainB).Within(0.0001f));
            Assert.That(track.GetGain(3), Is.EqualTo(0f));
            Assert.That(track.IsFadingOut(2), Is.True);
            track.Tick(0.25f, 0.25f, _finished);
            Assert.That(track.GetGain(2), Is.LessThan(gainB));
            Assert.That(track.GetGain(1), Is.LessThan(gainA));
        }

        [Test]
        public void SameKey_IsIgnoredUnlessRestartIfSame()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            Assert.That(track.ShouldStart("a", Fade(1f)), Is.False);
            var restart = Fade(1f);
            restart.RestartIfSame = true;
            Assert.That(track.ShouldStart("a", restart), Is.True);
            Assert.That(track.ShouldStart("b", Fade(1f)), Is.True);
        }

        [Test]
        public void OutThenIn_DelaysNewTrackByDurationPlusGap()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            var delay = track.Start(2, "b", Fade(0.5f, CrossFadeMode.OutThenIn, 0.25f), _stop);
            Assert.That(delay, Is.EqualTo(0.75f).Within(0.0001f));
            track.Tick(0.5f, 0.5f, _finished);
            Assert.That(track.GetGain(2), Is.EqualTo(0f));
            track.Tick(0.25f, 0.25f, _finished);
            Assert.That(track.GetGain(2), Is.EqualTo(0f).Within(0.0001f));
            track.Tick(0.25f, 0.25f, _finished);
            Assert.That(track.GetGain(2), Is.EqualTo(0.7071f).Within(0.001f));
        }

        [Test]
        public void ZeroDuration_StopsPreviousImmediately()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            track.Start(2, "b", Fade(0f), _stop);
            Assert.That(_stop, Is.EqualTo(new[] { 1 }));
            Assert.That(track.GetGain(2), Is.EqualTo(1f));
            Assert.That(track.Entries.Count, Is.EqualTo(1));
        }

        [Test]
        public void MoreThanMaxTracks_StopsWeakestOldTrack()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            track.Start(2, "b", Fade(1f), _stop);
            track.Start(3, "c", Fade(1f), _stop);
            track.Start(4, "d", Fade(1f), _stop);
            Assert.That(_stop.Count, Is.EqualTo(1));
            Assert.That(_stop[0], Is.Not.EqualTo(4));
            Assert.That(track.Entries.Count, Is.EqualTo(ExclusiveTrack.MaxTracks));
            Assert.That(track.Current.VoiceId, Is.EqualTo(4));
        }

        [Test]
        public void FadeOutAll_FinishesEveryTrack()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            track.FadeOutAll(1f, FadeCurveType.EqualPower, _stop);
            Assert.That(track.Current, Is.Null);
            track.Tick(1f, 1f, _finished);
            Assert.That(_finished, Is.EqualTo(new[] { 1 }));
            Assert.That(track.Entries, Is.Empty);
        }

        [Test]
        public void Remove_ClearsCurrent()
        {
            var track = new ExclusiveTrack();
            track.Start(1, "a", Fade(0f), _stop);
            track.Remove(1);
            Assert.That(track.Current, Is.Null);
            Assert.That(track.ShouldStart("a", Fade(1f)), Is.True);
        }

        [TestCase(5f, 4f, 1f)]
        [TestCase(2f, 4f, 2f)]
        [TestCase(2f, 0f, 0f)]
        public void SyncedStartTime_WrapsIntoNewClip(float previous, float length, float expected)
        {
            Assert.That(ExclusiveTrack.SyncedStartTime(previous, length), Is.EqualTo(expected).Within(0.0001f));
        }
    }
}
