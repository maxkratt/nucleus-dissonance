#if NUCLEUS_DISSONANCE
using System;
using System.Collections.Generic;
using CodeBoost.Performance;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// The two in-process queues that carry packets between a host's own client and server.
    /// </summary>
    /// <remarks>
    /// Nucleus can deliver a host's message to itself inside the send call.
    /// The server would then receive in the middle of the client's update, and its reply could reach the client while it is still sending, which Dissonance does not expect.
    /// Queued packets wait for the receiving half's next read.
    /// Each one is copied into an array rented from <see cref="TrackedArrayPool{T0}"/>, because Dissonance reuses its send buffer as soon as the send returns.
    /// </remarks>
    internal sealed class NucleusVoiceLoopback
    {
        /// <summary>
        /// The packets the host's client half has sent and its server half has not yet read.
        /// </summary>
        private readonly Queue<ArraySegment<byte>> _clientToServerPackets = new();
        /// <summary>
        /// The packets the host's server half has sent and its client half has not yet read.
        /// </summary>
        private readonly Queue<ArraySegment<byte>> _serverToClientPackets = new();

        /// <summary>
        /// Queues a copy of a packet for the host's server half.
        /// </summary>
        /// <param name="packet">The packet to copy.</param>
        public void EnqueueToServer(ArraySegment<byte> packet) => Enqueue(_clientToServerPackets, packet);

        /// <summary>
        /// Queues a copy of a packet for the host's client half.
        /// </summary>
        /// <param name="packet">The packet to copy.</param>
        public void EnqueueToClient(ArraySegment<byte> packet) => Enqueue(_serverToClientPackets, packet);

        /// <summary>
        /// Takes the next packet queued for the host's server half.
        /// </summary>
        /// <param name="packet">The packet, which the caller returns through <see cref="Return"/> once it has read it.</param>
        /// <returns>True when a packet was waiting.</returns>
        public bool TryDequeueToServer(out ArraySegment<byte> packet) => _clientToServerPackets.TryDequeue(out packet);

        /// <summary>
        /// Takes the next packet queued for the host's client half.
        /// </summary>
        /// <param name="packet">The packet, which the caller returns through <see cref="Return"/> once it has read it.</param>
        /// <returns>True when a packet was waiting.</returns>
        public bool TryDequeueToClient(out ArraySegment<byte> packet) => _serverToClientPackets.TryDequeue(out packet);

        /// <summary>
        /// Drops every packet still queued for the host's server half.
        /// </summary>
        public void ClearToServer() => Clear(_clientToServerPackets);

        /// <summary>
        /// Drops every packet still queued for the host's client half.
        /// </summary>
        public void ClearToClient() => Clear(_serverToClientPackets);

        /// <summary>
        /// Returns a dequeued packet's array to the pool.
        /// </summary>
        /// <param name="packet">The packet a <c>TryDequeue</c> call produced.</param>
        public static void Return(ArraySegment<byte> packet) => TrackedArrayPool<byte>.Return(packet.Array, clearArray: false);

        /// <summary>
        /// Copies a packet into a rented array and queues it.
        /// </summary>
        /// <param name="queue">The queue to add to.</param>
        /// <param name="packet">The packet to copy.</param>
        private static void Enqueue(Queue<ArraySegment<byte>> queue, ArraySegment<byte> packet)
        {
            byte[] array = TrackedArrayPool<byte>.Rent(packet.Count);
            Buffer.BlockCopy(packet.Array, packet.Offset, array, 0, packet.Count);

            queue.Enqueue(new(array, 0, packet.Count));
        }

        /// <summary>
        /// Returns every queued array to the pool and empties the queue.
        /// </summary>
        /// <param name="queue">The queue to empty.</param>
        private static void Clear(Queue<ArraySegment<byte>> queue)
        {
            while (queue.TryDequeue(out ArraySegment<byte> packet))
                Return(packet);
        }
    }
}
#endif
