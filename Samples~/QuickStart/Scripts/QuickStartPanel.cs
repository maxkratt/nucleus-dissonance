#if NUCLEUS_DISSONANCE
using Dissonance;
using Dissonance.Networking;
using Nucleus.Connections;
using Nucleus.Integrations.Unity;
using Nucleus.Integrations.Unity.Managers.Transports;
using Nucleus.Integrations.Unity.Transports;
using Nucleus.Managers.Transports;
using Nucleus.Transports;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice.Samples.QuickStart
{
    /// <summary>
    /// The Quick Start panel. It hosts, runs a server, joins an address, leaves and mutes, and lists the players in the voice session.
    /// </summary>
    /// <remarks>
    /// <see cref="NucleusCommsNetwork"/> sets the Dissonance mode, and the panel only shows it.
    /// The roles and the mode update on <see cref="TransportManager.ConnectionLocalStateChanged"/> and <see cref="NucleusCommsNetwork.ModeChanged"/>.
    /// The connection status and the player list are read each time the panel is drawn.
    /// </remarks>
    [DisallowMultipleComponent]
    [HelpURL("https://github.com/maxkratt/nucleus-dissonance/blob/master/Samples~/QuickStart/README.md")]
    public class QuickStartPanel : MonoBehaviour
    {
        /// <summary>
        /// The transport manager the panel starts and stops.
        /// </summary>
        [SerializeField]
        [Tooltip("The scene's Unity Transport Manager.")]
        private UnityTransportManager _unityTransportManager;
        /// <summary>
        /// The Synapse transport, whose port a start applies.
        /// </summary>
        [SerializeField]
        [Tooltip("The scene's Synapse Transport.")]
        private SynapseTransport _synapseTransport;
        /// <summary>
        /// The Dissonance network of this scene's session.
        /// </summary>
        [SerializeField]
        [Tooltip("The scene's Nucleus Comms Network, beside the Dissonance Comms.")]
        private NucleusCommsNetwork _nucleusCommsNetwork;
        /// <summary>
        /// The trigger whose voice the mute toggle silences.
        /// </summary>
        [SerializeField]
        [Tooltip("The scene's Voice Broadcast Trigger, muted and unmuted by the panel.")]
        private VoiceBroadcastTrigger _voiceBroadcastTrigger;

        /// <summary>
        /// The address as typed into the panel.
        /// </summary>
        private string _addressText = DefaultAddress;
        /// <summary>
        /// The port as typed into the panel.
        /// </summary>
        private string _portText;
        /// <summary>
        /// The line under the title saying what the session is doing.
        /// </summary>
        private string _statusText = StartStatusText;
        /// <summary>
        /// The Nucleus roles this peer holds, as shown.
        /// </summary>
        private string _rolesText = NoRolesText;
        /// <summary>
        /// The Dissonance mode, as shown.
        /// </summary>
        private string _modeText = NetworkMode.None.ToString();
        /// <summary>
        /// The bound transport manager, which reports this peer's connections starting and stopping.
        /// </summary>
        private TransportManager _transportManager;
        /// <summary>
        /// The comms of the session, whose players are listed.
        /// </summary>
        private DissonanceComms _comms;
        /// <summary>
        /// Whether this peer has started or joined since it last left, which swaps the start buttons for Leave.
        /// </summary>
        private bool _isStarted;
        /// <summary>
        /// Whether this peer runs a server, as a host or alone.
        /// </summary>
        private bool _isServer;
        /// <summary>
        /// Whether this peer's client has connected since it joined, which picks the message shown when it disconnects.
        /// </summary>
        private bool _isConnected;

        /// <summary>
        /// The address a join starts with, which reaches a server in the same machine.
        /// </summary>
        private const string DefaultAddress = "127.0.0.1";
        /// <summary>
        /// The status shown while the panel is on its start buttons.
        /// </summary>
        private const string StartStatusText = "Host, run a server, or join an address.";
        /// <summary>
        /// The roles shown while this peer holds none.
        /// </summary>
        private const string NoRolesText = "None";
        /// <summary>
        /// The width of the panel, in pixels.
        /// </summary>
        private const float PanelWidth = 380f;

        /// <summary>
        /// Checks that every reference is set, reads the transport's current port, then watches this peer's connections and the
        /// Dissonance mode.
        /// </summary>
        private void Awake()
        {
            if (_unityTransportManager == null || _synapseTransport == null || _nucleusCommsNetwork == null || _voiceBroadcastTrigger == null || NucleusUnity.BoundCoreManager is null)
            {
                Debug.LogError($"[{nameof(QuickStartPanel)}] needs its [{nameof(UnityTransportManager)}], [{nameof(SynapseTransport)}], [{nameof(NucleusCommsNetwork)}] and [{nameof(VoiceBroadcastTrigger)}] set, and a bound CoreManager.");
                enabled = false;

                return;
            }

            _portText = _synapseTransport.Port.ToString();
            _comms = _nucleusCommsNetwork.GetComponent<DissonanceComms>();
            _modeText = _nucleusCommsNetwork.Mode.ToString();

            _transportManager = NucleusUnity.BoundCoreManager.TransportManager;
            _transportManager.ConnectionLocalStateChanged += OnConnectionLocalStateChanged;
            _nucleusCommsNetwork.ModeChanged += OnModeChanged;
        }

        /// <summary>
        /// Drops the subscriptions.
        /// </summary>
        private void OnDestroy()
        {
            if (_transportManager is not null)
                _transportManager.ConnectionLocalStateChanged -= OnConnectionLocalStateChanged;

            if (_nucleusCommsNetwork != null)
                _nucleusCommsNetwork.ModeChanged -= OnModeChanged;
        }

        /// <summary>
        /// Draws the panel.
        /// </summary>
        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10f, 10f, PanelWidth, Screen.height - 20f), GUI.skin.box);
            GUILayout.Label("Voice Quick Start");
            GUILayout.Label(_statusText);

            if (_isStarted)
            {
                if (GUILayout.Button("Leave"))
                    Leave();
            }
            else
                DrawStartControls();

            GUILayout.Space(8f);
            GUILayout.Label($"Nucleus roles: {_rolesText}");
            GUILayout.Label($"Dissonance mode: {_modeText}");
            GUILayout.Label($"Dissonance status: {_nucleusCommsNetwork.Status}");
            GUILayout.Label($"Local player: {_comms.LocalPlayerName}");

            DrawMute();
            DrawPlayers();

            GUILayout.EndArea();
        }

        /// <summary>
        /// Draws the host, server and join controls.
        /// </summary>
        private void DrawStartControls()
        {
            GUILayout.Label("Address");
            _addressText = GUILayout.TextField(_addressText);
            GUILayout.Label("Port");
            _portText = GUILayout.TextField(_portText);

            if (GUILayout.Button("Host"))
                Host();

            if (GUILayout.Button("Server"))
                Server();

            if (GUILayout.Button("Join"))
                Join();
        }

        /// <summary>
        /// Draws the mute toggle for this peer's own voice.
        /// </summary>
        /// <remarks>
        /// The trigger uses voice activation.
        /// Dissonance's push to talk reads the legacy input manager, which throws in a project set to the Input System only.
        /// </remarks>
        private void DrawMute()
        {
            bool isMuted = _voiceBroadcastTrigger.IsMuted;
            bool isToggledMuted = GUILayout.Toggle(isMuted, "Mute my voice");

            if (isToggledMuted != isMuted)
                _voiceBroadcastTrigger.IsMuted = isToggledMuted;

            if (!isToggledMuted)
                GUILayout.Label("Voice activation: speak to transmit.");
        }

        /// <summary>
        /// Draws every player in the voice session with whether they are speaking and whether their position is tracked.
        /// </summary>
        private void DrawPlayers()
        {
            GUILayout.Space(8f);
            GUILayout.Label($"Players ({_comms.Players.Count})");

            foreach (VoicePlayerState voicePlayerState in _comms.Players)
            {
                string speakingText = voicePlayerState.IsSpeaking ? "speaking" : "silent";
                string trackedText = voicePlayerState.Tracker is null ? "untracked" : "tracked";
                string localText = voicePlayerState.IsLocalPlayer ? " (you)" : string.Empty;
                GUILayout.Label($"{voicePlayerState.Name}{localText}: {speakingText}, {trackedText}");
            }
        }

        /// <summary>
        /// Starts this peer as a host: a server, and a client of its own that joins it in process.
        /// </summary>
        private async void Host()
        {
            if (!TryApplyPort(out _))
                return;

            _isStarted = true;
            _isServer = true;
            _statusText = "Hosting.";
            await _unityTransportManager.StartHostAsync();
        }

        /// <summary>
        /// Starts this peer as a server alone, with no client of its own.
        /// </summary>
        private async void Server()
        {
            if (!TryApplyPort(out _))
                return;

            _isStarted = true;
            _isServer = true;
            _statusText = "Running a server.";
            await _unityTransportManager.StartServerAsync();
        }

        /// <summary>
        /// Starts this peer as a client of the typed address and port.
        /// </summary>
        private async void Join()
        {
            string address = _addressText.Trim();

            if (address.Length == 0 || !TryApplyPort(out ushort port))
            {
                Debug.LogWarning($"[{nameof(QuickStartPanel)}] needs an address and a port from 0 to 65535 to join.");

                return;
            }

            _isStarted = true;
            _isServer = false;
            _isConnected = false;
            _statusText = "Connecting.";
            await _unityTransportManager.StartClientAsync(address, port);
        }

        /// <summary>
        /// Reads the typed port and sets it on the transport, which a server binds and a client dials.
        /// </summary>
        /// <param name="port">The port that was read.</param>
        /// <returns>True when the typed text was a port.</returns>
        private bool TryApplyPort(out ushort port)
        {
            if (!ushort.TryParse(_portText.Trim(), out port))
            {
                Debug.LogWarning($"[{nameof(QuickStartPanel)}] could not read [{_portText}] as a port.");

                return false;
            }

            _synapseTransport.Port = port;

            return true;
        }

        /// <summary>
        /// Stops every role this peer runs. A server's players are despawned, and a client drops what it received.
        /// </summary>
        /// <param name="statusText">The line shown once the panel is back on its start buttons.</param>
        private void Leave(string statusText = StartStatusText)
        {
            _isStarted = false;
            _isServer = false;
            _statusText = statusText;
            _unityTransportManager.ShutdownAll();
        }

        /// <summary>
        /// Shows the Dissonance mode the session moved to, and the roles again.
        /// </summary>
        /// <param name="networkMode">The mode Dissonance now runs in.</param>
        /// <remarks>
        /// A host's client role starts when it authenticates, which raises no connection state change, so the roles are read again here.
        /// </remarks>
        private void OnModeChanged(NetworkMode networkMode)
        {
            _modeText = networkMode.ToString();
            _rolesText = DescribeRoles();
        }

        /// <summary>
        /// Updates the roles and the status line, and returns to the start buttons when the client disconnects or the server stops unexpectedly.
        /// </summary>
        /// <param name="connectionStateChange">The state change that was raised.</param>
        private void OnConnectionLocalStateChanged(ConnectionStateChange connectionStateChange)
        {
            _rolesText = DescribeRoles();

            if (!_isStarted)
                return;

            if (connectionStateChange.Invoker is Invoker.Server)
            {
                if (connectionStateChange.Connection.LocalState is LocalConnectionState.Disconnected)
                    Leave("The server stopped. Is the port in use?");

                return;
            }

            if (_isServer || connectionStateChange.Invoker is not Invoker.Client)
                return;

            switch (connectionStateChange.Connection.LocalState)
            {
                case LocalConnectionState.Connected:
                    _isConnected = true;
                    _statusText = "Connected to the server.";

                    break;
                case LocalConnectionState.Disconnected:
                    Leave(_isConnected ? "The server left, or the connection dropped." : "Could not connect to the server.");
                    break;
            }
        }

        /// <summary>
        /// Names the roles this peer holds.
        /// </summary>
        /// <returns>The roles, or a word for none.</returns>
        private string DescribeRoles()
        {
            bool isServerStarted = _transportManager.IsServerStarted;
            bool isClientStarted = _transportManager.IsClientStarted;

            if (isServerStarted && isClientStarted)
                return "Server and client (host)";

            if (isServerStarted)
                return "Server";

            return isClientStarted ? "Client" : NoRolesText;
        }
    }
}
#endif
