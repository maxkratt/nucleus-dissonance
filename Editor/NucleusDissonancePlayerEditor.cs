#if NUCLEUS_DISSONANCE
using Dissonance.Editor;
using UnityEditor;

namespace Nucleus.Integrations.DissonanceVoice.Editor
{
    /// <summary>
    /// Draws the Dissonance readout of a <see cref="NucleusDissonancePlayer"/> while playing: its player id, its type and whether it is tracking.
    /// </summary>
    [CustomEditor(typeof(NucleusDissonancePlayer))]
    public sealed class NucleusDissonancePlayerEditor : BaseIDissonancePlayerEditor { }
}
#endif
