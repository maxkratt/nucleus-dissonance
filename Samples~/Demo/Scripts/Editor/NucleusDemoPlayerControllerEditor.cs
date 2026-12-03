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
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            // Nucleus's own script row adds a second help button that ignores HelpURL, so the row is drawn here.
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_moveSpeed"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_groundOffset"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_respawnHeight"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_respawnPosition"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
