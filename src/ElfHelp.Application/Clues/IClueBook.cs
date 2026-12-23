using ElfHelp.Domain.Clues;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Clues
{
    public interface IClueBook
    {
        IReadOnlyList<Clue> All { get; }

        IReadOnlyList<Clue> Found(StoryState state);

        ClueCount Count(StoryState state, ClueCategory? category = null);

        bool HasEveryEssentialClue(StoryState state);
    }
}
