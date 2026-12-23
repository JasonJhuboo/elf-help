using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class TrackPuzzleTests
    {
        // How each piece lies when the line is mended, in the order the pieces are kept.
        private static readonly int[] Answer = [2, 0, 3, 2, 0, 3, 1, 3, 1, 0, 1, 1, 3, 2, 0, 0, 0];

        private readonly TrackPuzzle puzzle = (TrackPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Track);

        [Fact]
        public void Turn_EveryPieceTheRightWay_LetsTheCartOutOverAllOfThem()
        {
            Assert.False(puzzle.IsSolved);

            MendTheLine();

            Assert.True(puzzle.IsSolved);
            Assert.All(puzzle.Pieces, piece => Assert.True(puzzle.IsJoined(piece.Place)));
        }

        [Fact]
        public void Turn_OnePiece_TurnsItAQuarterAndSaysHowFarTheCartGoes()
        {
            int before = puzzle.Pieces[0].Turns;

            PuzzleFeedback feedback = puzzle.Turn(0);

            Assert.Equal((before + 1) % 4, puzzle.Pieces[0].Turns);
            Assert.Equal(PuzzleOutcome.Progress, feedback.Outcome);
        }

        [Fact]
        public void Turn_AfterItIsMended_ChangesNothing()
        {
            MendTheLine();
            TrackPiece[] mended = [.. puzzle.Pieces];

            puzzle.Turn(0);

            Assert.Equal(mended, puzzle.Pieces);
        }

        [Fact]
        public void Reset_PartWay_TurnsThePiecesBack()
        {
            TrackPiece[] before = [.. puzzle.Pieces];
            puzzle.Turn(3);

            puzzle.Reset();

            Assert.Equal(before, puzzle.Pieces);
            Assert.Equal(PuzzleOutcome.Ready, puzzle.Feedback.Outcome);
        }

        private void MendTheLine()
        {
            for (int piece = 0; piece < Answer.Length; piece++)
            {
                while (!puzzle.IsSolved && !LiesRight(puzzle.Pieces[piece], Answer[piece]))
                {
                    puzzle.Turn(piece);
                }
            }
        }

        // A straight looks the same after half a turn.
        private static bool LiesRight(TrackPiece piece, int wanted) => piece.IsBend ? piece.Turns == wanted : piece.Turns % 2 == wanted % 2;
    }
}
