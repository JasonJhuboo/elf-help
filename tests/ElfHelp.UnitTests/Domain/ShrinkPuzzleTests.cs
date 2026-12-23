using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class ShrinkPuzzleTests
    {
        private readonly ShrinkPuzzle puzzle = (ShrinkPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Shrink);

        [Fact]
        public void Step_TheHintedWay_ReachesTheGate()
        {
            foreach (char step in "DULLDLDDLDL")
            {
                Assert.False(puzzle.IsSolved);
                Assert.NotEqual(PuzzleOutcome.NotAllowed, puzzle.Step(Way(step)).Outcome);
            }

            Assert.True(puzzle.IsSolved);
            Assert.True(puzzle.IsSmall);
        }

        [Fact]
        public void Step_BigIntoATinyDoor_IsNotAllowed()
        {
            PuzzleFeedback feedback = puzzle.Step(StepDirection.Up);

            Assert.Equal(PuzzleOutcome.NotAllowed, feedback.Outcome);
            Assert.Equal(new PathPlace(5, 1), puzzle.Walker);
        }

        [Fact]
        public void Step_SmallOntoACrack_IsNotAllowed()
        {
            puzzle.Step(StepDirection.Down);

            Assert.True(puzzle.IsSmall);
            Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Step(StepDirection.Left).Outcome);
        }

        [Fact]
        public void Step_IntoAWall_IsNotAllowed() => Assert.Equal(PuzzleOutcome.NotAllowed, puzzle.Step(StepDirection.Right).Outcome);

        [Fact]
        public void Reset_WhileSmall_GoesBackToTheStartFullSize()
        {
            puzzle.Step(StepDirection.Down);

            puzzle.Reset();

            Assert.False(puzzle.IsSmall);
            Assert.Equal(new PathPlace(5, 1), puzzle.Walker);
        }

        private static StepDirection Way(char step) => step switch
        {
            'U' => StepDirection.Up,
            'D' => StepDirection.Down,
            'L' => StepDirection.Left,
            _ => StepDirection.Right,
        };
    }
}
