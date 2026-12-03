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
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_player"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_textMesh"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_bodyRenderer"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_localColor"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_remoteColor"));
            serializedObject.ApplyModifiedProperties();

            if (!Application.isPlaying || serializedObject.FindProperty("_textMesh").objectReferenceValue is not TextMesh textMesh)
                return;

            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.TextField("Shown Name", textMesh.text);
        }
    }
}
#endif
