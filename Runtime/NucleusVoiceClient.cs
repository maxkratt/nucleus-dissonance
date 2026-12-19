#if NUCLEUS_DISSONANCE
using System;
using Dissonance.Networking;
using Nucleus.Transports;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// The Dissonance client half, which sends its packets to the Nucleus server.
    /// </summary>
    /// <remarks>
    /// Nucleus clients have no links to each other, so the peer-to-peer sends are left to Dissonance, which relays them through the server.
    /// </remarks>
    public sealed class NucleusVoiceClient : BaseClient<NucleusVoiceServer, NucleusVoiceClient, NucleusVoicePeer>
    {
        /// <summary>
        /// The comms network which owns this client and carries its packets.
        /// </summary>
        private readonly NucleusCommsNetwork _network;

        /// <summary>
        /// Creates a client for a comms network.
        /// </summary>
        /// <param name="nucleusCommsNetwork">The comms network which owns this client.</param>
        internal NucleusVoiceClient(NucleusCommsNetwork nucleusCommsNetwork) : base(nucleusCommsNetwork)
        {
            _network = nucleusCommsNetwork;
        }

        /// <inheritdoc/>
        /// <remarks>The Nucleus link is already authenticated before this client exists, so the voice session starts at once.</remarks>
        public override void Connect() => Connected();

        /// <inheritdoc/>
        /// <remarks>Also drops the packets the host's server half sent that this client never read.</remarks>
        public override void Disconnect()
        {
            base.Disconnect();

            _network.Loopback.ClearToClient();
        }

        /// <inheritdoc/>
        /// <remarks>
        /// This reads only what the host's own server queued.
        /// Packets from the network arrive through <see cref="NucleusCommsNetwork"/>'s message handler.
        /// </remarks>
        protected override void ReadMessages()
        {
            NucleusVoiceLoopback loopback = _network.Loopback;

            while (loopback.TryDequeueToClient(out ArraySegment<byte> packet))
            {
                try
                {
                    NetworkReceivedPacket(packet);
                }
                finally
                {
                    NucleusVoiceLoopback.Return(packet);
                }
            }
        }

        /// <inheritdoc/>
        protected override void SendReliable(ArraySegment<byte> packet) => _network.SendToServer(Channel.Reliable, packet);

        /// <inheritdoc/>
        protected override void SendUnreliable(ArraySegment<byte> packet) => _network.SendToServer(Channel.Unreliable, packet);
    }
}
#endif
