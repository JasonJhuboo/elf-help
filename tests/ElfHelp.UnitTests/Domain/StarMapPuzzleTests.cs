using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class StarMapPuzzleTests
    {
        // What the last hint says, counting from 0.
        private static readonly int[] Answer = [7, 6, 9, 10, 6, 5, 10, 8, 5, 0, 1, 2, 3, 0, 4, 5];

        private readonly StarMapPuzzle puzzle = (StarMapPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Stars);

        [Fact]
        public void Pick_TheHintedWay_DrawsTheReindeer()
        {
            foreach (int star in Answer)
            {
                Assert.False(puzzle.IsSolved);
                puzzle.Pick(star);
            }

            Assert.True(puzzle.IsSolved);
            Assert.All(puzzle.Lines, line => Assert.True(puzzle.IsDrawn(line)));
        }

        [Fact]
        public void Pick_AStarWithNoLineToIt_IsNotAllowed()
        {
            puzzle.Pick(7);

            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Pick(1).Outcome);
            Assert.Equal(7, puzzle.Pencil);
        }

        [Fact]
        public void Pick_BackAlongADrawnLine_IsNotAllowed()
        {
            puzzle.Pick(1);
            puzzle.Pick(2);

            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Pick(1).Outcome);
        }

        [Fact]
        public void Pick_IntoADeadEnd_SaysSoAndCountsATry()
        {
            puzzle.Pick(6);

            PuzzleFeedback feedback = puzzle.Pick(7);

            Assert.Equal(PuzzleOutcome.WrongWay, feedback.Outcome);
            Assert.Equal(1, puzzle.Attempts);
        }

        [Fact]
        public void StepBack_AfterALine_RubsItOut()
        {
            puzzle.Pick(7);
            puzzle.Pick(6);

            puzzle.StepBack();

            Assert.Equal(7, puzzle.Pencil);
            Assert.DoesNotContain(puzzle.Lines, puzzle.IsDrawn);
        }

        [Fact]
        public void Reset_PartWay_RubsEverythingOut()
        {
            puzzle.Pick(7);
            puzzle.Pick(6);

            puzzle.Reset();

            Assert.Null(puzzle.Pencil);
            Assert.DoesNotContain(puzzle.Lines, puzzle.IsDrawn);
        }
    }
}
