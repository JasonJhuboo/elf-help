namespace ElfHelp.Domain.Puzzles
{
    public sealed record RuleStatus(string Text, bool IsMet);

    public sealed class ToySequencePuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly IReadOnlyList<Toy> startingOrder;
        private readonly List<Toy> order;

        public ToySequencePuzzle(string id, string title, IReadOnlyList<Toy> startingOrder, IReadOnlyList<ToyRule> rules, HintLadder hints)
        {
            Id = id;
            Title = title;
            Rules = rules;
            this.startingOrder = startingOrder;
            this.hints = hints;
            order = [.. startingOrder];
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Tap two toys to swap them. Make every rule happy!";

        public IReadOnlyList<ToyRule> Rules { get; }

        public IReadOnlyList<Toy> Order => order;

        public IReadOnlyList<RuleStatus> RuleStatuses
        {
            get
            {
                string[] ids = [.. order.Select(toy => toy.Id)];
                return [.. Rules.Select(rule => new RuleStatus(rule.Text, rule.IsMetBy(ids)))];
            }
        }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        // Positions count from 0 at the left.
        public PuzzleFeedback Swap(int first, int second)
        {
            if (IsSolved || first == second)
            {
                return Feedback;
            }

            (order[first], order[second]) = (order[second], order[first]);
            Attempts++;
            return Feedback = Judge();
        }

        // Puts the toys back. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            order.Clear();
            order.AddRange(startingOrder);
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The toys are in a muddle.");

        private PuzzleFeedback Judge()
        {
            int happy = RuleStatuses.Count(status => status.IsMet);
            return happy == Rules.Count
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "Ping! Every toy is in the right place!")
                : new PuzzleFeedback(PuzzleOutcome.Progress, $"{happy} of {Rules.Count} rules are happy.");
        }
    }
}
