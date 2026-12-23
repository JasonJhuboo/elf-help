using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Dialogue
{
    // What to show now, with {name} filled in. Choices holds only those on offer. SpeakerId stays the same whatever the elf is called.
    public sealed record DialogueView(string SpeakerId, string Speaker, Mood Mood, string Text, IReadOnlyList<string> Choices);

    public interface IConversationSession
    {
        // Null once the conversation has ended.
        DialogueView? Current { get; }

        // The story including everything this conversation has done so far.
        StoryState State { get; }

        // Does nothing while there are choices to pick from.
        void Advance();

        // Index into Current.Choices.
        void Choose(int index);
    }
}
