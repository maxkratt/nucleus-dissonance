#if NUCLEUS_DISSONANCE
using System.Collections.Generic;
using NUnit.Framework;

namespace Nucleus.Integrations.DissonanceVoice.Tests
{
    /// <summary>
    /// Checks that peers are compared by connection id alone.
    /// </summary>
    public class NucleusVoicePeerTests
    {
        /// <summary>
        /// Two peers with one id are equal and hash alike.
        /// </summary>
        [Test]
        public void SameConnectionId_IsEqualWithEqualHash()
        {
            NucleusVoicePeer firstPeer = new(connectionId: 7, connection: null);
            NucleusVoicePeer secondPeer = new(connectionId: 7, connection: null);

            Assert.IsTrue(firstPeer.Equals(secondPeer));
            Assert.IsTrue(firstPeer.Equals((object)secondPeer));
            Assert.AreEqual(firstPeer.GetHashCode(), secondPeer.GetHashCode());
        }

        /// <summary>
        /// Two peers with different ids are not equal.
        /// </summary>
        [Test]
        public void DifferentConnectionId_IsNotEqual()
        {
            NucleusVoicePeer firstPeer = new(connectionId: 7, connection: null);
            NucleusVoicePeer secondPeer = new(connectionId: 8, connection: null);

            Assert.IsFalse(firstPeer.Equals(secondPeer));
        }

        /// <summary>
        /// A peer is never equal to something that is not a peer.
        /// </summary>
        [Test]
        public void NonPeerObject_IsNotEqual()
        {
            NucleusVoicePeer nucleusVoicePeer = new(connectionId: 7, connection: null);

            Assert.IsFalse(nucleusVoicePeer.Equals((object)7u));
            Assert.IsFalse(nucleusVoicePeer.Equals(null));
        }

        /// <summary>
        /// An equal peer finds the same dictionary entry. Dissonance keys its clients this way.
        /// </summary>
        [Test]
        public void EqualPeer_FindsDictionaryEntry()
        {
            Dictionary<NucleusVoicePeer, string> names = new() { [new(connectionId: 7, connection: null)] = "first" };

            Assert.IsTrue(names.TryGetValue(new(connectionId: 7, connection: null), out string name));
            Assert.AreEqual("first", name);
        }
    }
}
#endif
