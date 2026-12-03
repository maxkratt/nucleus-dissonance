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
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_speakingDot"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_nameLabel"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_speakingColor"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_silentColor"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
