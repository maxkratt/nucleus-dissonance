#if NUCLEUS_DISSONANCE
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="NucleusDemoTextChat"/>.
    /// </summary>
    [CustomEditor(typeof(NucleusDemoTextChat))]
    public class NucleusDemoTextChatEditor : UnityEditor.Editor
    {
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_nucleusCommsNetwork"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_channels"));

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Canvas", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_messageGroup"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_messagePrompt"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_messageField"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_logLabel"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_maximumLines"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
