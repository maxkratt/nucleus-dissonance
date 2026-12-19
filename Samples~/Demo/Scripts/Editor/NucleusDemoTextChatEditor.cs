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
        /// <summary>
        /// The serialized property of the script reference.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_nucleusCommsNetwork</c> field.
        /// </summary>
        private SerializedProperty _nucleusCommsNetworkSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_channels</c> field.
        /// </summary>
        private SerializedProperty _channelsSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_messageGroup</c> field.
        /// </summary>
        private SerializedProperty _messageGroupSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_messagePrompt</c> field.
        /// </summary>
        private SerializedProperty _messagePromptSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_messageField</c> field.
        /// </summary>
        private SerializedProperty _messageFieldSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_logLabel</c> field.
        /// </summary>
        private SerializedProperty _logLabelSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_maximumLines</c> field.
        /// </summary>
        private SerializedProperty _maximumLinesSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(_scriptSerializedProperty);

            serializedObject.Update();
            EditorGUILayout.PropertyField(_nucleusCommsNetworkSerializedProperty);
            EditorGUILayout.PropertyField(_channelsSerializedProperty);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Canvas", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_messageGroupSerializedProperty);
            EditorGUILayout.PropertyField(_messagePromptSerializedProperty);
            EditorGUILayout.PropertyField(_messageFieldSerializedProperty);
            EditorGUILayout.PropertyField(_logLabelSerializedProperty);
            EditorGUILayout.PropertyField(_maximumLinesSerializedProperty);
            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Finds the serialized properties once.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty("m_Script");
            _nucleusCommsNetworkSerializedProperty = serializedObject.FindProperty("_nucleusCommsNetwork");
            _channelsSerializedProperty = serializedObject.FindProperty("_channels");
            _messageGroupSerializedProperty = serializedObject.FindProperty("_messageGroup");
            _messagePromptSerializedProperty = serializedObject.FindProperty("_messagePrompt");
            _messageFieldSerializedProperty = serializedObject.FindProperty("_messageField");
            _logLabelSerializedProperty = serializedObject.FindProperty("_logLabel");
            _maximumLinesSerializedProperty = serializedObject.FindProperty("_maximumLines");
        }
    }
}
#endif
