using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class TrailPuzzleTests
    {
        private readonly TrailPuzzle puzzle = (TrailPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Trails);

        [Fact]
        public void Match_EveryTrailToItsMaker_SolvesItAsTheLastHintSays()
        {
            List<string> names = [];
            for (int trail = 0; trail < puzzle.Trails.Count; trail++)
            {
                int maker = puzzle.Herd.ToList().FindIndex(reindeer => reindeer.Trail == puzzle.Trails[trail]);
                puzzle.Match(trail, maker);
                names.Add(puzzle.Herd[maker].Name);
            }

            Assert.True(puzzle.IsSolved);
            Assert.EndsWith(string.Join(", ", names) + ".", puzzle.Hint(TimeSpan.FromMinutes(5)).Text);
        }

        [Fact]
        public void Match_AllNamedButWrong_SaysHowManyAreRight()
        {
            for (int trail = 0; trail < puzzle.Trails.Count; trail++)
            {
                puzzle.Match(trail, trail);
            }

            Assert.Equal(PuzzleOutcome.WrongWay, puzzle.Feedback.Outcome);
            Assert.False(puzzle.IsSolved);
        }

        [Fact]
        public void Match_AReindeerUsedAlready_MovesToTheNewTrail()
        {
            puzzle.Match(0, 2);

            puzzle.Match(1, 2);

            Assert.Null(puzzle.OwnerOf(0));
            Assert.Equal("Clover", puzzle.OwnerOf(1)?.Name);
        }

        [Fact]
        public void Reset_PartWay_RubsOutTheNames()
        {
            puzzle.Match(0, 2);

            puzzle.Reset();

            Assert.False(puzzle.IsUsed(2));
        }
    }
}
