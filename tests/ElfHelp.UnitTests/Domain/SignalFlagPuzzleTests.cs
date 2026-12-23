using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class SignalFlagPuzzleTests
    {
        private const string Answer = "SODTREL";

        private readonly SignalFlagPuzzle puzzle = (SignalFlagPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Flags);

        [Fact]
        public void Pages_MatchedToWordsByTheirRepeats_FitOnlyOneWay()
        {
            string[] words = [.. puzzle.PageWords];

            Assert.All(puzzle.Pages, page => Assert.Single(words, word => Pattern(word) == Pattern(page)));
        }

        [Fact]
        public void Pages_BetweenThem_ShowEveryFlagInTheMessage()
        {
            Assert.Empty(puzzle.Message.SelectMany(word => word).Except(puzzle.Pages.SelectMany(page => page)));
        }

        [Fact]
        public void Read_EveryFlagRight_SolvesIt()
        {
            ReadAll(Answer);

            Assert.True(puzzle.IsSolved);
            Assert.Contains("SLED TO TREES", puzzle.Feedback.Message);
        }

        [Fact]
        public void Read_TwoFlagsMixedUp_SaysHowManyAreRight()
        {
            ReadAll("OSDTREL");

            Assert.Equal(PuzzleOutcome.WrongWay, puzzle.Feedback.Outcome);
            Assert.StartsWith("5 of 7", puzzle.Feedback.Message);
        }

        [Fact]
        public void Read_ALetterAlreadyUsed_MovesIt()
        {
            puzzle.Read(0, 'E');
            puzzle.Read(1, 'E');

            Assert.Null(puzzle.ReadingOf(0));
            Assert.Equal('E', puzzle.ReadingOf(1));
        }

        [Fact]
        public void Reset_RubsOutTheLettersButKeepsTheTries()
        {
            puzzle.Read(0, 'E');

            puzzle.Reset();

            Assert.False(puzzle.IsUsed('E'));
            Assert.Equal(1, puzzle.Attempts);
        }

        private static string Pattern<T>(IEnumerable<T> symbols)
        {
            T[] all = [.. symbols];
            return string.Concat(all.Select(symbol => Array.IndexOf(all, symbol)));
        }

        private void ReadAll(string letters)
        {
            for (int flag = 0; flag < letters.Length; flag++)
            {
                puzzle.Read(flag, letters[flag]);
            }
        }
    }
}
