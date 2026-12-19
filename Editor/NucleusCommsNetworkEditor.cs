#if NUCLEUS_DISSONANCE
using Dissonance;
using Dissonance.Editor;
using Nucleus.Integrations.Unity;
using Nucleus.Managers.Core;
using UnityEditor;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice.Editor
{
    /// <summary>
    /// Draws Dissonance's mode and traffic readout for a <see cref="NucleusCommsNetwork"/>, with the voice packet limit and the Nucleus roles beneath it.
    /// </summary>
    [CustomEditor(typeof(NucleusCommsNetwork))]
    public sealed class NucleusCommsNetworkEditor : BaseDissonnanceCommsNetworkEditor<NucleusCommsNetwork, NucleusVoiceServer, NucleusVoiceClient, NucleusVoicePeer, Unit, Unit>
    {
        /// <summary>
        /// The serialized property of the <c>_maximumPacketsPerSecond</c> field.
        /// </summary>
        /// <remarks>Found on the first draw, not in <c>OnEnable</c>, because the Dissonance editor this derives from can declare its own <c>OnEnable</c>, which one here would hide.</remarks>
        private SerializedProperty _maximumPacketsPerSecondSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();
            _maximumPacketsPerSecondSerializedProperty ??= serializedObject.FindProperty("_maximumPacketsPerSecond");
            EditorGUILayout.PropertyField(_maximumPacketsPerSecondSerializedProperty);
            serializedObject.ApplyModifiedProperties();

            CoreManager coreManager = NucleusUnity.CoreManager;

            if (!Application.isPlaying || coreManager is null)
                return;

            EditorGUILayout.LabelField("Nucleus");

            using (new EditorGUI.IndentLevelScope())
            {
                EditorGUILayout.LabelField("Server Started", coreManager.TransportManager.IsServerStarted.ToString());
                EditorGUILayout.LabelField("Client Started", coreManager.TransportManager.IsClientStarted.ToString());
            }
        }
    }
}
#endif
