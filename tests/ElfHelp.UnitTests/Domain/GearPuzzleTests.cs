using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class GearPuzzleTests
    {
        private readonly GearPuzzle puzzle = (GearPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Gears);

        [Fact]
        public void Place_ThreeGearsAlongTheMiddle_SolvesIt()
        {
            puzzle.Place("a", GearSize.Small);
            puzzle.Place("b", GearSize.Medium);

            PuzzleFeedback feedback = puzzle.Place("c", GearSize.Small);

            Assert.Equal(PuzzleOutcome.Solved, feedback.Outcome);
            Assert.True(puzzle.IsSolved);
            Assert.Equal(Spin.Anticlockwise, puzzle.SpinOf("a"));
            Assert.Equal(Spin.Clockwise, puzzle.SpinOf("machine"));
        }

        [Fact]
        public void Place_TwoBigGearsOverTheTop_TurnsTheMachineBackwards()
        {
            puzzle.Place("d", GearSize.Large);

            Assert.Equal(PuzzleOutcome.WrongWay, puzzle.Place("e", GearSize.Large).Outcome);
            Assert.False(puzzle.IsSolved);
        }

        [Fact]
        public void Place_GearThatDoesNotReach_ReportsProgress()
        {
            Assert.Equal(PuzzleOutcome.Progress, puzzle.Place("a", GearSize.Small).Outcome);
            Assert.Equal(Spin.Still, puzzle.SpinOf("machine"));
        }

        [Fact]
        public void Place_GearTooBigForThePeg_IsRefused()
        {
            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Place("a", GearSize.Large).Outcome);
            Assert.Empty(puzzle.PlacedGears);
        }

        [Fact]
        public void Place_MoreGearsThanTheBoxHolds_IsRefused()
        {
            puzzle.Place("b", GearSize.Medium);

            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Place("c", GearSize.Medium).Outcome);
        }

        [Fact]
        public void Place_GearsInARingOfThree_Jams()
        {
            puzzle.Place("a", GearSize.Small);

            Assert.Equal(PuzzleOutcome.Jammed, puzzle.Place("d", GearSize.Large).Outcome);
            Assert.Equal(Spin.Still, puzzle.SpinOf("drive"));
        }

        [Fact]
        public void Remove_PlacedGear_ReturnsItToTheBox()
        {
            puzzle.Place("a", GearSize.Small);

            puzzle.Remove("a");

            Assert.Equal(2, puzzle.Spare(GearSize.Small));
        }

        [Fact]
        public void Reset_AfterSolving_ClearsThePegs()
        {
            puzzle.Place("a", GearSize.Small);
            puzzle.Place("b", GearSize.Medium);
            puzzle.Place("c", GearSize.Small);

            puzzle.Reset();

            Assert.False(puzzle.IsSolved);
            Assert.Empty(puzzle.PlacedGears);
        }

        [Theory]
        [InlineData(0, 0, 1)]
        [InlineData(6, 0, 2)]
        [InlineData(0, 60, 2)]
        [InlineData(12, 0, 3)]
        [InlineData(0, 500, 3)]
        public void Hint_TriesAndTimeStuck_MakeItClearer(int tries, int secondsStuck, int expectedLevel)
        {
            for (int attempt = 0; attempt < tries; attempt++)
            {
                puzzle.Place("a", GearSize.Small);
            }

            Assert.Equal(expectedLevel, puzzle.Hint(TimeSpan.FromSeconds(secondsStuck)).Level);
        }
    }
}
