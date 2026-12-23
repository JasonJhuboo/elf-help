using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class LiftPuzzleTests
    {
        private readonly LiftPuzzle puzzle = (LiftPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Lift);

        [Fact]
        public void Ride_FollowingTheClearestHint_GetsEverybodyDown()
        {
            foreach (string[] riders in new string[][] { ["You", "Waddles"], ["Waddles"], ["Bramble"], ["You"], ["You", "Waddles"], ["Waddles"], ["Waddles", "Tansy"] })
            {
                Assert.False(puzzle.IsSolved);
                Send(riders);
            }

            Assert.True(puzzle.IsSolved);
            Assert.Equal(7, puzzle.Attempts);
        }

        [Theory]
        [InlineData("empty")]
        [InlineData("can only carry", "Bramble", "Waddles")]
        [InlineData("too stiff", "Tansy")]
        public void Ride_WhenItCannotGo_StaysAndSaysWhy(string reason, params string[] riders)
        {
            Send(riders);

            Assert.Equal(PuzzleOutcome.Jammed, puzzle.Feedback.Outcome);
            Assert.Contains(reason, puzzle.Feedback.Message, StringComparison.Ordinal);
            Assert.False(puzzle.IsLiftBelow);
        }

        [Fact]
        public void Step_FromTheOtherFloor_IsNotAllowed()
        {
            Send("Waddles");

            puzzle.Step(Rider("Bramble"));

            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Feedback.Outcome);
            Assert.False(puzzle.IsAboard(Rider("Bramble")));
        }

        [Fact]
        public void Step_Twice_GetsOffAgain()
        {
            puzzle.Step(Rider("Bramble"));
            puzzle.Step(Rider("Bramble"));

            Assert.Equal(0, puzzle.Weight);
        }

        [Fact]
        public void Reset_PartWay_BringsEverybodyBackUp()
        {
            Send("You", "Waddles");

            puzzle.Reset();

            Assert.False(puzzle.IsLiftBelow);
            Assert.All(puzzle.Riders, rider => Assert.False(puzzle.IsBelow(rider)));
        }

        private Rider Rider(string name) => puzzle.Riders.Single(rider => rider.Name == name);

        private void Send(params string[] riders)
        {
            foreach (string rider in riders)
            {
                puzzle.Step(Rider(rider));
            }

            puzzle.Ride();
        }
    }
}
