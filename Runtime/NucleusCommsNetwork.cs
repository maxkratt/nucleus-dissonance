#if NUCLEUS_DISSONANCE
using System;
using System.Collections.Generic;
using CodeBoost.Performance;
using Dissonance;
using Dissonance.Networking;
using Nucleus.Connections;
using Nucleus.Integrations.Unity;
using Nucleus.Integrations.Unity.Managers.Core;
using Nucleus.Managers.Client;
using Nucleus.Managers.Core;
using Nucleus.Managers.Messages;
using Nucleus.Managers.Server;
using Nucleus.Managers.Transports;
using Nucleus.Transports;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// Runs Dissonance in the mode that matches this peer's Nucleus roles, and carries its packets as Nucleus messages.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Add it beside <see cref="DissonanceComms"/>, which finds it as its network.
    /// The mode is updated on <see cref="TransportManager.ConnectionLocalStateChanged"/> and <see cref="ClientManager.LocalClientAuthenticated"/>, and departing clients are reported to Dissonance on <see cref="ServerManager.ClientDisconnecting"/>.
    /// </para>
    /// <para>
    /// Packets are sent as a <see cref="DissonanceVoiceMessage"/>, because an RPC reaches only the observers of one object and counts against the RPC flood cap.
    /// Dissonance's reliable sends use <see cref="Channel.Reliable"/> and its unreliable sends, which carry voice, use <see cref="Channel.Unreliable"/>.
    /// </para>
    /// </remarks>
    [RequireComponent(typeof(DissonanceComms))]
    public sealed class NucleusCommsNetwork : BaseCommsNetwork<NucleusVoiceServer, NucleusVoiceClient, NucleusVoicePeer, Unit, Unit>
    {
        /// <summary>
        /// The Dissonance comms component beside this network.
        /// </summary>
        public DissonanceComms Comms { get; private set; }
        /// <summary>
        /// The most Dissonance packets the server accepts from one client in a second, or <see cref="NucleusVoiceLimiter.UnsetLimit"/> for no limit. Packets past it are dropped.
        /// </summary>
        /// <remarks>Dissonance sends at most 100 voice packets a second, at its smallest frame size.</remarks>
        public int MaximumPacketsPerSecond
        {
            get => _maximumPacketsPerSecond;
            set => _maximumPacketsPerSecond = value;
        }

        /// <summary>
        /// Raised on the server when a connection's player name is set or removed.
        /// </summary>
        internal event PlayerNamesChangedHandler PlayerNamesChanged;
        /// <summary>
        /// The handler for <see cref="PlayerNamesChanged"/>.
        /// </summary>
        internal delegate void PlayerNamesChangedHandler();

        /// <summary>
        /// The queues between a host's own client and server.
        /// </summary>
        internal NucleusVoiceLoopback Loopback { get; } = new();

        /// <summary>
        /// The CoreManager of the session this network follows.
        /// </summary>
        private CoreManager _coreManager;
        /// <summary>
        /// The client manager, which reports when this peer's own client has authenticated.
        /// </summary>
        private ClientManager _clientManager;
        /// <summary>
        /// The server manager, which reports departing clients.
        /// </summary>
        private ServerManager _serverManager;
        /// <summary>
        /// The message manager which delivers <see cref="DissonanceVoiceMessage"/>.
        /// </summary>
        private MessageManager _messageManager;
        /// <summary>
        /// The transport manager which reports this peer's roles and holds its connections.
        /// </summary>
        private TransportManager _transportManager;
        /// <summary>
        /// The mode last handed to Dissonance, so a role change that resolves to the same mode does not restart the session.
        /// </summary>
        private NetworkMode _requestedMode = NetworkMode.None;
        /// <summary>
        /// The connection id of this peer's own client, or <see cref="Connection.UnsetId"/> when it has none.
        /// </summary>
        /// <remarks>On a host, packets for this id go through the loopback.</remarks>
        private uint _localClientConnectionId = Connection.UnsetId;
        /// <summary>
        /// The limits on what each client sends this server.
        /// </summary>
        private readonly NucleusVoiceLimiter _limiter = new();
        /// <summary>
        /// The player names of the clients in this server's voice session.
        /// </summary>
        private readonly NucleusVoiceNames _playerNames = new();

        /// <summary>
        /// The most Dissonance packets the server accepts from one client in a second, or <see cref="NucleusVoiceLimiter.UnsetLimit"/> for no limit.
        /// </summary>
        [SerializeField]
        [Tooltip("The most voice packets the server accepts from one client in a second. Packets past it are dropped. 0 sets no limit.")]
        private int _maximumPacketsPerSecond = 200;

        /// <summary>
        /// The comms networks alive in this process, by the CoreManager each follows.
        /// </summary>
        /// <remarks>
        /// Static because a <see cref="NucleusDissonancePlayer"/> has no reference to its session's network, only to the CoreManager they share.
        /// The CoreManager key keeps two sessions in one process apart.
        /// <see cref="ResetNetworks"/> clears it at the start of every play session.
        /// </remarks>
        private static readonly Dictionary<CoreManager, NucleusCommsNetwork> Networks = new();

        /// <summary>
        /// Finds the comms network that follows a session.
        /// </summary>
        /// <param name="coreManager">The CoreManager of the session.</param>
        /// <param name="nucleusCommsNetwork">The comms network of that session when found.</param>
        /// <returns>True when a comms network follows the session.</returns>
        public static bool TryGet(CoreManager coreManager, out NucleusCommsNetwork nucleusCommsNetwork) => Networks.TryGetValue(coreManager, out nucleusCommsNetwork);

        /// <summary>
        /// Sends a packet from this peer's client half to the server.
        /// </summary>
        /// <param name="channel">The channel to send on.</param>
        /// <param name="packet">The packet, which is only valid until this call returns.</param>
        /// <remarks>A host queues it for its own server half. A client with no server link drops it, and Dissonance's handshake resends.</remarks>
        internal void SendToServer(Channel channel, ArraySegment<byte> packet)
        {
            if (Mode is NetworkMode.Host)
            {
                Loopback.EnqueueToServer(packet);

                return;
            }

            if (_transportManager.TryGetServerConnection(out Connection serverConnection))
                Send(serverConnection, channel, packet);
        }

        /// <summary>
        /// Sends a packet from this peer's server half to one client.
        /// </summary>
        /// <param name="nucleusVoicePeer">The client to send to.</param>
        /// <param name="channel">The channel to send on.</param>
        /// <param name="packet">The packet, which is only valid until this call returns.</param>
        /// <remarks>
        /// A host's own client is reached through the loopback.
        /// Connections are pooled, so a packet for any other peer is dropped unless its connection is usable and still has the peer's id.
        /// </remarks>
        internal void SendToPeer(NucleusVoicePeer nucleusVoicePeer, Channel channel, ArraySegment<byte> packet)
        {
            if (Mode is NetworkMode.Host && nucleusVoicePeer.ConnectionId == _localClientConnectionId)
            {
                Loopback.EnqueueToClient(packet);

                return;
            }

            if (nucleusVoicePeer.Connection is not { IsUsable: true } connection || connection.Id != nucleusVoicePeer.ConnectionId)
                return;

            Send(connection, channel, packet);
        }

        /// <summary>
        /// Gets the peer of this process's own client, which a host's server names as the sender of loopback packets.
        /// </summary>
        /// <param name="hostPeer">The host's own peer when found.</param>
        /// <returns>True when this peer has a client whose id the server has assigned.</returns>
        internal bool TryGetHostPeer(out NucleusVoicePeer hostPeer)
        {
            if (_transportManager.TryGetLocalClientConnection(out Connection localClientConnection) && localClientConnection.Id is not Connection.UnsetId)
            {
                hostPeer = new(localClientConnection);

                return true;
            }

            hostPeer = default;

            return false;
        }

        /// <summary>
        /// Gets the name a client joined this server's voice session with.
        /// </summary>
        /// <param name="connectionId">The id of the client's connection.</param>
        /// <returns>The name, or <see langword="null"/> when the client has not joined.</returns>
        internal string GetPlayerNameOrNull(uint connectionId) => _playerNames.GetOrNull(connectionId);

        /// <summary>
        /// Records the name a client joined this server's voice session with.
        /// </summary>
        /// <param name="connectionId">The id of the client's connection.</param>
        /// <param name="playerName">The name the client joined with.</param>
        internal void SetPlayerName(uint connectionId, string playerName)
        {
            _playerNames.Set(connectionId, playerName);

            PlayerNamesChanged?.Invoke();
        }

        /// <summary>
        /// Forgets every player name, as the voice session they belong to has stopped.
        /// </summary>
        internal void ClearPlayerNames()
        {
            _playerNames.Clear();

            PlayerNamesChanged?.Invoke();
        }

        /// <inheritdoc/>
        protected override NucleusVoiceServer CreateServer(Unit connectionParameters) => new(this);

        /// <inheritdoc/>
        protected override NucleusVoiceClient CreateClient(Unit connectionParameters) => new(this);

        /// <inheritdoc/>
        /// <remarks>Adopts a Nucleus session that was already running when Dissonance started.</remarks>
        protected override void Initialize() => ApplyRoles(authenticatedConnection: null);

        /// <inheritdoc/>
        /// <remarks>The base class stops the session here, so the requested mode is cleared to let the next enable start it again.</remarks>
        protected override void OnDisable()
        {
            base.OnDisable();

            _requestedMode = NetworkMode.None;
        }

        /// <summary>
        /// Finds the session, subscribes to its events and registers this network for players to find.
        /// </summary>
        /// <remarks>
        /// A UnityCoreManager sets <see cref="NucleusUnity.CoreManager"/> as it wakes, before ordinary components, so a <see langword="null"/> here means the scene has none.
        /// </remarks>
        private void Awake()
        {
            Comms = GetComponent<DissonanceComms>();

            _coreManager = NucleusUnity.CoreManager;

            if (_coreManager is null)
            {
                Debug.LogError($"[{nameof(NucleusCommsNetwork)}] found no CoreManager; the scene needs a [{nameof(UnityCoreManager)}].");
                enabled = false;

                return;
            }

            _transportManager = _coreManager.TransportManager;
            _clientManager = _coreManager.ClientManager;
            _serverManager = _coreManager.ServerManager;
            _messageManager = _coreManager.MessageManager;

            _transportManager.ConnectionLocalStateChanged += OnConnectionLocalStateChanged;
            _clientManager.LocalClientAuthenticated += OnLocalClientAuthenticated;
            _serverManager.ClientDisconnecting += OnClientDisconnecting;
            _messageManager.RegisterMessageHandler<DissonanceVoiceMessage>(OnVoiceMessage);

            Networks[_coreManager] = this;
        }

        /// <summary>
        /// Adopts the roles this peer holds as the component is enabled.
        /// </summary>
        private void OnEnable() => ApplyRoles(authenticatedConnection: null);

        /// <summary>
        /// Removes the registry entry and the subscriptions made in <see cref="Awake"/>.
        /// </summary>
        /// <remarks>There is nothing to remove when <see cref="Awake"/> found no CoreManager.</remarks>
        private void OnDestroy()
        {
            if (_coreManager is null)
                return;

            _transportManager.ConnectionLocalStateChanged -= OnConnectionLocalStateChanged;
            _clientManager.LocalClientAuthenticated -= OnLocalClientAuthenticated;
            _serverManager.ClientDisconnecting -= OnClientDisconnecting;
            _messageManager.UnregisterMessageHandler<DissonanceVoiceMessage>(OnVoiceMessage);

            if (Networks.TryGetValue(_coreManager, out NucleusCommsNetwork registeredNucleusCommsNetwork) && registeredNucleusCommsNetwork == this)
                Networks.Remove(_coreManager);
        }

        /// <summary>
        /// Re-reads the roles after one of this peer's links changed state.
        /// </summary>
        /// <param name="connectionStateChange">The change. It is not used; the roles are read from the transport manager.</param>
        private void OnConnectionLocalStateChanged(ConnectionStateChange connectionStateChange) => ApplyRoles(authenticatedConnection: null);

        /// <summary>
        /// Re-reads the roles now this peer's own client is usable.
        /// </summary>
        /// <param name="localClientConnection">This peer's own client connection, now carrying its server-assigned id.</param>
        /// <remarks>The connection is passed on because <see cref="TransportManager.IsClientStarted"/> may not be updated yet.</remarks>
        private void OnLocalClientAuthenticated(Connection localClientConnection) => ApplyRoles(localClientConnection);

        /// <summary>
        /// Tells Dissonance a client is leaving while its connection is still valid, and forgets what was kept for it.
        /// </summary>
        /// <param name="connection">The departing client.</param>
        private void OnClientDisconnecting(Connection connection)
        {
            Server?.NotifyClientDisconnected(new(connection));

            _limiter.Remove(connection.Id);

            if (_playerNames.Remove(connection.Id))
                PlayerNamesChanged?.Invoke();
        }

        /// <summary>
        /// Hands a received Dissonance packet to the half it is addressed to.
        /// </summary>
        /// <param name="messageContext">Where the message came from.</param>
        /// <param name="message">The message carrying the packet.</param>
        /// <remarks>
        /// A packet that arrives before the matching half exists is dropped, and Dissonance's handshake resends. A remote peer can send an empty packet, which is ignored.
        /// Dissonance copies what it keeps, so the rented array is returned to the pool here, even when parsing a malformed packet throws.
        /// </remarks>
        private void OnVoiceMessage(in MessageContext messageContext, DissonanceVoiceMessage message)
        {
            ArraySegment<byte> packet = message.Packet;

            if (packet.Array is null)
                return;

            try
            {
                if (packet.Count == 0)
                    return;

                if (messageContext.IsSenderServer)
                    Client?.NetworkReceivedPacket(packet);
                else if (Server is not null && IsWithinLimits(messageContext.SenderConnection, packet.Count))
                    Server.NetworkReceivedPacket(new(messageContext.SenderConnection), packet);
            }
            finally
            {
                if (messageContext.IsDeserialized)
                    TrackedArrayPool<byte>.Return(packet.Array, clearArray: false);
            }
        }

        /// <summary>
        /// Counts a client's packet against its limits, and logs the first one refused.
        /// </summary>
        /// <param name="connection">The client that sent the packet.</param>
        /// <param name="packetBytes">The size of the packet in bytes.</param>
        /// <returns>True when the packet is within the limits.</returns>
        private bool IsWithinLimits(Connection connection, int packetBytes)
        {
            if (_limiter.TryAccept(connection.Id, packetBytes, _maximumPacketsPerSecond, Time.realtimeSinceStartupAsDouble, out bool isFirstRefusal))
                return true;

            if (isFirstRefusal)
                Debug.LogWarning($"[{nameof(NucleusCommsNetwork)}] dropped a voice packet of [{packetBytes}] bytes from connection [{connection.Id}]. The limits are [{NucleusVoiceLimiter.MaximumPacketBytes}] bytes and [{_maximumPacketsPerSecond}] packets a second. Later drops from this connection are not logged.");

            return false;
        }

        /// <summary>
        /// Resolves the Dissonance mode for the roles this peer holds and starts it when it differs from the one running.
        /// </summary>
        /// <param name="authenticatedConnection">This peer's own client connection when the caller is its authentication, otherwise <see langword="null"/>.</param>
        /// <remarks>
        /// The run and stop calls only queue a change, which Dissonance applies on its next update.
        /// When <see cref="NucleusVoiceRoles.Resolve"/> returns <see langword="null"/>, the running mode is left alone until the local client authenticates and this is called again.
        /// </remarks>
        private void ApplyRoles(Connection authenticatedConnection)
        {
            if (!isActiveAndEnabled)
                return;

            bool isServerStarted = _transportManager.IsServerStarted;
            bool isClientStarted = authenticatedConnection is not null || _transportManager.IsClientStarted;
            Connection localClientConnection = authenticatedConnection;

            if (isClientStarted && localClientConnection is null)
                _transportManager.TryGetLocalClientConnection(out localClientConnection);

            _localClientConnectionId = isClientStarted && localClientConnection is not null ? localClientConnection.Id : Connection.UnsetId;

            bool isLocalClientConnecting = !isClientStarted && _transportManager.TryGetLocalClientConnection(out Connection pendingConnection) && pendingConnection.LocalState is LocalConnectionState.Connecting or LocalConnectionState.Connected;
            NetworkMode? resolvedMode = NucleusVoiceRoles.Resolve(isServerStarted, isClientStarted, isLocalClientConnecting);

            /* A host's own client can drop and reconnect while its server keeps running, which leaves the Dissonance client bound to the old connection.
             * Clearing the requested mode restarts the host session once the client authenticates. */
            if (resolvedMode is null && _requestedMode is NetworkMode.Host)
                _requestedMode = NetworkMode.None;

            if (resolvedMode is null || resolvedMode == _requestedMode)
                return;

            _requestedMode = resolvedMode.Value;

            switch (_requestedMode)
            {
                case NetworkMode.Host:
                    RunAsHost(serverParameters: default, clientParameters: default);
                    break;
                case NetworkMode.DedicatedServer:
                    RunAsDedicatedServer(serverParameters: default);
                    break;
                case NetworkMode.Client:
                    RunAsClient(clientParameters: default);
                    break;
                default:
                    Stop();
                    break;
            }
        }

        /// <summary>
        /// Writes a packet to a connection as a <see cref="DissonanceVoiceMessage"/>.
        /// </summary>
        /// <param name="connection">The connection to send to.</param>
        /// <param name="channel">The channel to send on.</param>
        /// <param name="packet">The packet. The message points at it without copying it.</param>
        /// <remarks>
        /// Dissonance reuses its send buffer as soon as the send returns.
        /// That is safe because <see cref="Connection.SendMessage{T0}"/> writes the message into the connection's outbound packet before it returns.
        /// </remarks>
        private static void Send(Connection connection, Channel channel, ArraySegment<byte> packet) => connection.SendMessage(channel, new DissonanceVoiceMessage { Packet = packet });

        /// <summary>
        /// Empties the registry at the start of every play session, before any network registers.
        /// </summary>
        /// <remarks>With domain reload disabled, the registry would otherwise keep destroyed networks from the previous session.</remarks>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetNetworks() => Networks.Clear();
    }
}
#endif
