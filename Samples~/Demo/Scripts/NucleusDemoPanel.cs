#if NUCLEUS_DISSONANCE
using System.Collections.Generic;
using Dissonance;
using Dissonance.Networking;
using Nucleus.Connections;
using Nucleus.Integrations.Unity;
using Nucleus.Integrations.Unity.Managers.Transports;
using Nucleus.Integrations.Unity.Transports;
using Nucleus.Managers.Transports;
using Nucleus.Transports;
using UnityEngine;
using UnityEngine.UI;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo
{
    /// <summary>
    /// The demo's connection panel. It hosts, runs a server, joins an address and leaves, and lists the players with a dot that lights while they speak.
    /// </summary>
    /// <remarks>
    /// <see cref="NucleusCommsNetwork"/> sets the Dissonance mode, and the panel only shows it.
    /// The panel updates on <see cref="TransportManager.ConnectionLocalStateChanged"/>, <see cref="NucleusCommsNetwork.ModeChanged"/> and Dissonance's player events.
    /// </remarks>
    [DisallowMultipleComponent]
    [HelpURL("https://github.com/maxkratt/nucleus-dissonance/blob/master/Samples~/Demo/README.md")]
    public class NucleusDemoPanel : MonoBehaviour
    {
        /// <summary>
        /// The rows shown in the player list, one per player, reused as players come and go.
        /// </summary>
        private readonly List<NucleusDemoPlayerRow> _playerRows = new();
        /// <summary>
        /// The players who are speaking.
        /// They are collected from events because <see cref="VoicePlayerState.IsSpeaking"/> is still <see langword="false"/> for a remote player when its started event is raised.
        /// </summary>
        private readonly HashSet<VoicePlayerState> _speakingPlayers = new();

        /// <summary>
        /// The bound transport manager, which reports this peer's connections starting and stopping.
        /// </summary>
        private TransportManager _transportManager;
        /// <summary>
        /// The comms of the session, whose players are listed.
        /// </summary>
        private DissonanceComms _comms;
        /// <summary>
        /// Whether this peer has started or joined since it last left, which swaps the start controls for Leave.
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
        /// The line under the title saying what the session is doing.
        /// </summary>
        [SerializeField]
        [Tooltip("The status line under the title.")]
        private Text _statusLabel;
        /// <summary>
        /// The line naming the Nucleus roles this peer holds and the Dissonance mode that follows them.
        /// </summary>
        [SerializeField]
        [Tooltip("The line naming the Nucleus roles and the Dissonance mode.")]
        private Text _modeLabel;
        /// <summary>
        /// The part shown before hosting, joining or serving.
        /// </summary>
        [SerializeField]
        [Tooltip("The part shown before hosting, joining or serving.")]
        private GameObject _startGroup;
        /// <summary>
        /// The part shown while in a session.
        /// </summary>
        [SerializeField]
        [Tooltip("The part shown while in a session.")]
        private GameObject _sessionGroup;
        /// <summary>
        /// The field holding the address to join.
        /// </summary>
        [SerializeField]
        [Tooltip("The field holding the address to join.")]
        private InputField _addressField;
        /// <summary>
        /// The field holding the port to host on or join.
        /// </summary>
        [SerializeField]
        [Tooltip("The field holding the port to host on or join.")]
        private InputField _portField;
        /// <summary>
        /// The button that starts a host.
        /// </summary>
        [SerializeField]
        [Tooltip("Starts a host.")]
        private Button _hostButton;
        /// <summary>
        /// The button that joins the typed address.
        /// </summary>
        [SerializeField]
        [Tooltip("Joins the typed address.")]
        private Button _joinButton;
        /// <summary>
        /// The button that starts a server with no player of its own.
        /// </summary>
        [SerializeField]
        [Tooltip("Starts a server with no player of its own.")]
        private Button _serverButton;
        /// <summary>
        /// The button that leaves the session.
        /// </summary>
        [SerializeField]
        [Tooltip("Leaves the session.")]
        private Button _leaveButton;
        /// <summary>
        /// The label of <see cref="_leaveButton"/>.
        /// </summary>
        [SerializeField]
        [Tooltip("Label of the leave button.")]
        private Text _leaveButtonLabel;
        /// <summary>
        /// The header above the player list.
        /// </summary>
        [SerializeField]
        [Tooltip("Header above the player list.")]
        private Text _playerListHeader;
        /// <summary>
        /// The hidden row copied for each player.
        /// </summary>
        [SerializeField]
        [Tooltip("Hidden row copied for each player.")]
        private NucleusDemoPlayerRow _playerRowTemplate;
        /// <summary>
        /// The trigger whose activation the voice activation toggle switches, or <see langword="null"/> when the scene has no such toggle.
        /// </summary>
        [SerializeField]
        [Tooltip("Optional. The push to talk trigger the voice activation toggle switches.")]
        private NucleusPushToTalkTrigger _pushToTalkTrigger;
        /// <summary>
        /// The toggle that switches <see cref="_pushToTalkTrigger"/> between push to talk and voice activation.
        /// </summary>
        [SerializeField]
        [Tooltip("Optional. Switches the push to talk trigger to voice activation while ticked.")]
        private Toggle _voiceActivationToggle;

        /// <summary>
        /// The text the address field starts with, which reaches a server on the same machine.
        /// </summary>
        private const string DefaultAddress = "127.0.0.1";
        /// <summary>
        /// The status shown before the first start.
        /// </summary>
        private const string StartStatusText = "Host, run a server, or join an address.";
        /// <summary>
        /// The lowest number the local player's demo name is given.
        /// </summary>
        private const int MinimumPlayerNumber = 100;
        /// <summary>
        /// One past the highest number the local player's demo name is given.
        /// </summary>
        private const int MaximumPlayerNumber = 1000;

        /// <summary>
        /// Checks the references, names the local player, wires the controls, and subscribes to Nucleus and Dissonance.
        /// </summary>
        private void Awake()
        {
            if (_unityTransportManager == null || _synapseTransport == null || _nucleusCommsNetwork == null || _playerRowTemplate == null || NucleusUnity.CoreManager is null)
            {
                Debug.LogError($"[{nameof(NucleusDemoPanel)}] needs its references set and a bound CoreManager.");
                enabled = false;

                return;
            }

            // NucleusCommsNetwork.Comms is set in that component's Awake, which may not have run yet.
            _comms = _nucleusCommsNetwork.GetComponent<DissonanceComms>();

            // Dissonance uses a GUID unless a name is set before DissonanceComms starts.
            if (string.IsNullOrEmpty(_comms.LocalPlayerName))
                _comms.LocalPlayerName = $"Player {Random.Range(MinimumPlayerNumber, MaximumPlayerNumber)}";

            _playerRowTemplate.gameObject.SetActive(false);
            _addressField.text = DefaultAddress;
            _portField.text = _synapseTransport.Port.ToString();

            _hostButton.onClick.AddListener(Host);
            _joinButton.onClick.AddListener(Join);
            _serverButton.onClick.AddListener(Server);
            _leaveButton.onClick.AddListener(OnLeaveClicked);

            if (_pushToTalkTrigger != null && _voiceActivationToggle != null)
            {
                _voiceActivationToggle.isOn = _pushToTalkTrigger.Mode is CommActivationMode.VoiceActivation;
                _voiceActivationToggle.onValueChanged.AddListener(OnVoiceActivationToggled);
            }

            _transportManager = NucleusUnity.CoreManager.TransportManager;
            _transportManager.ConnectionLocalStateChanged += OnConnectionLocalStateChanged;
            _nucleusCommsNetwork.ModeChanged += OnModeChanged;
            _comms.OnPlayerJoinedSession += OnPlayerJoinedSession;
            _comms.OnPlayerLeftSession += OnPlayerLeftSession;
            _comms.LocalPlayerNameChanged += OnLocalPlayerNameChanged;

            ShowSession(StartStatusText);
            ShowMode();
        }

        /// <summary>
        /// Lists the players once Dissonance has started.
        /// </summary>
        /// <remarks>
        /// DissonanceComms adds the local player in its own Start without a join event.
        /// That Start may run after this one, so a mode change lists the players again.
        /// </remarks>
        private void Start()
        {
            if (_comms == null)
                return;

            ListenToPlayers();
            ShowPlayers();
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

            if (_comms != null)
            {
                _comms.OnPlayerJoinedSession -= OnPlayerJoinedSession;
                _comms.OnPlayerLeftSession -= OnPlayerLeftSession;
                _comms.LocalPlayerNameChanged -= OnLocalPlayerNameChanged;

                foreach (VoicePlayerState voicePlayerState in _comms.Players)
                    StopListening(voicePlayerState);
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
            ShowSession("Hosting. Others can join this machine's address.");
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
            ShowSession("Running a server. It relays voice but has no player.");
            await _unityTransportManager.StartServerAsync();
        }

        /// <summary>
        /// Starts this peer as a client of the typed address and port.
        /// </summary>
        private async void Join()
        {
            string address = _addressField.text.Trim();

            if (address.Length == 0)
            {
                ShowSession("Type an address to join.");

                return;
            }

            if (!TryApplyPort(out ushort port))
                return;

            _isStarted = true;
            _isServer = false;
            _isConnected = false;
            ShowSession($"Connecting to {address}.");
            await _unityTransportManager.StartClientAsync(address, port);
        }

        /// <summary>
        /// Reads the typed port and sets it on the transport, which a server binds and a client dials.
        /// </summary>
        /// <param name="port">The port that was read.</param>
        /// <returns>True when the typed text was a port.</returns>
        private bool TryApplyPort(out ushort port)
        {
            if (!ushort.TryParse(_portField.text.Trim(), out port))
            {
                ShowSession($"[{_portField.text}] is not a port from 0 to 65535.");

                return false;
            }

            _synapseTransport.Port = port;

            return true;
        }

        /// <summary>
        /// Leaves the session when the leave button is clicked.
        /// </summary>
        private void OnLeaveClicked() => Leave(_isServer ? "Stopped." : "Left the session.");

        /// <summary>
        /// Stops every role this peer runs. A server's players are despawned, and a client drops what it received.
        /// </summary>
        /// <param name="statusText">The line shown once the panel is back on its start controls.</param>
        private void Leave(string statusText)
        {
            _isStarted = false;
            _isServer = false;
            ShowSession(statusText);
            _unityTransportManager.ShutdownAll();
        }

        /// <summary>
        /// Switches the push to talk trigger between push to talk and voice activation.
        /// </summary>
        /// <param name="isVoiceActivated">True when the toggle was ticked.</param>
        private void OnVoiceActivationToggled(bool isVoiceActivated) => _pushToTalkTrigger.Mode = isVoiceActivated ? CommActivationMode.VoiceActivation : CommActivationMode.PushToTalk;

        /// <summary>
        /// Shows the Dissonance mode the session moved to, the roles again, and the players.
        /// </summary>
        /// <param name="networkMode">The mode Dissonance now runs in.</param>
        /// <remarks>
        /// A host's client role starts when it authenticates, which raises no connection state change, so the roles are read again here.
        /// </remarks>
        private void OnModeChanged(NetworkMode networkMode)
        {
            ShowMode();
            ListenToPlayers();
            ShowPlayers();
        }

        /// <summary>
        /// Updates the roles and the status line, and returns to the start controls when the client disconnects or the server stops unexpectedly.
        /// </summary>
        /// <param name="connectionStateChange">The state change that was raised.</param>
        private void OnConnectionLocalStateChanged(ConnectionStateChange connectionStateChange)
        {
            ShowMode();

            if (!_isStarted)
                return;

            if (connectionStateChange.NetworkRole is NetworkRole.Server)
            {
                if (connectionStateChange.Connection.LocalState is LocalConnectionState.Disconnected)
                    Leave("The server stopped. Is the port in use?");

                return;
            }

            if (_isServer || connectionStateChange.NetworkRole is not NetworkRole.Client)
                return;

            switch (connectionStateChange.Connection.LocalState)
            {
                case LocalConnectionState.Connected:
                    _isConnected = true;
                    ShowSession("Joined. Talk to the other players.");

                    break;
                case LocalConnectionState.Disconnected:
                    Leave(_isConnected ? "The server left, or the connection dropped." : "Could not connect to the server.");
                    break;
            }
        }

        /// <summary>
        /// Listens to a player who joined the session, and lists the players again.
        /// </summary>
        /// <param name="voicePlayerState">The player who joined.</param>
        private void OnPlayerJoinedSession(VoicePlayerState voicePlayerState)
        {
            Listen(voicePlayerState);
            ShowPlayers();
        }

        /// <summary>
        /// Forgets a player who left the session, and lists the players again.
        /// </summary>
        /// <param name="voicePlayerState">The player who left.</param>
        private void OnPlayerLeftSession(VoicePlayerState voicePlayerState)
        {
            StopListening(voicePlayerState);
            _speakingPlayers.Remove(voicePlayerState);
            ShowPlayers();
        }

        /// <summary>
        /// Lights the dot of a player who started speaking.
        /// </summary>
        /// <param name="voicePlayerState">The player who started speaking.</param>
        private void OnStartedSpeaking(VoicePlayerState voicePlayerState)
        {
            _speakingPlayers.Add(voicePlayerState);
            ShowPlayers();
        }

        /// <summary>
        /// Darkens the dot of a player who stopped speaking.
        /// </summary>
        /// <param name="voicePlayerState">The player who stopped speaking.</param>
        private void OnStoppedSpeaking(VoicePlayerState voicePlayerState)
        {
            _speakingPlayers.Remove(voicePlayerState);
            ShowPlayers();
        }

        /// <summary>
        /// Listens to the speaking events of every player in the session.
        /// </summary>
        private void ListenToPlayers()
        {
            foreach (VoicePlayerState voicePlayerState in _comms.Players)
                Listen(voicePlayerState);
        }

        /// <summary>
        /// Listens to a player's speaking events, once.
        /// </summary>
        /// <param name="voicePlayerState">The player to listen to.</param>
        /// <remarks>
        /// <see cref="DissonanceComms"/> raises its own speaking events for remote players only, so each player's events are used.
        /// The handlers are removed first so that they are never subscribed twice.
        /// </remarks>
        private void Listen(VoicePlayerState voicePlayerState)
        {
            StopListening(voicePlayerState);

            voicePlayerState.OnStartedSpeaking += OnStartedSpeaking;
            voicePlayerState.OnStoppedSpeaking += OnStoppedSpeaking;
        }

        /// <summary>
        /// Stops listening to a player's speaking events.
        /// </summary>
        /// <param name="voicePlayerState">The player to stop listening to.</param>
        private void StopListening(VoicePlayerState voicePlayerState)
        {
            voicePlayerState.OnStartedSpeaking -= OnStartedSpeaking;
            voicePlayerState.OnStoppedSpeaking -= OnStoppedSpeaking;
        }

        /// <summary>
        /// Lists the players again once Dissonance has named the local player.
        /// </summary>
        /// <param name="playerName">The local player's name.</param>
        private void OnLocalPlayerNameChanged(string playerName) => ShowPlayers();

        /// <summary>
        /// Shows the start controls or the session controls, and the status line.
        /// </summary>
        /// <param name="statusText">The status line to show.</param>
        private void ShowSession(string statusText)
        {
            _statusLabel.text = statusText;
            _startGroup.SetActive(!_isStarted);
            _sessionGroup.SetActive(_isStarted);
            _leaveButtonLabel.text = _isServer ? "Stop" : "Leave";
        }

        /// <summary>
        /// Shows the Nucleus roles this peer holds and the Dissonance mode that follows them.
        /// </summary>
        private void ShowMode()
        {
            bool isServerStarted = _transportManager.IsServerStarted;
            bool isClientStarted = _transportManager.IsClientStarted;
            string rolesText;

            if (isServerStarted && isClientStarted)
                rolesText = "server and client";
            else if (isServerStarted)
                rolesText = "server";
            else
                rolesText = isClientStarted ? "client" : "none";

            _modeLabel.text = $"Nucleus roles: {rolesText}. Dissonance: {_nucleusCommsNetwork.Mode}.";
        }

        /// <summary>
        /// Fills one row per Dissonance player, hiding rows left over from players who have gone.
        /// </summary>
        private void ShowPlayers()
        {
            IReadOnlyList<VoicePlayerState> voicePlayerStates = _comms.Players;
            _playerListHeader.text = $"Players: {voicePlayerStates.Count}";

            for (int i = 0; i < voicePlayerStates.Count; i++)
            {
                VoicePlayerState voicePlayerState = voicePlayerStates[i];
                NucleusDemoPlayerRow playerRow = GetRow(i);
                playerRow.gameObject.SetActive(true);
                playerRow.Show(voicePlayerState.Name, voicePlayerState.IsLocalPlayer, _speakingPlayers.Contains(voicePlayerState));
            }

            for (int i = voicePlayerStates.Count; i < _playerRows.Count; i++)
                _playerRows[i].gameObject.SetActive(false);
        }

        /// <summary>
        /// Returns the row at <paramref name="index"/>, copying the template when there are not enough rows yet.
        /// </summary>
        /// <param name="index">The index of the row.</param>
        /// <returns>The row at <paramref name="index"/>.</returns>
        private NucleusDemoPlayerRow GetRow(int index)
        {
            while (_playerRows.Count <= index)
                _playerRows.Add(Instantiate(_playerRowTemplate, _playerRowTemplate.transform.parent));

            return _playerRows[index];
        }
    }
}
#endif
