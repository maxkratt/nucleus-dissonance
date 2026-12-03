#if NUCLEUS_DISSONANCE
using Dissonance;
using Nucleus.Integrations.Unity;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo
{
    /// <summary>
    /// Lights a renderer's emission while this object's player is speaking.
    /// </summary>
    /// <remarks>
    /// It listens to <see cref="VoicePlayerState.OnStartedSpeaking"/> and <see cref="VoicePlayerState.OnStoppedSpeaking"/> of every player in the session and acts on the one whose name is this object's <see cref="NucleusDissonancePlayer.PlayerId"/>.
    /// If a player is already speaking when their name arrives, the renderer first lights the next time they start.
    /// </remarks>
    [HelpURL("https://github.com/maxkratt/nucleus-dissonance/blob/master/Samples~/Demo/README.md")]
    public class NucleusDemoSpeakingIndicator : MonoBehaviour
    {
        /// <summary>
        /// The player object whose voice this indicator shows.
        /// </summary>
        [SerializeField]
        [Tooltip("The Nucleus Dissonance Player whose voice is shown. When unset, the one on this object or a parent is used.")]
        private NucleusDissonancePlayer _player;
        /// <summary>
        /// The renderer whose emission is lit while the player speaks.
        /// </summary>
        [SerializeField]
        [Tooltip("The renderer whose emission is lit while the player speaks.")]
        private Renderer _indicatorRenderer;
        /// <summary>
        /// The emission colour shown while the player speaks.
        /// </summary>
        [SerializeField]
        [Tooltip("The emission colour shown while the player speaks.")]
        private Color _speakingColor = Color.green;

        /// <summary>
        /// The comms of this peer's session, whose players are listened to.
        /// </summary>
        private DissonanceComms _comms;
        /// <summary>
        /// This indicator's own material instance, so lighting it leaves the shared asset alone.
        /// </summary>
        private Material _indicatorMaterial;

        /// <summary>
        /// The shader property which carries the emission colour.
        /// </summary>
        private const string EmissionColorPropertyName = "_EmissionColor";
        /// <summary>
        /// The shader keyword which turns emission on.
        /// </summary>
        private const string EmissionKeyword = "_EMISSION";

        /// <summary>
        /// Finds the player and the session's comms, takes a material instance, then listens to every player already in the session and
        /// to those who join.
        /// </summary>
        private void Awake()
        {
            if (_player == null)
                _player = GetComponentInParent<NucleusDissonancePlayer>();

            if (_player == null || _indicatorRenderer == null || NucleusUnity.BoundCoreManager is null || !NucleusCommsNetwork.TryGet(NucleusUnity.BoundCoreManager, out NucleusCommsNetwork nucleusCommsNetwork))
            {
                Debug.LogError($"[{nameof(NucleusDemoSpeakingIndicator)}] on [{name}] needs a [{nameof(NucleusDissonancePlayer)}], a renderer, and a [{nameof(NucleusCommsNetwork)}] in the scene.");
                enabled = false;

                return;
            }

            _comms = nucleusCommsNetwork.Comms;
            _indicatorMaterial = _indicatorRenderer.material;
            _indicatorMaterial.EnableKeyword(EmissionKeyword);
            ShowSpeaking(isSpeaking: false);

            _comms.OnPlayerJoinedSession += OnPlayerJoinedSession;
            _comms.OnPlayerLeftSession += OnPlayerLeftSession;

            foreach (VoicePlayerState voicePlayerState in _comms.Players)
                Listen(voicePlayerState);
        }

        /// <summary>
        /// Stops listening and destroys the material instance taken in <see cref="Awake"/>.
        /// </summary>
        private void OnDestroy()
        {
            if (_comms is not null)
            {
                _comms.OnPlayerJoinedSession -= OnPlayerJoinedSession;
                _comms.OnPlayerLeftSession -= OnPlayerLeftSession;

                foreach (VoicePlayerState voicePlayerState in _comms.Players)
                    StopListening(voicePlayerState);
            }

            if (_indicatorMaterial != null)
                Destroy(_indicatorMaterial);
        }

        /// <summary>
        /// Listens to a player who joined the session.
        /// </summary>
        /// <param name="voicePlayerState">The player who joined.</param>
        private void OnPlayerJoinedSession(VoicePlayerState voicePlayerState) => Listen(voicePlayerState);

        /// <summary>
        /// Stops listening to a player who left the session, and goes dark if it was this object's player.
        /// </summary>
        /// <param name="voicePlayerState">The player who left.</param>
        private void OnPlayerLeftSession(VoicePlayerState voicePlayerState)
        {
            StopListening(voicePlayerState);

            if (IsOwnPlayer(voicePlayerState))
                ShowSpeaking(isSpeaking: false);
        }

        /// <summary>
        /// Lights the indicator when this object's player starts speaking.
        /// </summary>
        /// <param name="voicePlayerState">The player who started speaking.</param>
        private void OnStartedSpeaking(VoicePlayerState voicePlayerState)
        {
            if (IsOwnPlayer(voicePlayerState))
                ShowSpeaking(isSpeaking: true);
        }

        /// <summary>
        /// Darkens the indicator when this object's player stops speaking.
        /// </summary>
        /// <param name="voicePlayerState">The player who stopped speaking.</param>
        private void OnStoppedSpeaking(VoicePlayerState voicePlayerState)
        {
            if (IsOwnPlayer(voicePlayerState))
                ShowSpeaking(isSpeaking: false);
        }

        /// <summary>
        /// Listens to a player's speaking events, once.
        /// </summary>
        /// <param name="voicePlayerState">The player to listen to.</param>
        /// <remarks>The handlers are removed first so that they are never subscribed twice.</remarks>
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
        /// Returns whether a Dissonance player is this object's player.
        /// </summary>
        /// <param name="voicePlayerState">The player to test.</param>
        /// <returns>True when this object is tracked under the player's name.</returns>
        private bool IsOwnPlayer(VoicePlayerState voicePlayerState) => _player.IsTracking && voicePlayerState.Name == _player.PlayerId;

        /// <summary>
        /// Lights or darkens the indicator's emission.
        /// </summary>
        /// <param name="isSpeaking">True to show the speaking colour.</param>
        private void ShowSpeaking(bool isSpeaking) => _indicatorMaterial.SetColor(EmissionColorPropertyName, isSpeaking ? _speakingColor : Color.black);
    }
}
#endif
