#if NUCLEUS_DISSONANCE
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="NucleusDemoSpeakingIndicator"/>.
    /// </summary>
    [CustomEditor(typeof(NucleusDemoSpeakingIndicator))]
    public class NucleusDemoSpeakingIndicatorEditor : UnityEditor.Editor
    {
        /// <summary>
        /// The serialized property of the script reference.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_player</c> field.
        /// </summary>
        private SerializedProperty _playerSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_speakingIcon</c> field.
        /// </summary>
        private SerializedProperty _speakingIconSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            // Nucleus's own script row adds a second help button that ignores HelpURL, so the row is drawn here.
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(_scriptSerializedProperty);

            serializedObject.Update();
            EditorGUILayout.PropertyField(_playerSerializedProperty);
            EditorGUILayout.PropertyField(_speakingIconSerializedProperty);
            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Finds the serialized properties once.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty("m_Script");
            _playerSerializedProperty = serializedObject.FindProperty("_player");
            _speakingIconSerializedProperty = serializedObject.FindProperty("_speakingIcon");
        }
    }
}
#endif
