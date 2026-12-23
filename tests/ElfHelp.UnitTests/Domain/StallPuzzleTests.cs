using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class StallPuzzleTests
    {
        private static readonly (int From, int To)[] Answer =
            [(1, 4), (2, 4), (0, 2), (3, 0), (3, 1), (2, 3), (2, 3), (0, 2), (0, 2), (1, 0), (1, 0), (1, 4)];

        private readonly StallPuzzle puzzle = (StallPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Stalls);

        [Fact]
        public void Move_TheShortestWay_BringsEveryHerdTogether()
        {
            Assert.All(Answer, move => Assert.NotEqual(PuzzleOutcome.NotAllowed, puzzle.Move(move.From, move.To).Outcome));

            Assert.True(puzzle.IsSolved);
            Assert.Equal(Answer.Length, puzzle.Attempts);
        }

        [Theory]
        [InlineData(4, 0, "There's nobody in that stall.")]
        [InlineData(0, 1, "That stall is full.")]
        public void Move_NotPossible_SaysWhyAndDoesNotCount(int from, int to, string expected)
        {
            PuzzleFeedback feedback = puzzle.Move(from, to);

            Assert.Equal(PuzzleOutcome.NotAllowed, feedback.Outcome);
            Assert.Equal(expected, feedback.Message);
            Assert.Equal(0, puzzle.Attempts);
        }

        [Fact]
        public void Move_BehindADifferentScarf_IsRefused()
        {
            puzzle.Move(1, 4);

            PuzzleFeedback feedback = puzzle.Move(0, 4);

            Assert.Equal(PuzzleOutcome.NotAllowed, feedback.Outcome);
            Assert.Equal("Y", puzzle.Stalls[4]);
        }

        [Fact]
        public void Reset_PartWay_PutsEveryoneBack()
        {
            string[] before = [.. puzzle.Stalls];
            puzzle.Move(1, 4);

            puzzle.Reset();

            Assert.Equal(before, puzzle.Stalls);
        }
    }
}
