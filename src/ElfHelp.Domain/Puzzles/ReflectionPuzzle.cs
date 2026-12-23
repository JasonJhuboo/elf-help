namespace ElfHelp.Domain.Puzzles
{
    // Colour in a frozen window that looks the same reflected left to right and top to bottom. A few panes are coloured already.
    public sealed class ReflectionPuzzle : IPuzzle
    {
        private const char EmptyMark = '.';

        private readonly HintLadder hints;
        private readonly string given;
        private readonly char[] panes;

        // Each row is a line of panes: a letter for a colour, or a dot for one to colour in.
        public ReflectionPuzzle(string id, string title, IReadOnlyList<string> map, HintLadder hints)
        {
            Id = id;
            Title = title;
            this.hints = hints;
            Columns = map[0].Length;
            Rows = map.Count;
            given = string.Concat(map);
            panes = given.ToCharArray();
            Colours = [.. given.Where(pane => pane != EmptyMark).Distinct().Order()];
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Pick a colour and tap the panes. Each one must match its reflections, across and up and down.";

        public int Columns { get; }

        public int Rows { get; }

        public int Count => panes.Length;

        public IReadOnlyList<char> Colours { get; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsGiven(int pane) => given[pane] != EmptyMark;

        // Null while it has no colour.
        public char? ColourOf(int pane) => panes[pane] == EmptyMark ? null : panes[pane];

        public PuzzleFeedback Paint(int pane, char colour)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            if (IsGiven(pane))
            {
                return Feedback = new PuzzleFeedback(PuzzleOutcome.NotAllowed, "That one is frozen solid. It can't be changed.");
            }

            panes[pane] = colour;
            return Feedback = Judge();
        }

        // Scrapes off all the paint. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            given.CopyTo(panes);
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The ice is waiting for its colours.");

        private PuzzleFeedback Judge()
        {
            int empty = panes.Count(pane => pane == EmptyMark);
            if (empty > 0)
            {
                return new PuzzleFeedback(PuzzleOutcome.Progress, empty == 1 ? "1 pane to go." : $"{empty} panes to go.");
            }

            int wrong = Enumerable.Range(0, Count).Count(pane => !MatchesItsReflections(pane));
            if (wrong == 0)
            {
                return new PuzzleFeedback(PuzzleOutcome.Solved, "Every pane matches! Here come the Northern Lights!");
            }

            Attempts++;
            return new PuzzleFeedback(PuzzleOutcome.WrongWay, $"{wrong} panes don't match their reflections.");
        }

        private bool MatchesItsReflections(int pane)
        {
            int column = pane % Columns;
            int row = pane / Columns;
            return panes[pane] == panes[PaneAt(Columns - 1 - column, row)] && panes[pane] == panes[PaneAt(column, Rows - 1 - row)];
        }

        private int PaneAt(int column, int row) => (row * Columns) + column;
    }
}
