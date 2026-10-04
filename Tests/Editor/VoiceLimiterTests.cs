using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class VoiceLimiterTests
    {
        [Test]
        public void Cooldown_BlocksWithinWindowOnly()
        {
            var limiter = new VoiceLimiter();
            limiter.Register("hit", 1, 0, 10f);
            Assert.That(limiter.IsCoolingDown("hit", 0.05f, 10.04f), Is.True);
            Assert.That(limiter.IsCoolingDown("hit", 0.05f, 10.05f), Is.False);
            Assert.That(limiter.IsCoolingDown("hit", 0f, 10f), Is.False);
            Assert.That(limiter.IsCoolingDown("other", 1f, 10f), Is.False);
        }

        [Test]
        public void Register_PastMax_ReturnsOldest()
        {
            var limiter = new VoiceLimiter();
            Assert.That(limiter.Register("hit", 1, 2, 0f), Is.EqualTo(-1));
            Assert.That(limiter.Register("hit", 2, 2, 0f), Is.EqualTo(-1));
            Assert.That(limiter.Register("hit", 3, 2, 0f), Is.EqualTo(1));
            Assert.That(limiter.Count("hit"), Is.EqualTo(2));
        }

        [Test]
        public void ZeroMax_IsUnlimited()
        {
            var limiter = new VoiceLimiter();
            for (var i = 0; i < 50; i++) Assert.That(limiter.Register("ui", i, 0, 0f), Is.EqualTo(-1));
            Assert.That(limiter.Count("ui"), Is.EqualTo(50));
        }

        [Test]
        public void Unregister_FreesSlot()
        {
            var limiter = new VoiceLimiter();
            limiter.Register("hit", 1, 1, 0f);
            limiter.Unregister("hit", 1);
            Assert.That(limiter.Register("hit", 2, 1, 0f), Is.EqualTo(-1));
        }
    }
}
