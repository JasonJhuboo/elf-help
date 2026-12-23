using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class ToySequencePuzzleTests
    {
        private static readonly string[] Answer = ["drum", "duck", "boat", "robot", "train"];

        private readonly ToySequencePuzzle puzzle = (ToySequencePuzzle)new PuzzleCatalogue().Create(PuzzleIds.Toys);

        [Fact]
        public void Rules_EveryPossibleOrder_ExactlyOneSatisfiesThem()
        {
            string[][] solutions = [.. Orders([.. puzzle.Order.Select(toy => toy.Id)]).Where(order => puzzle.Rules.All(rule => rule.IsMetBy(order)))];

            Assert.Equal(Answer, Assert.Single(solutions));
        }

        [Fact]
        public void Swap_IntoTheAnswer_SolvesIt()
        {
            SwapIntoAnswer();

            Assert.True(puzzle.IsSolved);
            Assert.All(puzzle.RuleStatuses, status => Assert.True(status.IsMet));
        }

        [Fact]
        public void Swap_NotYetRight_SaysHowManyRulesAreHappy()
        {
            PuzzleFeedback feedback = puzzle.Swap(0, 1);

            Assert.Equal(PuzzleOutcome.Progress, feedback.Outcome);
            Assert.StartsWith($"{puzzle.RuleStatuses.Count(status => status.IsMet)} of 5", feedback.Message);
        }

        [Fact]
        public void Reset_AfterSolving_MuddlesTheToysAgain()
        {
            SwapIntoAnswer();

            puzzle.Reset();

            Assert.False(puzzle.IsSolved);
            Assert.NotEqual(Answer, puzzle.Order.Select(toy => toy.Id));
        }

        private void SwapIntoAnswer()
        {
            for (int place = 0; place < Answer.Length; place++)
            {
                puzzle.Swap(place, puzzle.Order.Select(toy => toy.Id).ToList().IndexOf(Answer[place]));
            }
        }

        private static IEnumerable<string[]> Orders(string[] toys) => toys.Length == 0
            ? [[]]
            : toys.SelectMany(first => Orders([.. toys.Where(toy => toy != first)]).Select(rest => (string[])[first, .. rest]));
    }
}
