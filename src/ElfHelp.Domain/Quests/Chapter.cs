using ElfHelp.Domain.Dialogue;

namespace ElfHelp.Domain.Quests
{
    public sealed record Chapter(int Number, string Title, Quest Quest, IReadOnlyList<Conversation> Conversations)
    {
        // Read out when the chapter is complete.
        public string Ending { get; init; } = string.Empty;

        public Conversation Conversation(string id) => Conversations.Single(conversation => conversation.Id == id);
    }
}
