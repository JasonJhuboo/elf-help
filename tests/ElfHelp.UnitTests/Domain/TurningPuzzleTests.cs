using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class TurningPuzzleTests
    {
        private readonly TurningPuzzle puzzle = (TurningPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Turning);

        [Fact]
        public void Turn_TheHintedWay_DropsTheKeyIntoTheKeyhole()
        {
            foreach (char turn in "LLRRRRLRLRR")
            {
                Assert.False(puzzle.IsSolved);
                puzzle.Turn(turn == 'R');
            }

            Assert.True(puzzle.IsSolved);
            Assert.Equal(puzzle.Keyhole, puzzle.Key);
        }

        [Fact]
        public void Turn_Clockwise_DropsTheKeyTowardsTheRightOfTheMap()
        {
            TurningPuzzle open = new TurningPuzzle("open", "Open", ["G..", "...", "K.."], new HintLadder(1, "a", "b", "c"));

            open.Turn(true);

            Assert.Equal(new PathPlace(2, 2), open.Key);
            Assert.Equal(1, open.Turns);
        }

        [Fact]
        public void Reset_PartWay_PutsTheKeyAndTheGlobeBack()
        {
            PathPlace before = puzzle.Key;
            puzzle.Turn(false);

            puzzle.Reset();

            Assert.Equal(before, puzzle.Key);
            Assert.Equal(0, puzzle.Turns);
        }
    }
}
