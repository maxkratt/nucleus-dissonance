#if NUCLEUS_DISSONANCE
using System.Collections.Generic;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// The player name each connection joined the voice session with, kept by the server.
    /// </summary>
    /// <remarks>
    /// A name belongs to one connection at a time and moves to the last one that joined with it, as it does in Dissonance.
    /// A player who reconnects therefore gets their name back before the old connection has timed out.
    /// </remarks>
    internal sealed class NucleusVoiceNames
    {
        /// <summary>
        /// The player names, by connection id.
        /// </summary>
        private readonly Dictionary<uint, string> _names = new();

        /// <summary>
        /// Gives a name to a connection, taking it from any other connection that holds it.
        /// </summary>
        /// <param name="connectionId">The id of the connection.</param>
        /// <param name="playerName">The name it joined with.</param>
        public void Set(uint connectionId, string playerName)
        {
            uint? previousConnectionId = null;

            foreach (KeyValuePair<uint, string> entry in _names)
            {
                if (entry.Key != connectionId && entry.Value == playerName)
                    previousConnectionId = entry.Key;
            }

            if (previousConnectionId is not null)
                _names.Remove(previousConnectionId.Value);

            _names[connectionId] = playerName;
        }

        /// <summary>
        /// Gets the name a connection joined with.
        /// </summary>
        /// <param name="connectionId">The id of the connection.</param>
        /// <returns>The name, or <see langword="null"/> when the connection holds none.</returns>
        public string GetOrNull(uint connectionId) => _names.TryGetValue(connectionId, out string playerName) ? playerName : null;

        /// <summary>
        /// Forgets a connection that has left.
        /// </summary>
        /// <param name="connectionId">The id of the connection.</param>
        /// <returns>True when the connection held a name.</returns>
        public bool Remove(uint connectionId) => _names.Remove(connectionId);

        /// <summary>
        /// Forgets every name.
        /// </summary>
        public void Clear() => _names.Clear();
    }
}
#endif
