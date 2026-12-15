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
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_maximumPacketsPerSecond"));
            serializedObject.ApplyModifiedProperties();

            CoreManager coreManager = NucleusUnity.BoundCoreManager;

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
