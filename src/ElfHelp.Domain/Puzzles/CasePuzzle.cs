namespace ElfHelp.Domain.Puzzles
{
    // Reason explains a clue the driver did not leave.
    public sealed record CaseClue(string Title, string? Reason = null)
    {
        public bool IsFromDriver => Reason is null;
    }

    // Reason explains why it can't have been them; the culprit has none.
    public sealed record Suspect(string Name, string? Reason = null)
    {
        public bool IsCulprit => Reason is null;
    }

    // Pin up the clues the driver left, then name the driver. A wrong guess says what is wrong with it.
    public sealed class CasePuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly HashSet<CaseClue> pinned = [];

        public CasePuzzle(string id, string title, IReadOnlyList<CaseClue> clues, IReadOnlyList<Suspect> suspects, HintLadder hints)
        {
            Id = id;
            Title = title;
            Clues = clues;
            Suspects = suspects;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => IsReadyToName
            ? "Who fits every one of these clues? Name the driver."
            : "Pin up the clues that the sledge driver left behind. Leave out the ones with another story.";

        public IReadOnlyList<CaseClue> Clues { get; }

        public IReadOnlyList<Suspect> Suspects { get; }

        public bool IsReadyToName => pinned.Count == Clues.Count(clue => clue.IsFromDriver);

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsPinned(CaseClue clue) => pinned.Contains(clue);

        public PuzzleFeedback Pin(CaseClue clue)
        {
            if (IsReadyToName || IsPinned(clue))
            {
                return Feedback;
            }

            if (clue.Reason is { } reason)
            {
                return Feedback = Miss(reason);
            }

            pinned.Add(clue);
            return Feedback = new PuzzleFeedback(PuzzleOutcome.Progress, IsReadyToName ? "That's all of them. So who was it?" : "Yes. That one goes on the board.");
        }

        public PuzzleFeedback Name(Suspect suspect)
        {
            if (IsSolved || !IsReadyToName)
            {
                return Feedback;
            }

            return Feedback = suspect.Reason is { } reason
                ? Miss(reason)
                : new PuzzleFeedback(PuzzleOutcome.Solved, $"It all points to one person. {suspect.Name}.");
        }

        public void Reset()
        {
            pinned.Clear();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private PuzzleFeedback Miss(string reason)
        {
            Attempts++;
            return new PuzzleFeedback(PuzzleOutcome.WrongWay, reason);
        }

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "Take your time. Everybody is listening.");
    }
}
