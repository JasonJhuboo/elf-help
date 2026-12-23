using ElfHelp.Domain.Story;

namespace ElfHelp.Domain.Dialogue
{
    // Speaker and Text may contain {name}, which stands for the elf's name.
    public sealed record DialogueLine(string Speaker, Mood Mood, string Text);

    // A null NextId ends the conversation.
    public sealed record DialogueChoice(string Text, string? NextId = null)
    {
        public StoryCondition? Condition { get; init; }

        public IReadOnlyList<StoryEffect> Effects { get; init; } = [];
    }

    // Effects happen as the line appears. NextId is followed when no choice is on offer.
    public sealed record DialogueNode(string Id, DialogueLine Line, string? NextId = null)
    {
        public IReadOnlyList<DialogueChoice> Choices { get; init; } = [];

        public IReadOnlyList<StoryEffect> Effects { get; init; } = [];
    }

    public sealed record Conversation(string Id, string StartId, IReadOnlyList<DialogueNode> Nodes);
}
