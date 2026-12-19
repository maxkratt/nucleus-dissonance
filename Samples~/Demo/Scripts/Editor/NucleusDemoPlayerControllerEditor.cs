#if NUCLEUS_DISSONANCE
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="NucleusDemoPlayerController"/>.
    /// </summary>
    [CustomEditor(typeof(NucleusDemoPlayerController))]
    public class NucleusDemoPlayerControllerEditor : UnityEditor.Editor
    {
        /// <summary>
        /// The serialized property of the script reference.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_moveSpeed</c> field.
        /// </summary>
        private SerializedProperty _moveSpeedSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_groundOffset</c> field.
        /// </summary>
        private SerializedProperty _groundOffsetSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_respawnHeight</c> field.
        /// </summary>
        private SerializedProperty _respawnHeightSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_respawnPosition</c> field.
        /// </summary>
        private SerializedProperty _respawnPositionSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            // Nucleus's own script row adds a second help button that ignores HelpURL, so the row is drawn here.
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(_scriptSerializedProperty);

            serializedObject.Update();
            EditorGUILayout.PropertyField(_moveSpeedSerializedProperty);
            EditorGUILayout.PropertyField(_groundOffsetSerializedProperty);
            EditorGUILayout.PropertyField(_respawnHeightSerializedProperty);
            EditorGUILayout.PropertyField(_respawnPositionSerializedProperty);
            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Finds the serialized properties once.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty("m_Script");
            _moveSpeedSerializedProperty = serializedObject.FindProperty("_moveSpeed");
            _groundOffsetSerializedProperty = serializedObject.FindProperty("_groundOffset");
            _respawnHeightSerializedProperty = serializedObject.FindProperty("_respawnHeight");
            _respawnPositionSerializedProperty = serializedObject.FindProperty("_respawnPosition");
        }
    }
}
#endif
