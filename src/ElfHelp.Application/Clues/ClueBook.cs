using ElfHelp.Domain.Clues;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Clues
{
    public sealed class ClueBook : IClueBook
    {
        public IReadOnlyList<Clue> All => ClueCatalogue.All;

        public IReadOnlyList<Clue> Found(StoryState state) => [.. All.Where(clue => state.Clues.Contains(clue.Id))];

        public ClueCount Count(StoryState state, ClueCategory? category = null)
        {
            Clue[] wanted = [.. All.Where(clue => category is null || clue.Category == category)];
            return new ClueCount(wanted.Count(clue => state.Clues.Contains(clue.Id)), wanted.Length);
        }

        public bool HasEveryEssentialClue(StoryState state) =>
            All.Where(clue => clue.IsEssential).All(clue => state.Clues.Contains(clue.Id));
    }
}
