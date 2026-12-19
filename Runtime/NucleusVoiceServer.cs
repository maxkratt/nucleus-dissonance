#if NUCLEUS_DISSONANCE
using System;
using Dissonance.Networking;
using Nucleus.Transports;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// The Dissonance server half, which routes packets over the Nucleus connections of its clients.
    /// </summary>
    public sealed class NucleusVoiceServer : BaseServer<NucleusVoiceServer, NucleusVoiceClient, NucleusVoicePeer>
    {
        /// <summary>
        /// The comms network which owns this server and carries its packets.
        /// </summary>
        private readonly NucleusCommsNetwork _network;

        /// <summary>
        /// Creates a server for a comms network.
        /// </summary>
        /// <param name="nucleusCommsNetwork">The comms network which owns this server.</param>
        internal NucleusVoiceServer(NucleusCommsNetwork nucleusCommsNetwork)
        {
            _network = nucleusCommsNetwork;
        }

        /// <inheritdoc/>
        /// <remarks>Also drops the packets the host's client half sent that this server never read, and the player names.</remarks>
        public override void Disconnect()
        {
            base.Disconnect();

            _network.Loopback.ClearToServer();
            _network.ClearPlayerNames();
        }

        /// <summary>
        /// Tells Dissonance a client has left, so it drops the player.
        /// </summary>
        /// <param name="nucleusVoicePeer">The client which left.</param>
        internal void NotifyClientDisconnected(NucleusVoicePeer nucleusVoicePeer) => ClientDisconnected(nucleusVoicePeer);

        /// <inheritdoc/>
        /// <remarks>
        /// This reads only what the host's own client queued.
        /// Packets from the network arrive through <see cref="NucleusCommsNetwork"/>'s message handler.
        /// </remarks>
        protected override void ReadMessages()
        {
            NucleusVoiceLoopback loopback = _network.Loopback;
            bool isHostPeerKnown = _network.TryGetHostPeer(out NucleusVoicePeer hostPeer);

            while (loopback.TryDequeueToServer(out ArraySegment<byte> packet))
            {
                try
                {
                    if (isHostPeerKnown)
                        NetworkReceivedPacket(hostPeer, packet);
                }
                finally
                {
                    NucleusVoiceLoopback.Return(packet);
                }
            }
        }

        /// <inheritdoc/>
        /// <remarks>The connection is the one the packet arrived on. The name is the client's own claim, which Dissonance does not check.</remarks>
        protected override void AddClient(ClientInfo<NucleusVoicePeer> client)
        {
            base.AddClient(client);

            _network.SetPlayerName(client.Connection.ConnectionId, client.PlayerName);
        }

        /// <inheritdoc/>
        protected override void SendReliable(NucleusVoicePeer connection, ArraySegment<byte> packet) => _network.SendToPeer(connection, Channel.Reliable, packet);

        /// <inheritdoc/>
        protected override void SendUnreliable(NucleusVoicePeer connection, ArraySegment<byte> packet) => _network.SendToPeer(connection, Channel.Unreliable, packet);
    }
}
#endif
