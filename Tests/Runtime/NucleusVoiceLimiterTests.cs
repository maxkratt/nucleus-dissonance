#if NUCLEUS_DISSONANCE
using NUnit.Framework;

namespace Nucleus.Integrations.DissonanceVoice.Tests
{
    /// <summary>
    /// Checks the size and rate limits on what a client sends.
    /// </summary>
    public class NucleusVoiceLimiterTests
    {
        /// <summary>
        /// Packets past the rate are refused, and only the first refusal is reported.
        /// </summary>
        [Test]
        public void PacketsPastRate_AreRefusedAndReportedOnce()
        {
            NucleusVoiceLimiter limiter = new();

            Assert.IsTrue(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 2, currentTime: 10d, out _));
            Assert.IsTrue(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 2, currentTime: 10.1d, out _));
            Assert.IsFalse(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 2, currentTime: 10.2d, out bool isFirstRefusal));
            Assert.IsTrue(isFirstRefusal);
            Assert.IsFalse(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 2, currentTime: 10.3d, out isFirstRefusal));
            Assert.IsFalse(isFirstRefusal);
        }

        /// <summary>
        /// A connection that was refused is accepted again in the next window.
        /// </summary>
        [Test]
        public void NextWindow_AcceptsAgain()
        {
            NucleusVoiceLimiter limiter = new();

            Assert.IsTrue(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 1, currentTime: 10d, out _));
            Assert.IsFalse(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 1, currentTime: 10.5d, out _));
            Assert.IsTrue(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 1, currentTime: 11d, out _));
        }

        /// <summary>
        /// One connection reaching its limit does not affect another.
        /// </summary>
        [Test]
        public void Connections_AreCountedApart()
        {
            NucleusVoiceLimiter limiter = new();

            Assert.IsTrue(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 1, currentTime: 10d, out _));
            Assert.IsFalse(limiter.TryAccept(connectionId: 1, packetBytes: 100, maximumPacketsPerSecond: 1, currentTime: 10d, out _));
            Assert.IsTrue(limiter.TryAccept(connectionId: 2, packetBytes: 100, maximumPacketsPerSecond: 1, currentTime: 10d, out _));
        }

        /// <summary>
        /// A packet larger than Dissonance can write is refused even with no rate limit.
        /// </summary>
        [Test]
        public void OversizedPacket_IsRefused()
        {
            NucleusVoiceLimiter limiter = new();

            Assert.IsTrue(limiter.TryAccept(connectionId: 1, NucleusVoiceLimiter.MaximumPacketBytes, NucleusVoiceLimiter.UnsetLimit, currentTime: 10d, out _));
            Assert.IsFalse(limiter.TryAccept(connectionId: 1, NucleusVoiceLimiter.MaximumPacketBytes + 1, NucleusVoiceLimiter.UnsetLimit, currentTime: 10d, out _));
        }
    }
}
#endif
