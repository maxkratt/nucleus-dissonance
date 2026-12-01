#if NUCLEUS_DISSONANCE
using Dissonance.Networking;
using NUnit.Framework;

namespace Nucleus.Integrations.DissonanceVoice.Tests
{
    /// <summary>
    /// Checks every row of the mapping from Nucleus roles to the Dissonance network mode.
    /// </summary>
    public class NucleusVoiceRolesTests
    {
        /// <summary>
        /// A server with its own client authenticated is a host, whatever the connecting flag says.
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public void Resolve_ServerAndClient_IsHost(bool isLocalClientConnecting) => Assert.AreEqual(NetworkMode.Host, NucleusVoiceRoles.Resolve(isServerStarted: true, isClientStarted: true, isLocalClientConnecting));

        /// <summary>
        /// A server whose own client is still connecting waits and does not start as dedicated.
        /// </summary>
        [Test]
        public void Resolve_ServerWithClientConnecting_Waits() => Assert.IsNull(NucleusVoiceRoles.Resolve(isServerStarted: true, isClientStarted: false, isLocalClientConnecting: true));

        /// <summary>
        /// A server with no client is dedicated.
        /// </summary>
        [Test]
        public void Resolve_ServerOnly_IsDedicatedServer() => Assert.AreEqual(NetworkMode.DedicatedServer, NucleusVoiceRoles.Resolve(isServerStarted: true, isClientStarted: false, isLocalClientConnecting: false));

        /// <summary>
        /// A client with no server is a client, whatever the connecting flag says.
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public void Resolve_ClientOnly_IsClient(bool isLocalClientConnecting) => Assert.AreEqual(NetworkMode.Client, NucleusVoiceRoles.Resolve(isServerStarted: false, isClientStarted: true, isLocalClientConnecting));

        /// <summary>
        /// A peer with no role runs no Dissonance session, including while its client is still connecting.
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public void Resolve_NoRole_IsNone(bool isLocalClientConnecting) => Assert.AreEqual(NetworkMode.None, NucleusVoiceRoles.Resolve(isServerStarted: false, isClientStarted: false, isLocalClientConnecting));
    }
}
#endif
