using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class RiddlePuzzleTests
    {
        private readonly RiddlePuzzle puzzle = (RiddlePuzzle)new PuzzleCatalogue().Create(PuzzleIds.Riddles);

        [Fact]
        public void Answer_EveryRiddleRight_OpensTheDoor()
        {
            for (int riddle = 0; riddle < puzzle.Count; riddle++)
            {
                Assert.False(puzzle.IsSolved);
                puzzle.Answer(puzzle.Current.RightAnswer);
            }

            Assert.True(puzzle.IsSolved);
            Assert.Equal(PuzzleOutcome.Solved, puzzle.Feedback.Outcome);
        }

        [Fact]
        public void Answer_Wrong_StaysOnTheSameRiddle()
        {
            Riddle before = puzzle.Current;

            PuzzleFeedback feedback = puzzle.Answer(before.RightAnswer + 1);

            Assert.Equal(PuzzleOutcome.WrongWay, feedback.Outcome);
            Assert.Equal(before, puzzle.Current);
            Assert.Equal(1, puzzle.Attempts);
        }

        [Fact]
        public void Hint_WhenVeryStuck_IsAboutTheRiddleBeingAsked()
        {
            string first = puzzle.Hint(TimeSpan.FromHours(1)).Text;
            puzzle.Answer(puzzle.Current.RightAnswer);

            string second = puzzle.Hint(TimeSpan.FromHours(1)).Text;

            Assert.Contains("bath", first, StringComparison.Ordinal);
            Assert.Contains("snow", second, StringComparison.Ordinal);
        }

        [Fact]
        public void Reset_PartWay_GoesBackToTheFirstRiddle()
        {
            puzzle.Answer(puzzle.Current.RightAnswer);

            puzzle.Reset();

            Assert.Equal(0, puzzle.Answered);
        }
    }
}
