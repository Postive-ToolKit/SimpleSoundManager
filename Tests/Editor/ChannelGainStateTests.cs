using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class ChannelGainStateTests
    {
        [Test]
        public void Default_GainIsOne()
        {
            Assert.That(new ChannelGainState().Gain, Is.EqualTo(1f));
        }

        [Test]
        public void UserVolume_IsClampedAndApplied()
        {
            var state = new ChannelGainState();
            state.SetUserVolume(1.5f);
            Assert.That(state.UserVolume, Is.EqualTo(1f));
            state.SetUserVolume(0.5f);
            Assert.That(state.Gain, Is.EqualTo(0.5f));
        }

        [Test]
        public void UserMute_Instant_SilencesChannel()
        {
            var state = new ChannelGainState();
            state.SetUserMuted(true, 0f);
            Assert.That(state.Gain, Is.EqualTo(0f));
            Assert.That(state.IsMuted, Is.True);
        }

        [Test]
        public void UserMute_WithFade_Interpolates()
        {
            var state = new ChannelGainState();
            state.SetUserMuted(true, 0.2f);
            state.Tick(0.1f);
            Assert.That(state.MuteGain, Is.EqualTo(0.5f).Within(0.0001f));
        }

        [Test]
        public void SystemMute_IsIndependentFromUserMute()
        {
            var state = new ChannelGainState();
            state.PushSystemMute(0f);
            state.SetUserMuted(false, 0f);
            Assert.That(state.IsMuted, Is.True);
            state.PopSystemMute(0f);
            Assert.That(state.IsMuted, Is.False);
            Assert.That(state.Gain, Is.EqualTo(1f));
        }

        [Test]
        public void SystemMute_ReleaseKeepsUserMute()
        {
            var state = new ChannelGainState();
            state.SetUserMuted(true, 0f);
            state.PushSystemMute(0f);
            state.PopSystemMute(0f);
            Assert.That(state.IsMuted, Is.True);
        }

        [Test]
        public void PopSystemMute_WhenNotMuted_IsNoOp()
        {
            var state = new ChannelGainState();
            state.PopSystemMute(0f);
            Assert.That(state.SystemMuted, Is.False);
            Assert.That(state.Gain, Is.EqualTo(1f));
        }

        [Test]
        public void SuppressTarget_FadesToTarget()
        {
            var state = new ChannelGainState();
            state.SetSuppressTarget(0.35f, 0.25f, FadeCurveType.Linear, null);
            state.Tick(0.25f);
            Assert.That(state.Gain, Is.EqualTo(0.35f).Within(0.0001f));
        }

        [TestCase(1f, 0f)]
        [TestCase(0f, -80f)]
        [TestCase(0.5f, -6.0206f)]
        public void ToDecibels_ConvertsGain(float gain, float expected)
        {
            Assert.That(ChannelGainState.ToDecibels(gain), Is.EqualTo(expected).Within(0.001f));
        }
    }
}
