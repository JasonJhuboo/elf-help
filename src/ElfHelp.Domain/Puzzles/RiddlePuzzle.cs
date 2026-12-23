namespace ElfHelp.Domain.Puzzles
{
    public sealed record Riddle(string Question, IReadOnlyList<string> Answers, int RightAnswer);

    // A few riddles, one after another. A wrong answer can be tried again.
    public sealed class RiddlePuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly IReadOnlyList<Riddle> riddles;
        private readonly IReadOnlyList<string> clearestHints;

        // The last hint in the ladder has a place, {0}, for the clearest hint to the riddle being asked.
        public RiddlePuzzle(string id, string title, IReadOnlyList<Riddle> riddles, IReadOnlyList<string> clearestHints, HintLadder hints)
        {
            Id = id;
            Title = title;
            this.riddles = riddles;
            this.clearestHints = clearestHints;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Answer all of Nub's riddles to open the door.";

        public int Count => riddles.Count;

        public int Answered { get; private set; }

        // The riddle being asked, or the last one when they are all done.
        public Riddle Current => riddles[Math.Min(Answered, riddles.Count - 1)];

        public bool IsSolved => Answered == riddles.Count;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public PuzzleFeedback Answer(int answer)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            if (answer != Current.RightAnswer)
            {
                Attempts++;
                return Feedback = new PuzzleFeedback(PuzzleOutcome.WrongWay, $"\"{Current.Answers[answer]}? Nope! Hee hee!\"");
            }

            Answered++;
            return Feedback = IsSolved
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "\"Bother! You got them ALL! In you come.\"")
                : new PuzzleFeedback(PuzzleOutcome.Progress, "\"Hmph. Right. Bet you can't do THIS one!\"");
        }

        // Back to the first riddle. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            Answered = 0;
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck)
        {
            PuzzleHint hint = hints.Choose(Attempts, timeStuck);
            string clearest = clearestHints[Math.Min(Answered, riddles.Count - 1)];
            return hint with { Text = hint.Text.Replace("{0}", clearest, StringComparison.Ordinal) };
        }

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "\"Nobody EVER gets these!\"");
    }
}
