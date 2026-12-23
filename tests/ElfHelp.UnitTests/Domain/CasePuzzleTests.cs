using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class CasePuzzleTests
    {
        private readonly CasePuzzle puzzle = (CasePuzzle)new PuzzleCatalogue().Create(PuzzleIds.Case);

        [Fact]
        public void Name_TheCulpritOnceEveryClueIsPinned_Solves()
        {
            PinAll();

            puzzle.Name(puzzle.Suspects.Single(suspect => suspect.IsCulprit));

            Assert.True(puzzle.IsSolved);
        }

        [Fact]
        public void Name_BeforeTheCluesArePinned_DoesNothing()
        {
            puzzle.Name(puzzle.Suspects.Single(suspect => suspect.IsCulprit));

            Assert.False(puzzle.IsSolved);
        }

        [Fact]
        public void Name_AnybodyElse_SaysWhyItWasNotThem()
        {
            PinAll();

            Assert.All(puzzle.Suspects.Where(suspect => !suspect.IsCulprit), suspect =>
                Assert.Equal(new PuzzleFeedback(PuzzleOutcome.WrongWay, suspect.Reason!), puzzle.Name(suspect)));
            Assert.Equal(puzzle.Suspects.Count - 1, puzzle.Attempts);
        }

        [Fact]
        public void Pin_AClueWithAnotherStory_LeavesItOffAndExplains()
        {
            CaseClue explained = puzzle.Clues.First(clue => !clue.IsFromDriver);

            PuzzleFeedback feedback = puzzle.Pin(explained);

            Assert.Equal(explained.Reason, feedback.Message);
            Assert.False(puzzle.IsPinned(explained));
        }

        [Fact]
        public void Reset_AfterPinning_TakesTheCluesDown()
        {
            PinAll();

            puzzle.Reset();

            Assert.False(puzzle.IsReadyToName);
        }

        private void PinAll()
        {
            foreach (CaseClue clue in puzzle.Clues.Where(clue => clue.IsFromDriver))
            {
                puzzle.Pin(clue);
            }
        }
    }
}
