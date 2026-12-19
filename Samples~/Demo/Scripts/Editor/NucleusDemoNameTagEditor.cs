#if NUCLEUS_DISSONANCE
using UnityEditor;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="NucleusDemoNameTag"/>, with the shown name while playing.
    /// </summary>
    [CustomEditor(typeof(NucleusDemoNameTag))]
    public class NucleusDemoNameTagEditor : UnityEditor.Editor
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
        /// The serialized property of the <c>_textMesh</c> field.
        /// </summary>
        private SerializedProperty _textMeshSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_bodyRenderer</c> field.
        /// </summary>
        private SerializedProperty _bodyRendererSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_localColor</c> field.
        /// </summary>
        private SerializedProperty _localColorSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_remoteColor</c> field.
        /// </summary>
        private SerializedProperty _remoteColorSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(_scriptSerializedProperty);

            serializedObject.Update();
            EditorGUILayout.PropertyField(_playerSerializedProperty);
            EditorGUILayout.PropertyField(_textMeshSerializedProperty);
            EditorGUILayout.PropertyField(_bodyRendererSerializedProperty);
            EditorGUILayout.PropertyField(_localColorSerializedProperty);
            EditorGUILayout.PropertyField(_remoteColorSerializedProperty);
            serializedObject.ApplyModifiedProperties();

            if (!Application.isPlaying || _textMeshSerializedProperty.objectReferenceValue is not TextMesh textMesh)
                return;

            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.TextField("Shown Name", textMesh.text);
        }

        /// <summary>
        /// Finds the serialized properties once.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty("m_Script");
            _playerSerializedProperty = serializedObject.FindProperty("_player");
            _textMeshSerializedProperty = serializedObject.FindProperty("_textMesh");
            _bodyRendererSerializedProperty = serializedObject.FindProperty("_bodyRenderer");
            _localColorSerializedProperty = serializedObject.FindProperty("_localColor");
            _remoteColorSerializedProperty = serializedObject.FindProperty("_remoteColor");
        }
    }
}
#endif
