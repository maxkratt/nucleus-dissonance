#if NUCLEUS_DISSONANCE
using Dissonance;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nucleus.Integrations.DissonanceVoice.Samples.Demo
{
    /// <summary>
    /// A <see cref="VoiceBroadcastTrigger"/> whose push to talk reads a key through the Input System.
    /// </summary>
    /// <remarks>
    /// Dissonance's own push to talk calls <c>Input.GetAxis</c>, which throws in a project set to the Input System only. Other activation modes are unchanged.
    /// The key is ignored while a text field has focus, so typing a chat message does not open the microphone.
    /// </remarks>
    [HelpURL("https://github.com/maxkratt/nucleus-dissonance/blob/master/Samples~/Demo/README.md")]
    public class NucleusDemoPushToTalkTrigger : VoiceBroadcastTrigger
    {
        /// <summary>
        /// The key held to talk while the trigger is in push to talk mode.
        /// </summary>
        [SerializeField]
        [Tooltip("The key held to talk while the activation mode is Push To Talk.")]
        private Key _pushToTalkKey = Key.V;

        /// <inheritdoc/>
        protected override bool IsUserActivated()
        {
            if (Mode is not CommActivationMode.PushToTalk)
                return base.IsUserActivated();

            Keyboard keyboard = Keyboard.current;

            return keyboard is not null && keyboard[_pushToTalkKey].isPressed && !NucleusDemoInput.IsTyping();
        }
    }
}
#endif
