using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class AlibiPuzzleTests
    {
        private readonly AlibiPuzzle puzzle = Create();

        [Fact]
        public void Rules_OfTheCouncil_FitOnlyOneAnswer()
        {
            string[][] answers = [.. Orders([.. puzzle.Places]).Where(IsAllowed)];

            Assert.Single(answers);
        }

        [Fact]
        public void Put_EverybodyWhereTheyWere_Solves()
        {
            PutAll(Orders([.. puzzle.Places]).Single(IsAllowed));

            Assert.True(puzzle.IsSolved);
            Assert.All(puzzle.Rules, rule => Assert.True(puzzle.IsMet(rule)));
        }

        [Fact]
        public void Put_EverybodySomewhereWrong_SaysWhichRuleIsBroken()
        {
            PutAll(Orders([.. puzzle.Places]).First(order => !IsAllowed(order)));

            Assert.Equal(PuzzleOutcome.WrongWay, puzzle.Feedback.Outcome);
            Assert.Contains(puzzle.Rules, rule => puzzle.Feedback.Message.Contains(rule.Text, StringComparison.Ordinal));
            Assert.Equal(1, puzzle.Attempts);
        }

        [Fact]
        public void Put_WhereSomebodyAlreadyIs_TakesTheirPlace()
        {
            puzzle.Put(puzzle.People[0], puzzle.Places[1]);

            puzzle.Put(puzzle.People[1], puzzle.Places[1]);

            Assert.Equal(puzzle.People[1], puzzle.PersonAt(puzzle.Places[1]));
            Assert.False(puzzle.IsPlaced(puzzle.People[0]));
        }

        [Fact]
        public void Reset_PartWay_ClearsEveryPlace()
        {
            puzzle.Put(puzzle.People[0], puzzle.Places[0]);

            puzzle.Reset();

            Assert.All(puzzle.Places, place => Assert.Null(puzzle.PersonAt(place)));
        }

        private static AlibiPuzzle Create() => (AlibiPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Alibis);

        private bool IsAllowed(string[] order) =>
            puzzle.People.Zip(order).All(placed => !puzzle.Rules.Any(rule => rule.Forbids(placed.First, placed.Second)));

        private void PutAll(string[] order)
        {
            foreach ((string person, string place) in puzzle.People.Zip(order))
            {
                puzzle.Put(person, place);
            }
        }

        private static IEnumerable<string[]> Orders(string[] items) => items.Length == 0
            ? [[]]
            : items.SelectMany(first => Orders([.. items.Where(item => item != first)]).Select(rest => (string[])[first, .. rest]));
    }
}
