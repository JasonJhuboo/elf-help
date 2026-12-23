using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class MeasurePuzzleTests
    {
        private const int Big = 0;
        private const int Small = 1;

        private readonly MeasurePuzzle puzzle = (MeasurePuzzle)new PuzzleCatalogue().Create(PuzzleIds.Milk);

        [Fact]
        public void Moves_FollowingTheClearestHint_MeasureExactly()
        {
            puzzle.Fill(Big);
            puzzle.Pour(Big);
            puzzle.Empty(Small);
            puzzle.Pour(Big);
            puzzle.Fill(Big);
            Assert.False(puzzle.IsSolved);

            puzzle.Pour(Big);

            Assert.Equal([4, 3], puzzle.Amounts);
            Assert.Equal(PuzzleOutcome.Solved, puzzle.Feedback.Outcome);
        }

        [Fact]
        public void Pour_IntoAJugWithRoom_KeepsWhatWillNotFit()
        {
            puzzle.Fill(Big);

            puzzle.Pour(Big);

            Assert.Equal([2, 3], puzzle.Amounts);
        }

        [Fact]
        public void Pour_WithNothingToPour_IsNotAllowed()
        {
            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Pour(Small).Outcome);
            Assert.Equal(0, puzzle.Attempts);
        }

        [Fact]
        public void Reset_AfterMoves_EmptiesBothJugs()
        {
            puzzle.Fill(Big);

            puzzle.Reset();

            Assert.Equal([0, 0], puzzle.Amounts);
        }
    }
}
