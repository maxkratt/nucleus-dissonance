#if NUCLEUS_DISSONANCE
using System.Runtime.CompilerServices;
using Nucleus.Serializers;

// The tests build peers from a bare connection id, which the public constructor does not allow.
[assembly: InternalsVisibleTo("Nucleus.Integrations.DissonanceVoice.Tests")]

// Bundle 0 is the default for a game's main assembly, and the Unity integration uses the ids just below the framework's.
// This package uses offsets 510 to 519, after the Unity Transport block of 500 to 509.
// Ids this close to the top cost no more on the wire than small ones.
[assembly: NetworkBundle((ushort)(NetworkTypeRegistry.FrameworkBundleId - 510))]
#endif
