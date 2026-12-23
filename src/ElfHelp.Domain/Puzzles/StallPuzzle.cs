namespace ElfHelp.Domain.Puzzles
{
    // Reindeer standing one behind another in narrow stalls. Only the one at the front can come out, and it will only join
    // an empty stall or stand behind a friend in the same scarf.
    public sealed class StallPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly IReadOnlyList<string> start;
        private readonly List<string> stalls;

        // Each stall is a string of scarves from the back to the front.
        public StallPuzzle(string id, string title, IReadOnlyList<string> stalls, int room, HintLadder hints)
        {
            Id = id;
            Title = title;
            Room = room;
            start = stalls;
            this.stalls = [.. stalls];
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Tap a stall, then where its front reindeer should go. Matching scarves only, or an empty stall.";

        // How many reindeer fit in a stall.
        public int Room { get; }

        public IReadOnlyList<string> Stalls => stalls;

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsSorted(int stall) => stalls[stall].Length == Room && stalls[stall].Distinct().Count() == 1;

        public PuzzleFeedback Move(int from, int to)
        {
            if (IsSolved || from == to)
            {
                return Feedback;
            }

            string refusal = WhyNot(from, to);
            if (refusal.Length > 0)
            {
                return Feedback = new PuzzleFeedback(PuzzleOutcome.NotAllowed, refusal);
            }

            stalls[to] += stalls[from][^1];
            stalls[from] = stalls[from][..^1];
            Attempts++;
            return Feedback = Judge();
        }

        // Back to the first muddle. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            stalls.Clear();
            stalls.AddRange(start);
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "Stamp, snort, jingle! Everyone's muddled up.");

        private string WhyNot(int from, int to)
        {
            if (stalls[from].Length == 0)
            {
                return "There's nobody in that stall.";
            }

            if (stalls[to].Length == Room)
            {
                return "That stall is full.";
            }

            return stalls[to].Length == 0 || stalls[to][^1] == stalls[from][^1] ? string.Empty : "Snort! Those two have different scarves.";
        }

        private PuzzleFeedback Judge()
        {
            int herds = start.Count(stall => stall.Length > 0);
            int sorted = Enumerable.Range(0, stalls.Count).Count(IsSorted);
            return sorted == herds
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "Everyone's home! Happy snorts all round!")
                : new PuzzleFeedback(PuzzleOutcome.Progress, $"{sorted} of {herds} herds are together.");
        }
    }
}
