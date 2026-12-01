#if NUCLEUS_DISSONANCE
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Samples.QuickStart.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="QuickStartPanel"/>.
    /// </summary>
    [CustomEditor(typeof(QuickStartPanel))]
    public class QuickStartPanelEditor : UnityEditor.Editor
    {
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            // Nucleus's own script row adds a second help button that ignores HelpURL, so the row is drawn here.
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_unityTransportManager"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_synapseTransport"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_nucleusCommsNetwork"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_voiceBroadcastTrigger"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
