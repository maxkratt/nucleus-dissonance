#if NUCLEUS_DISSONANCE
using Dissonance.Networking;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// Maps this peer's Nucleus roles to the Dissonance network mode to run.
    /// </summary>
    public static class NucleusVoiceRoles
    {
        /// <summary>
        /// Resolves the Dissonance network mode for the current Nucleus roles.
        /// </summary>
        /// <param name="isServerStarted">Whether this peer runs a Nucleus server.</param>
        /// <param name="isClientStarted">Whether this peer runs an authenticated Nucleus client.</param>
        /// <param name="isLocalClientConnecting">Whether this peer's own client link is up or coming up but not yet authenticated.</param>
        /// <returns>The mode to run, or <see langword="null"/> when the caller should wait for the local client to authenticate.</returns>
        /// <remarks>
        /// A server whose own client is still connecting is about to become a host, and starting as a dedicated server would mean restarting a moment later.
        /// </remarks>
        public static NetworkMode? Resolve(bool isServerStarted, bool isClientStarted, bool isLocalClientConnecting)
        {
            if (isServerStarted)
            {
                if (isClientStarted)
                    return NetworkMode.Host;

                if (isLocalClientConnecting)
                    return null;

                return NetworkMode.DedicatedServer;
            }

            if (isClientStarted)
                return NetworkMode.Client;

            return NetworkMode.None;
        }
    }
}
#endif
