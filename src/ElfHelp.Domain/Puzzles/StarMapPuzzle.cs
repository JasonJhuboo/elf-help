namespace ElfHelp.Domain.Puzzles
{
    // Where a star is, in parts of a hundred from the top left.
    public sealed record Star(int Across, int Down);

    public readonly record struct StarLine(int From, int To)
    {
        public bool Joins(int one, int other) => (From == one && To == other) || (From == other && To == one);
    }

    // Draw a whole constellation in one go, without lifting the pencil or going over a line twice.
    public sealed class StarMapPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly List<int> path = [];

        public StarMapPuzzle(string id, string title, IReadOnlyList<Star> stars, IReadOnlyList<StarLine> lines, HintLadder hints)
        {
            Id = id;
            Title = title;
            Stars = stars;
            Lines = lines;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Draw every line in one go. You can cross a star twice, but never a line.";

        public IReadOnlyList<Star> Stars { get; }

        public IReadOnlyList<StarLine> Lines { get; }

        // The star the pencil is on, once one has been picked.
        public int? Pencil => path.Count > 0 ? path[^1] : null;

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsDrawn(StarLine line) => path.Zip(path.Skip(1)).Any(step => line.Joins(step.First, step.Second));

        public PuzzleFeedback Pick(int star)
        {
            if (IsSolved || star == Pencil)
            {
                return Feedback;
            }

            if (Pencil is { } from && !Lines.Any(line => line.Joins(from, star) && !IsDrawn(line)))
            {
                bool isUsed = Lines.Any(line => line.Joins(from, star));
                return Feedback = new PuzzleFeedback(PuzzleOutcome.NotAllowed, isUsed ? "That line is drawn already." : "There's no line to that star from here.");
            }

            path.Add(star);
            return Feedback = Judge();
        }

        // Rubs out the last line.
        public void StepBack()
        {
            if (!IsSolved && path.Count > 0)
            {
                path.RemoveAt(path.Count - 1);
                Feedback = path.Count == 0 ? Start() : Progress();
            }
        }

        // Rubs everything out. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            path.Clear();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "Which star will you start from?");

        private PuzzleFeedback Judge()
        {
            if (Lines.All(IsDrawn))
            {
                return new PuzzleFeedback(PuzzleOutcome.Solved, "The Great Reindeer! It's looking right at us!");
            }

            bool isStuck = !Lines.Any(line => !IsDrawn(line) && (line.From == Pencil || line.To == Pencil));
            Attempts += isStuck ? 1 : 0;
            return isStuck
                ? new PuzzleFeedback(PuzzleOutcome.WrongWay, "Stuck! There's no line left from here. Rub some out.")
                : Progress();
        }

        private PuzzleFeedback Progress() => new PuzzleFeedback(PuzzleOutcome.Progress, $"{Lines.Count(IsDrawn)} of {Lines.Count} lines are drawn.");
    }
}
