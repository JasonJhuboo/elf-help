using ElfHelp.Domain.Dialogue;

namespace ElfHelp.Application.Dialogue
{
    public interface IConversationValidator
    {
        // An empty list means the conversation is sound.
        IReadOnlyList<string> Validate(Conversation conversation);
    }
}
