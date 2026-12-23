namespace ElfHelp.Domain.Puzzles
{
    // Measure an exact amount with two jugs that have no marks on them.
    public sealed class MeasurePuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly int[] amounts = new int[2];

        public MeasurePuzzle(string id, string title, int bigJug, int smallJug, int goal, HintLadder hints)
        {
            Id = id;
            Title = title;
            Sizes = [bigJug, smallJug];
            Goal = goal;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => $"Get exactly {Goal} cups in one jug. The jugs hold {Sizes[0]} cups and {Sizes[1]} cups.";

        public IReadOnlyList<int> Sizes { get; }

        public IReadOnlyList<int> Amounts => amounts;

        public int Goal { get; }

        public bool IsSolved => amounts.Contains(Goal);

        // Counts moves that changed something.
        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public PuzzleFeedback Fill(int jug) => Change(jug, Sizes[jug] - amounts[jug], "That jug is full already.");

        public PuzzleFeedback Empty(int jug) => Change(jug, -amounts[jug], "That jug is empty already.");

        // Into the other jug, until one is empty or the other is full.
        public PuzzleFeedback Pour(int from)
        {
            int other = 1 - from;
            int poured = Math.Min(amounts[from], Sizes[other] - amounts[other]);
            if (poured > 0 && !IsSolved)
            {
                amounts[other] += poured;
            }

            return Change(from, -poured, amounts[from] == 0 ? "There's nothing in it to pour." : "The other jug is full.");
        }

        public void Reset()
        {
            Array.Clear(amounts);
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private PuzzleFeedback Change(int jug, int by, string whyNot)
        {
            if (Feedback.Outcome == PuzzleOutcome.Solved)
            {
                return Feedback;
            }

            if (by == 0)
            {
                return Feedback = new PuzzleFeedback(PuzzleOutcome.NotAllowed, whyNot);
            }

            Attempts++;
            amounts[jug] += by;
            return Feedback = IsSolved
                ? new PuzzleFeedback(PuzzleOutcome.Solved, $"Exactly {Goal} cups! Into the bowl it goes.")
                : new PuzzleFeedback(PuzzleOutcome.Progress, $"The big jug has {amounts[0]} and the little jug has {amounts[1]}.");
        }

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "Both jugs are empty.");
    }
}
