#if NUCLEUS_DISSONANCE
using System.Collections.Generic;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// Limits the size and rate of the Dissonance packets each client sends the server.
    /// </summary>
    /// <remarks>The rate is counted over one-second windows, per connection.</remarks>
    internal sealed class NucleusVoiceLimiter
    {
        /// <summary>
        /// The largest packet accepted, in bytes.
        /// </summary>
        /// <remarks>Dissonance writes every packet into a buffer of this size.</remarks>
        public const int MaximumPacketBytes = 1024;
        /// <summary>
        /// The value that leaves the packet rate unlimited.
        /// </summary>
        public const int UnsetLimit = 0;

        /// <summary>
        /// The current window of each connection, by connection id.
        /// </summary>
        private readonly Dictionary<uint, Window> _windows = new();

        /// <summary>
        /// Counts a packet and decides whether the server should read it.
        /// </summary>
        /// <param name="connectionId">The id of the connection that sent the packet.</param>
        /// <param name="packetBytes">The size of the packet in bytes.</param>
        /// <param name="maximumPacketsPerSecond">The most packets to accept in a second, or <see cref="UnsetLimit"/> for no limit.</param>
        /// <param name="nowSeconds">The current time in seconds.</param>
        /// <param name="isFirstRefusal">True when this is the first packet refused from the connection.</param>
        /// <returns>True when the packet is within the limits.</returns>
        public bool TryAccept(uint connectionId, int packetBytes, int maximumPacketsPerSecond, double nowSeconds, out bool isFirstRefusal)
        {
            if (!_windows.TryGetValue(connectionId, out Window window))
                window.StartSeconds = nowSeconds;

            if (nowSeconds - window.StartSeconds >= 1d)
            {
                window.StartSeconds = nowSeconds;
                window.PacketCount = 0;
            }

            bool isWithinRate = maximumPacketsPerSecond <= UnsetLimit || window.PacketCount < maximumPacketsPerSecond;
            bool isAccepted = isWithinRate && packetBytes <= MaximumPacketBytes;

            if (isAccepted)
                window.PacketCount++;

            isFirstRefusal = !isAccepted && !window.IsRefusalReported;
            window.IsRefusalReported |= !isAccepted;
            _windows[connectionId] = window;

            return isAccepted;
        }

        /// <summary>
        /// Forgets a connection that has left.
        /// </summary>
        /// <param name="connectionId">The id of the connection.</param>
        public void Remove(uint connectionId) => _windows.Remove(connectionId);

        /// <summary>
        /// The packets one connection has sent in its current window.
        /// </summary>
        private struct Window
        {
            /// <summary>
            /// When the window started, in seconds.
            /// </summary>
            public double StartSeconds;
            /// <summary>
            /// The packets received since the window started.
            /// </summary>
            public int PacketCount;
            /// <summary>
            /// True once a packet from this connection has been refused.
            /// </summary>
            public bool IsRefusalReported;
        }
    }
}
#endif
