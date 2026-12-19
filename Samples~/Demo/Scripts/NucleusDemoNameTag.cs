#if NUCLEUS_DISSONANCE
using Dissonance;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo
{
    /// <summary>
    /// Shows a player's Dissonance name above its head, and tints the body one colour for this peer's own player and another for the rest.
    /// </summary>
    /// <remarks>
    /// Both are updated on <see cref="NucleusDissonancePlayer.PlayerIdChanged"/>, since the player knows whether it is local by the time it is tracked.
    /// </remarks>
    [HelpURL("https://github.com/maxkratt/nucleus-dissonance/blob/master/Samples~/Demo/README.md")]
    public class NucleusDemoNameTag : MonoBehaviour
    {
        /// <summary>
        /// The block that sets the body's colour without copying its material.
        /// </summary>
        private MaterialPropertyBlock _materialPropertyBlock;
        /// <summary>
        /// The transform of the text, turned to face the camera.
        /// </summary>
        private Transform _textTransform;
        /// <summary>
        /// The camera the tag faces, or <see langword="null"/> when the scene has no main camera.
        /// </summary>
        private Transform _cameraTransform;

        /// <summary>
        /// The player whose name is shown.
        /// </summary>
        [SerializeField]
        [Tooltip("The player whose Dissonance name is shown.")]
        private NucleusDissonancePlayer _player;
        /// <summary>
        /// The text the name is written to.
        /// </summary>
        [SerializeField]
        [Tooltip("The text the name is written to.")]
        private TextMesh _textMesh;
        /// <summary>
        /// The renderer of the body that is tinted.
        /// </summary>
        [SerializeField]
        [Tooltip("The body renderer to tint.")]
        private Renderer _bodyRenderer;
        /// <summary>
        /// The body colour of this peer's own player.
        /// </summary>
        [SerializeField]
        [Tooltip("The body colour of this peer's own player.")]
        private Color _localColor = new(0.25f, 0.6f, 1f);
        /// <summary>
        /// The body colour of every other player.
        /// </summary>
        [SerializeField]
        [Tooltip("The body colour of every other player.")]
        private Color _remoteColor = new(1f, 0.4f, 0.35f);

        /// <summary>
        /// The id of <see cref="BaseColorPropertyName"/>.
        /// </summary>
        private static readonly int BaseColorPropertyId = Shader.PropertyToID(BaseColorPropertyName);

        /// <summary>
        /// The name of the colour property of the Universal Render Pipeline's Lit shader.
        /// </summary>
        private const string BaseColorPropertyName = "_BaseColor";

        /// <summary>
        /// Subscribes to the player's id and shows the id it already has.
        /// </summary>
        private void Awake()
        {
            _materialPropertyBlock = new();
            _textTransform = _textMesh.transform;
            _player.PlayerIdChanged += OnPlayerIdChanged;
            OnPlayerIdChanged(_player);
        }

        /// <summary>
        /// Resolves the camera the tag faces.
        /// </summary>
        private void Start()
        {
            Camera mainCamera = Camera.main;

            if (mainCamera != null)
                _cameraTransform = mainCamera.transform;
        }

        /// <summary>
        /// Keeps the tag facing the camera after the player has moved this frame.
        /// </summary>
        private void LateUpdate()
        {
            if (_cameraTransform != null)
                _textTransform.rotation = _cameraTransform.rotation;
        }

        /// <summary>
        /// Unsubscribes from the player.
        /// </summary>
        private void OnDestroy()
        {
            if (_player != null)
                _player.PlayerIdChanged -= OnPlayerIdChanged;
        }

        /// <summary>
        /// Writes the player's name, marking the local player, and tints the body to match.
        /// </summary>
        /// <param name="nucleusDissonancePlayer">The player whose id changed.</param>
        private void OnPlayerIdChanged(NucleusDissonancePlayer nucleusDissonancePlayer)
        {
            // The player stops tracking as it is torn down, which can be after the text is gone.
            if (_textMesh == null)
                return;

            string playerId = nucleusDissonancePlayer.PlayerId;
            bool isLocalPlayer = nucleusDissonancePlayer.Type is NetworkPlayerType.Local;

            if (string.IsNullOrEmpty(playerId))
                _textMesh.text = string.Empty;
            else
                _textMesh.text = isLocalPlayer ? $"{playerId} (you)" : playerId;

            _bodyRenderer.GetPropertyBlock(_materialPropertyBlock);
            _materialPropertyBlock.SetColor(BaseColorPropertyId, isLocalPlayer ? _localColor : _remoteColor);
            _bodyRenderer.SetPropertyBlock(_materialPropertyBlock);
        }
    }
}
#endif
