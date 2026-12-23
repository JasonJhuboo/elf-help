using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class TornNotePuzzleTests
    {
        private readonly TornNotePuzzle puzzle = (TornNotePuzzle)new PuzzleCatalogue().Create(PuzzleIds.Note);

        [Fact]
        public void Pieces_AtTheStart_AreSixAndAllOutOfPlace()
        {
            Assert.Equal((3, 2), (puzzle.Columns, puzzle.Rows));
            Assert.Equal(Enumerable.Range(0, 6), puzzle.Pieces.Select(piece => piece.Home).Order());
            Assert.DoesNotContain(true, Enumerable.Range(0, 6).Select(puzzle.IsInPlace));
            Assert.False(puzzle.IsSolved);
        }

        [Fact]
        public void SwapAndTurn_EveryPieceHomeAndUpright_SolvesIt()
        {
            Solve();

            Assert.True(puzzle.IsSolved);
            Assert.Equal(PuzzleOutcome.Solved, puzzle.Feedback.Outcome);
        }

        [Fact]
        public void Turn_FourTimes_ComesRoundAgainAndCountsTries()
        {
            NotePiece before = puzzle.Pieces[0];

            for (int turn = 0; turn < 4; turn++)
            {
                puzzle.Turn(0);
            }

            Assert.Equal(before, puzzle.Pieces[0]);
            Assert.Equal(4, puzzle.Attempts);
            Assert.Equal("0 of 6 pieces are in place.", puzzle.Feedback.Message);
        }

        [Fact]
        public void SwapAndTurn_AfterSolving_ChangeNothing()
        {
            Solve();
            int tries = puzzle.Attempts;

            puzzle.Swap(0, 1);
            puzzle.Turn(0);

            Assert.True(puzzle.IsInPlace(0));
            Assert.Equal(tries, puzzle.Attempts);
        }

        [Fact]
        public void Reset_AfterSolving_TearsItUpAgainAndKeepsTheHints()
        {
            Solve();
            int level = puzzle.Hint(TimeSpan.Zero).Level;

            puzzle.Reset();

            Assert.False(puzzle.IsSolved);
            Assert.Equal(level, puzzle.Hint(TimeSpan.Zero).Level);
        }

        private void Solve()
        {
            for (int place = 0; place < puzzle.Pieces.Count; place++)
            {
                puzzle.Swap(place, puzzle.Pieces.Select(piece => piece.Home).ToList().IndexOf(place));
                while (!puzzle.IsInPlace(place))
                {
                    puzzle.Turn(place);
                }
            }
        }
    }
}
