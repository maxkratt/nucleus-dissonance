#if NUCLEUS_DISSONANCE
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo.Editor
{
    /// <summary>
    /// Draws the inspector of <see cref="NucleusDemoSpeakingIndicator"/>.
    /// </summary>
    [CustomEditor(typeof(NucleusDemoSpeakingIndicator))]
    public class SpeakingIndicatorEditor : UnityEditor.Editor
    {
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            // Nucleus's own script row adds a second help button that ignores HelpURL, so the row is drawn here.
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_player"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_indicatorRenderer"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_speakingColor"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
