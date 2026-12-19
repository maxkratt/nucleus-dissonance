#if NUCLEUS_DISSONANCE
using Dissonance;
using Nucleus.Components;
using Nucleus.Connections;
using Nucleus.Integrations.Unity.Systems;
using Nucleus.Systems;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// Puts a networked player object into Dissonance, so its voice plays from where the object is.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Add it to the player prefab beside a <see cref="NetworkSystemObject"/>. The server writes the name the controlling client joined the voice session with into <see cref="NucleusDissonancePlayerComponent.PlayerId"/>, and every client that observes the object tracks it under that name.
    /// A dedicated server holds no client role and never tracks.
    /// </para>
    /// <para>
    /// A remote player outside a client's interest range has no object on that client, so its positional voice plays there at full volume with no direction. Keep the interest range larger than the reach of proximity chat. Global rooms are not affected.
    /// </para>
    /// <para>
    /// The <see cref="NucleusCommsNetwork"/> of the session has to exist before players spawn, so keep it in the scene that starts the session.
    /// A player that starts on a client with no comms network logs an error and is not tracked.
    /// </para>
    /// </remarks>
    public sealed class NucleusDissonancePlayer : NucleusBehaviour<NucleusDissonancePlayerComponent>, IDissonancePlayer
    {
        /// <summary>
        /// Raised after <see cref="PlayerId"/> changed: when tracking starts, moves to a new id, or stops.
        /// </summary>
        public event PlayerIdChangedHandler PlayerIdChanged;

        /// <summary>
        /// The handler for <see cref="PlayerIdChanged"/>.
        /// </summary>
        /// <param name="nucleusDissonancePlayer">The player whose id changed.</param>
        public delegate void PlayerIdChangedHandler(NucleusDissonancePlayer nucleusDissonancePlayer);

        /// <inheritdoc/>
        public string PlayerId => _trackedPlayerId;

        /// <inheritdoc/>
        public Vector3 Position => _trackingTransform.position;

        /// <inheritdoc/>
        public Quaternion Rotation => _trackingTransform.rotation;

        /// <inheritdoc/>
        public NetworkPlayerType Type
        {
            get
            {
                if (NetworkSystem is null)
                    return NetworkPlayerType.Unknown;

                return IsController(ControllerType.Client) ? NetworkPlayerType.Local : NetworkPlayerType.Remote;
            }
        }

        /// <inheritdoc/>
        public bool IsTracking => _trackedPlayerId is not null;

        /// <summary>
        /// The id Dissonance was last told this object stands for, or <see langword="null"/> while it is not tracked.
        /// </summary>
        /// <remarks>
        /// Dissonance finds a tracker by its <see cref="PlayerId"/>, so that property returns this value until the old tracker has been stopped, even when the replicated member has already changed.
        /// </remarks>
        private string _trackedPlayerId;
        /// <summary>
        /// The comms this object is tracked by, or <see langword="null"/> outside this peer's client role.
        /// </summary>
        private DissonanceComms _comms;
        /// <summary>
        /// The comms network whose player names this object follows, or <see langword="null"/> outside this peer's server role.
        /// </summary>
        private NucleusCommsNetwork _serverNetwork;

        /// <summary>
        /// The transform whose position and rotation place the voice.
        /// </summary>
        [SerializeField]
        [Tooltip("The transform used for positional voice. When unset, this object's own transform is used.")]
        private Transform _trackingTransform;

        /// <inheritdoc/>
        protected override void Awake()
        {
            base.Awake();

            if (_trackingTransform == null)
                _trackingTransform = transform;
        }

        /// <inheritdoc/>
        protected override void OnSystemLinked() => Component.MembersChanged += OnComponentMembersChanged;

        /// <inheritdoc/>
        /// <remarks>A pooled object can unlink without <see cref="OnClientStopped"/> being called first, so both roles are released here too.</remarks>
        protected override void OnSystemUnlinked()
        {
            ReleaseServerNetwork();
            ReleaseComms();

            Component.MembersChanged -= OnComponentMembersChanged;
        }

        /// <inheritdoc/>
        protected override void OnServerStarted()
        {
            if (!TryGetNetwork(out NucleusCommsNetwork nucleusCommsNetwork))
                return;

            _serverNetwork = nucleusCommsNetwork;
            _serverNetwork.PlayerNamesChanged += ApplyPlayerName;

            ApplyPlayerName();
        }

        /// <inheritdoc/>
        protected override void OnServerStopped() => ReleaseServerNetwork();

        /// <inheritdoc/>
        protected override void OnClientStarted()
        {
            if (!TryGetNetwork(out NucleusCommsNetwork nucleusCommsNetwork))
                return;

            _comms = nucleusCommsNetwork.Comms;

            StartTracking();
        }

        /// <inheritdoc/>
        protected override void OnClientStopped() => ReleaseComms();

        /// <inheritdoc/>
        protected override void OnControllerChanged(Connection previousControllerConnection, Connection currentControllerConnection) => ApplyPlayerName();

        /// <summary>
        /// Finds the comms network of this object's session, and logs an error when there is none.
        /// </summary>
        /// <param name="nucleusCommsNetwork">The comms network when found.</param>
        /// <returns>True when the session has a comms network.</returns>
        private bool TryGetNetwork(out NucleusCommsNetwork nucleusCommsNetwork)
        {
            if (NucleusCommsNetwork.TryGet(CoreManager, out nucleusCommsNetwork))
                return true;

            Debug.LogError($"[{nameof(NucleusDissonancePlayer)}] on [{name}] found no [{nameof(NucleusCommsNetwork)}] for its session; this player will not be tracked.");

            return false;
        }

        /// <summary>
        /// Writes the name the controlling client joined the voice session with into the replicated member, or <see langword="null"/> while it has not joined.
        /// </summary>
        /// <remarks>Does nothing on a peer that is not the server.</remarks>
        private void ApplyPlayerName()
        {
            if (_serverNetwork is null)
                return;

            string playerName = _serverNetwork.GetPlayerNameOrNull(NetworkSystem.ControllerConnectionId);

            if (Component.PlayerId.Value != playerName)
                Component.PlayerId.Value = playerName;
        }

        /// <summary>
        /// Stops following the server's player names.
        /// </summary>
        private void ReleaseServerNetwork()
        {
            if (_serverNetwork is null)
                return;

            _serverNetwork.PlayerNamesChanged -= ApplyPlayerName;
            _serverNetwork = null;
        }

        /// <summary>
        /// Moves the tracker to the new id when the replicated name changed.
        /// </summary>
        /// <param name="memberFlags">Which members changed. It is not used, since the component has one member.</param>
        /// <param name="memberChangeDirection">Whether this peer wrote the change or read it. It is not used.</param>
        private void OnComponentMembersChanged(ulong memberFlags, MemberChangeDirection memberChangeDirection)
        {
            if (_comms is null || Component.PlayerId.Value == _trackedPlayerId)
                return;

            StopTracking();
            StartTracking();
        }

        /// <summary>
        /// Tells Dissonance to track this object under the replicated id, once there is one.
        /// </summary>
        private void StartTracking()
        {
            string playerId = Component.PlayerId.Value;

            if (string.IsNullOrEmpty(playerId))
                return;

            _trackedPlayerId = playerId;
            _comms.TrackPlayerPosition(this);

            PlayerIdChanged?.Invoke(this);
        }

        /// <summary>
        /// Tells Dissonance to stop tracking this object, under the id it was tracked with.
        /// </summary>
        /// <remarks>
        /// Dissonance removes a tracker by player id without checking which object it is.
        /// If the player has already respawned as another object, that would remove the new object's tracker.
        /// The call is made only when Dissonance has no state for the id yet, or when this object is the tracker.
        /// </remarks>
        private void StopTracking()
        {
            if (_trackedPlayerId is null)
                return;

            VoicePlayerState voicePlayerState = _comms.FindPlayer(_trackedPlayerId);

            if (voicePlayerState is null || ReferenceEquals(voicePlayerState.Tracker, this))
                _comms.StopTracking(this);

            _trackedPlayerId = null;

            PlayerIdChanged?.Invoke(this);
        }

        /// <summary>
        /// Stops tracking and clears the comms, so a pooled object can be reused.
        /// </summary>
        private void ReleaseComms()
        {
            StopTracking();

            _comms = null;
        }
    }
}
#endif
