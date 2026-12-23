namespace ElfHelp.Domain.Puzzles
{
    // Bells play a tune a bit at a time, and the player plays each bit back. Bells count from 0, the lowest.
    public sealed class MelodyPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private int notesPlayed;

        public MelodyPuzzle(string id, string title, IReadOnlyList<string> bells, IReadOnlyList<IReadOnlyList<int>> phrases, HintLadder hints)
        {
            Id = id;
            Title = title;
            Bells = bells;
            Phrases = phrases;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Watch and listen, then ring the same bells in the same order.";

        // What each bell is called.
        public IReadOnlyList<string> Bells { get; }

        public IReadOnlyList<IReadOnlyList<int>> Phrases { get; }

        // How many bits of the tune have been played back.
        public int PhrasesDone { get; private set; }

        // The bit to play back now, or the last one when it is all done.
        public IReadOnlyList<int> Phrase => Phrases[Math.Min(PhrasesDone, Phrases.Count - 1)];

        public bool IsSolved => PhrasesDone == Phrases.Count;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        // A wrong bell starts this bit again, but never the whole tune.
        public PuzzleFeedback Ring(int bell)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            if (Phrase[notesPlayed] != bell)
            {
                notesPlayed = 0;
                Attempts++;
                return Feedback = new PuzzleFeedback(PuzzleOutcome.WrongWay, "Not quite. Listen to that bit again.");
            }

            notesPlayed++;
            return Feedback = notesPlayed == Phrase.Count ? FinishPhrase() : new PuzzleFeedback(PuzzleOutcome.Progress, $"{notesPlayed} of {Phrase.Count} notes...");
        }

        // Back to the first bit. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            PhrasesDone = 0;
            notesPlayed = 0;
            Feedback = Start();
        }

        // The clearest hint names the bells of the bit being played.
        public PuzzleHint Hint(TimeSpan timeStuck)
        {
            PuzzleHint hint = hints.Choose(Attempts, timeStuck);
            return hint with { Text = string.Format(System.Globalization.CultureInfo.InvariantCulture, hint.Text, string.Join(", ", Phrase.Select(bell => Bells[bell]))) };
        }

        private PuzzleFeedback FinishPhrase()
        {
            notesPlayed = 0;
            PhrasesDone++;
            return IsSolved
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "That's the whole tune! The moonbells are awake!")
                : new PuzzleFeedback(PuzzleOutcome.Progress, "That's it! Here comes the next bit.");
        }

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The bells are humming something...");
    }
}
