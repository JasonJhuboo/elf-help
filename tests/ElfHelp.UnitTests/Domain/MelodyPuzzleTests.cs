using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class MelodyPuzzleTests
    {
        private readonly MelodyPuzzle puzzle = (MelodyPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Bells);

        [Fact]
        public void Ring_EveryPhraseInOrder_WakesTheBells()
        {
            foreach (int bell in puzzle.Phrases.SelectMany(phrase => phrase).ToArray())
            {
                Assert.NotEqual(PuzzleOutcome.WrongWay, puzzle.Ring(bell).Outcome);
            }

            Assert.True(puzzle.IsSolved);
            Assert.Equal(PuzzleOutcome.Solved, puzzle.Feedback.Outcome);
        }

        [Fact]
        public void Ring_AWrongBell_StartsOnlyThatPhraseAgain()
        {
            PlayPhrase();
            puzzle.Ring(puzzle.Phrase[0]);

            PuzzleFeedback feedback = puzzle.Ring(0);

            Assert.Equal(PuzzleOutcome.WrongWay, feedback.Outcome);
            Assert.Equal(1, puzzle.PhrasesDone);
            PlayPhrase();
            Assert.Equal(2, puzzle.PhrasesDone);
        }

        [Fact]
        public void Hint_AfterALongTime_NamesTheBellsOfThisPhrase()
        {
            Assert.Equal("This bit goes: red, green, blue.", puzzle.Hint(TimeSpan.FromMinutes(5)).Text);
        }

        [Fact]
        public void Reset_PartWay_GoesBackToTheFirstPhrase()
        {
            PlayPhrase();

            puzzle.Reset();

            Assert.Equal(0, puzzle.PhrasesDone);
        }

        private void PlayPhrase()
        {
            foreach (int bell in puzzle.Phrase.ToArray())
            {
                puzzle.Ring(bell);
            }
        }
    }
}
