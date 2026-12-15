#if NUCLEUS_DISSONANCE
using Nucleus.Components;
using Nucleus.Connections;

namespace Nucleus.Integrations.DissonanceVoice
{
    /// <summary>
    /// The replicated half of <see cref="NucleusDissonancePlayer"/>: the name Dissonance knows a player by.
    /// </summary>
    /// <remarks>
    /// Dissonance fixes its local player name when <c>DissonanceComms</c> starts.
    /// A Nucleus connection id only exists after authentication and changes on every reconnect, so it cannot serve as the name.
    /// The server writes the name the controlling client joined the voice session with, and observers receive it, late joiners included.
    /// </remarks>
    public partial class NucleusDissonancePlayerComponent : NetworkComponent, IMemberWriteValidator<string>
    {
        /// <summary>
        /// Raised when members of this component change, in either direction.
        /// </summary>
        public event MembersChangedHandler MembersChanged;
        /// <summary>
        /// Handler for the <see cref="MembersChanged"/> event.
        /// </summary>
        /// <param name="memberFlags">One bit per changed member, or every bit set for a full apply.</param>
        /// <param name="memberChangeDirection">Whether this peer wrote the change or read it from the network.</param>
        public delegate void MembersChangedHandler(ulong memberFlags, MemberChangeDirection memberChangeDirection);

        /// <summary>
        /// The Dissonance player id of the peer that controls this object.
        /// </summary>
        public readonly NetworkMember<string> PlayerId = new();

        /// <inheritdoc/>
        /// <remarks>Declines every write, because only the server sets the id.</remarks>
        public MemberWriteAction ValidateMemberWrite(NetworkMember<string> networkMember, string proposedValue, Connection writingClientConnection) => MemberWriteAction.Decline;

        /// <inheritdoc/>
        public override void OnMembersChanged(ulong memberFlags, MemberChangeDirection memberChangeDirection) => MembersChanged?.Invoke(memberFlags, memberChangeDirection);
    }
}
#endif
