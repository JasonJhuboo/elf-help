using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Story;

namespace ElfHelp.Domain.Quests
{
    // Something extra to find. Its conversation shares its id and raises a flag of that id when done.
    public sealed record Discovery(string Id, StoryCondition AvailableWhen, Conversation Conversation)
    {
        public bool IsAvailableTo(StoryState state) => AvailableWhen.IsMetBy(state) && !state.Flags.Contains(Id);
    }
}
