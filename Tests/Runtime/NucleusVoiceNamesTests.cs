#if NUCLEUS_DISSONANCE
using NUnit.Framework;

namespace Nucleus.Integrations.DissonanceVoice.Tests
{
    /// <summary>
    /// Checks which connection holds each player name.
    /// </summary>
    public class NucleusVoiceNamesTests
    {
        /// <summary>
        /// A connection holds no name until it joins and after it leaves.
        /// </summary>
        [Test]
        public void Name_IsHeldFromJoinToLeave()
        {
            NucleusVoiceNames names = new();

            Assert.IsNull(names.GetOrNull(connectionId: 1));

            names.Set(connectionId: 1, "first");
            Assert.AreEqual("first", names.GetOrNull(connectionId: 1));

            Assert.IsTrue(names.Remove(connectionId: 1));
            Assert.IsNull(names.GetOrNull(connectionId: 1));
            Assert.IsFalse(names.Remove(connectionId: 1));
        }

        /// <summary>
        /// A name moves to the last connection that joined with it.
        /// </summary>
        [Test]
        public void SharedName_MovesToLastConnection()
        {
            NucleusVoiceNames names = new();

            names.Set(connectionId: 1, "first");
            names.Set(connectionId: 2, "first");

            Assert.IsNull(names.GetOrNull(connectionId: 1));
            Assert.AreEqual("first", names.GetOrNull(connectionId: 2));
        }

        /// <summary>
        /// A connection that joins again under another name holds only the new one.
        /// </summary>
        [Test]
        public void NewName_ReplacesOldName()
        {
            NucleusVoiceNames names = new();

            names.Set(connectionId: 1, "first");
            names.Set(connectionId: 1, "second");

            Assert.AreEqual("second", names.GetOrNull(connectionId: 1));
        }
    }
}
#endif
