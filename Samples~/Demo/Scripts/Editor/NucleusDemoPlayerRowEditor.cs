#if NUCLEUS_DISSONANCE
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="NucleusDemoPlayerRow"/>.
    /// </summary>
    [CustomEditor(typeof(NucleusDemoPlayerRow))]
    public class NucleusDemoPlayerRowEditor : UnityEditor.Editor
    {
        /// <summary>
        /// The serialized property of the script reference.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_speakingDot</c> field.
        /// </summary>
        private SerializedProperty _speakingDotSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_nameLabel</c> field.
        /// </summary>
        private SerializedProperty _nameLabelSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_speakingColor</c> field.
        /// </summary>
        private SerializedProperty _speakingColorSerializedProperty;

        /// <summary>
        /// The serialized property of the <c>_silentColor</c> field.
        /// </summary>
        private SerializedProperty _silentColorSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(_scriptSerializedProperty);

            serializedObject.Update();
            EditorGUILayout.PropertyField(_speakingDotSerializedProperty);
            EditorGUILayout.PropertyField(_nameLabelSerializedProperty);
            EditorGUILayout.PropertyField(_speakingColorSerializedProperty);
            EditorGUILayout.PropertyField(_silentColorSerializedProperty);
            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Finds the serialized properties once.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty("m_Script");
            _speakingDotSerializedProperty = serializedObject.FindProperty("_speakingDot");
            _nameLabelSerializedProperty = serializedObject.FindProperty("_nameLabel");
            _speakingColorSerializedProperty = serializedObject.FindProperty("_speakingColor");
            _silentColorSerializedProperty = serializedObject.FindProperty("_silentColor");
        }
    }
}
#endif
