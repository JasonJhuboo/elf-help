using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class ReflectionPuzzleTests
    {
        private const string Answer = "PBGGBPBYPPYBGPYYPGBYPPYBPBGGBP";

        private readonly ReflectionPuzzle puzzle = (ReflectionPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Reflections);

        [Fact]
        public void Paint_EveryPaneToMatch_LightsTheWindow()
        {
            PaintAllBut(-1);

            Assert.True(puzzle.IsSolved);
        }

        [Fact]
        public void Map_EverySetOfReflections_HasAFrozenPane()
        {
            int[] corner = [.. Enumerable.Range(0, puzzle.Count).Where(pane => pane % puzzle.Columns < 3 && pane / puzzle.Columns < 3)];

            Assert.All(corner, pane => Assert.Contains(Reflections(pane), puzzle.IsGiven));
        }

        [Fact]
        public void Paint_LastPaneWrong_SaysSoAndCountsATry()
        {
            PaintAllBut(0);

            PuzzleFeedback feedback = puzzle.Paint(0, 'Y');

            Assert.Equal(PuzzleOutcome.WrongWay, feedback.Outcome);
            Assert.Equal(1, puzzle.Attempts);
            Assert.Equal(PuzzleOutcome.Solved, puzzle.Paint(0, 'P').Outcome);
        }

        [Fact]
        public void Paint_AFrozenPane_IsNotAllowed()
        {
            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Paint(4, 'Y').Outcome);
            Assert.Equal('B', puzzle.ColourOf(4));
        }

        [Fact]
        public void Reset_PartWay_KeepsOnlyTheFrozenPanes()
        {
            puzzle.Paint(0, 'P');

            puzzle.Reset();

            Assert.Null(puzzle.ColourOf(0));
            Assert.Equal('B', puzzle.ColourOf(4));
        }

        private void PaintAllBut(int skipped)
        {
            foreach (int pane in Enumerable.Range(0, puzzle.Count).Where(pane => pane != skipped && !puzzle.IsGiven(pane)))
            {
                puzzle.Paint(pane, Answer[pane]);
            }
        }

        private int[] Reflections(int pane)
        {
            int column = pane % puzzle.Columns;
            int row = pane / puzzle.Columns;
            int across = puzzle.Columns - 1 - column;
            int down = puzzle.Rows - 1 - row;
            return [pane, (row * puzzle.Columns) + across, (down * puzzle.Columns) + column, (down * puzzle.Columns) + across];
        }
    }
}
