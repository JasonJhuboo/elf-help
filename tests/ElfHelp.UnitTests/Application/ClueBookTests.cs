using ElfHelp.Application.Clues;
using ElfHelp.Domain.Clues;
using ElfHelp.Domain.Story;

namespace ElfHelp.UnitTests.Application
{
    public sealed class ClueBookTests
    {
        private readonly ClueBook book = new ClueBook();

        [Fact]
        public void All_Catalogue_HoldsSixteenDistinctClues()
        {
            Assert.Equal(16, book.All.Select(clue => clue.Id).Distinct().Count());
            Assert.Equal(5, book.All.Count(clue => clue.IsEssential));
        }

        [Fact]
        public void Count_OneCluePickedUp_IsCountedInItsCategory()
        {
            StoryState state = StoryState.NewGame(null).Apply([new FindClue(ClueIds.OwlFlight)]);

            Assert.Equal(new ClueCount(1, 16), book.Count(state));
            Assert.Equal(new ClueCount(1, 4), book.Count(state, ClueCategory.RedHerring));
            Assert.Equal(new ClueCount(0, 9), book.Count(state, ClueCategory.Evidence));
            Assert.Equal(ClueIds.OwlFlight, Assert.Single(book.Found(state)).Id);
        }

        [Fact]
        public void HasEveryEssentialClue_OnlyOnceAllAreFound_IsTrue()
        {
            StoryState none = StoryState.NewGame(null);
            StoryState all = none.Apply(book.All.Where(clue => clue.IsEssential).Select(clue => new FindClue(clue.Id)));

            Assert.False(book.HasEveryEssentialClue(none));
            Assert.True(book.HasEveryEssentialClue(all));
        }
    }
}
