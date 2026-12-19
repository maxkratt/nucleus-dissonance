#if NUCLEUS_DISSONANCE
using Dissonance.Editor;
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Editor
{
    /// <summary>
    /// Draws Dissonance's broadcast trigger inspector for <see cref="NucleusPushToTalkTrigger"/>, with the push to talk key below it.
    /// </summary>
    [CustomEditor(typeof(NucleusPushToTalkTrigger), editorForChildClasses: true)]
    public class NucleusPushToTalkTriggerEditor : VoiceBroadcastTriggerEditor
    {
        /// <summary>
        /// The serialized property of the <c>_pushToTalkKey</c> field.
        /// </summary>
        /// <remarks>Found on the first draw, not in <c>OnEnable</c>, because the Dissonance editor this derives from can declare its own <c>OnEnable</c>, which one here would hide.</remarks>
        private SerializedProperty _pushToTalkKeySerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();
            _pushToTalkKeySerializedProperty ??= serializedObject.FindProperty("_pushToTalkKey");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Input System", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Push To Talk mode reads the key below and ignores the input axis above.", MessageType.Info);
            EditorGUILayout.PropertyField(_pushToTalkKeySerializedProperty);

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
