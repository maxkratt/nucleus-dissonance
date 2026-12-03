#if NUCLEUS_DISSONANCE
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="NucleusDemoPanel"/>, grouped into session, canvas and global chat fields.
    /// </summary>
    [CustomEditor(typeof(NucleusDemoPanel))]
    public class NucleusDemoPanelEditor : UnityEditor.Editor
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

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Canvas", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_statusLabel"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_modeLabel"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_startGroup"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_sessionGroup"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_addressField"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_portField"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_hostButton"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_joinButton"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_serverButton"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_leaveButton"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_leaveButtonLabel"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_playerListHeader"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_playerRowTemplate"));

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Global Chat", EditorStyles.boldLabel);
            SerializedProperty pushToTalkTriggerSerializedProperty = serializedObject.FindProperty("_pushToTalkTrigger");
            EditorGUILayout.PropertyField(pushToTalkTriggerSerializedProperty);

            using (new EditorGUI.IndentLevelScope())
            {
                if (pushToTalkTriggerSerializedProperty.objectReferenceValue != null)
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("_voiceActivationToggle"));
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
