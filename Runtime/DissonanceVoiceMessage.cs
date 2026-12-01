#if NUCLEUS_DISSONANCE
using System;
using Nucleus.Managers.Messages;
using Nucleus.Serializers;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// A Dissonance packet, voice or control, sent between a client and the server.
    /// </summary>
    [NetworkType]
    public struct DissonanceVoiceMessage : IMessage
    {
        /// <summary>
        /// The packet as Dissonance wrote it.
        /// </summary>
        /// <remarks>
        /// The sender points it into Dissonance's own send buffer. The receiver reads it into an array rented from <c>TrackedArrayPool</c>,
        /// which <see cref="NucleusCommsNetwork"/> returns once Dissonance has processed the packet.
        /// </remarks>
        public ArraySegment<byte> Packet;
    }
}
#endif
