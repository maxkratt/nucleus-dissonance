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
        /// <summary>
        /// The serialized property of the script reference.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_unityTransportManager</c> field.
        /// </summary>
        private SerializedProperty _unityTransportManagerSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_synapseTransport</c> field.
        /// </summary>
        private SerializedProperty _synapseTransportSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_nucleusCommsNetwork</c> field.
        /// </summary>
        private SerializedProperty _nucleusCommsNetworkSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_statusLabel</c> field.
        /// </summary>
        private SerializedProperty _statusLabelSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_modeLabel</c> field.
        /// </summary>
        private SerializedProperty _modeLabelSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_startGroup</c> field.
        /// </summary>
        private SerializedProperty _startGroupSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_sessionGroup</c> field.
        /// </summary>
        private SerializedProperty _sessionGroupSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_addressField</c> field.
        /// </summary>
        private SerializedProperty _addressFieldSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_portField</c> field.
        /// </summary>
        private SerializedProperty _portFieldSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_hostButton</c> field.
        /// </summary>
        private SerializedProperty _hostButtonSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_joinButton</c> field.
        /// </summary>
        private SerializedProperty _joinButtonSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_serverButton</c> field.
        /// </summary>
        private SerializedProperty _serverButtonSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_leaveButton</c> field.
        /// </summary>
        private SerializedProperty _leaveButtonSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_leaveButtonLabel</c> field.
        /// </summary>
        private SerializedProperty _leaveButtonLabelSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_playerListHeader</c> field.
        /// </summary>
        private SerializedProperty _playerListHeaderSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_playerRowTemplate</c> field.
        /// </summary>
        private SerializedProperty _playerRowTemplateSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_pushToTalkTrigger</c> field.
        /// </summary>
        private SerializedProperty _pushToTalkTriggerSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_voiceActivationToggle</c> field.
        /// </summary>
        private SerializedProperty _voiceActivationToggleSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            // Nucleus's own script row adds a second help button that ignores HelpURL, so the row is drawn here.
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(_scriptSerializedProperty);

            serializedObject.Update();

            EditorGUILayout.PropertyField(_unityTransportManagerSerializedProperty);
            EditorGUILayout.PropertyField(_synapseTransportSerializedProperty);
            EditorGUILayout.PropertyField(_nucleusCommsNetworkSerializedProperty);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Canvas", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_statusLabelSerializedProperty);
            EditorGUILayout.PropertyField(_modeLabelSerializedProperty);
            EditorGUILayout.PropertyField(_startGroupSerializedProperty);
            EditorGUILayout.PropertyField(_sessionGroupSerializedProperty);
            EditorGUILayout.PropertyField(_addressFieldSerializedProperty);
            EditorGUILayout.PropertyField(_portFieldSerializedProperty);
            EditorGUILayout.PropertyField(_hostButtonSerializedProperty);
            EditorGUILayout.PropertyField(_joinButtonSerializedProperty);
            EditorGUILayout.PropertyField(_serverButtonSerializedProperty);
            EditorGUILayout.PropertyField(_leaveButtonSerializedProperty);
            EditorGUILayout.PropertyField(_leaveButtonLabelSerializedProperty);
            EditorGUILayout.PropertyField(_playerListHeaderSerializedProperty);
            EditorGUILayout.PropertyField(_playerRowTemplateSerializedProperty);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Global Chat", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_pushToTalkTriggerSerializedProperty);

            using (new EditorGUI.IndentLevelScope())
            {
                if (_pushToTalkTriggerSerializedProperty.objectReferenceValue != null)
                    EditorGUILayout.PropertyField(_voiceActivationToggleSerializedProperty);
            }

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Finds the serialized properties once.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty("m_Script");
            _unityTransportManagerSerializedProperty = serializedObject.FindProperty("_unityTransportManager");
            _synapseTransportSerializedProperty = serializedObject.FindProperty("_synapseTransport");
            _nucleusCommsNetworkSerializedProperty = serializedObject.FindProperty("_nucleusCommsNetwork");
            _statusLabelSerializedProperty = serializedObject.FindProperty("_statusLabel");
            _modeLabelSerializedProperty = serializedObject.FindProperty("_modeLabel");
            _startGroupSerializedProperty = serializedObject.FindProperty("_startGroup");
            _sessionGroupSerializedProperty = serializedObject.FindProperty("_sessionGroup");
            _addressFieldSerializedProperty = serializedObject.FindProperty("_addressField");
            _portFieldSerializedProperty = serializedObject.FindProperty("_portField");
            _hostButtonSerializedProperty = serializedObject.FindProperty("_hostButton");
            _joinButtonSerializedProperty = serializedObject.FindProperty("_joinButton");
            _serverButtonSerializedProperty = serializedObject.FindProperty("_serverButton");
            _leaveButtonSerializedProperty = serializedObject.FindProperty("_leaveButton");
            _leaveButtonLabelSerializedProperty = serializedObject.FindProperty("_leaveButtonLabel");
            _playerListHeaderSerializedProperty = serializedObject.FindProperty("_playerListHeader");
            _playerRowTemplateSerializedProperty = serializedObject.FindProperty("_playerRowTemplate");
            _pushToTalkTriggerSerializedProperty = serializedObject.FindProperty("_pushToTalkTrigger");
            _voiceActivationToggleSerializedProperty = serializedObject.FindProperty("_voiceActivationToggle");
        }
    }
}
#endif
