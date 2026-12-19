#if NUCLEUS_DISSONANCE
using System;
using Nucleus.Connections;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// Identifies a client to the Dissonance server by its Nucleus connection id.
    /// </summary>
    /// <remarks>
    /// A <see cref="Nucleus.Connections.Connection"/> is pooled and reused once its link ends, so peers are compared by <see cref="ConnectionId"/> and never by reference.
    /// The connection is kept only to send to.
    /// </remarks>
    public readonly struct NucleusVoicePeer : IEquatable<NucleusVoicePeer>
    {
        /// <summary>
        /// The server-side connection of the client, which is ignored when peers are compared.
        /// </summary>
        public readonly Connection Connection;
        /// <summary>
        /// The id of the client's connection, which identifies the peer.
        /// </summary>
        public readonly uint ConnectionId;

        /// <summary>
        /// Creates a peer for a client connection.
        /// </summary>
        /// <param name="connection">The connection of the client.</param>
        public NucleusVoicePeer(Connection connection)
        {
            Connection = connection;
            ConnectionId = connection.Id;
        }

        /// <summary>
        /// Creates a peer from a connection id.
        /// </summary>
        /// <param name="connectionId">The id of the client's connection.</param>
        /// <param name="connection">The connection of the client, or <see langword="null"/> when nothing is sent to it.</param>
        internal NucleusVoicePeer(uint connectionId, Connection connection)
        {
            Connection = connection;
            ConnectionId = connectionId;
        }

        /// <inheritdoc/>
        public bool Equals(NucleusVoicePeer other) => ConnectionId == other.ConnectionId;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is NucleusVoicePeer other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => ConnectionId.GetHashCode();

        /// <inheritdoc/>
        /// <remarks>Dissonance writes this into its logs.</remarks>
        public override string ToString() => $"Nucleus connection [{ConnectionId}]";
    }
}
#endif
