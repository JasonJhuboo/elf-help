namespace ElfHelp.Domain.Puzzles
{
    // What a line of hoofprints looks like.
    public sealed record HoofTrail(bool IsBig, bool IsFarApart, bool IsChipped);

    public sealed record Reindeer(string Name, string Clue, HoofTrail Trail);

    // Work out whose hoofprints are whose.
    public sealed class TrailPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly Dictionary<int, int> guesses = [];

        public TrailPuzzle(string id, string title, IReadOnlyList<HoofTrail> trails, IReadOnlyList<Reindeer> herd, HintLadder hints)
        {
            Id = id;
            Title = title;
            Trails = trails;
            Herd = herd;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Tap a trail, then the reindeer who made it.";

        public IReadOnlyList<HoofTrail> Trails { get; }

        public IReadOnlyList<Reindeer> Herd { get; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        // Null until the player names somebody.
        public Reindeer? OwnerOf(int trail) => guesses.TryGetValue(trail, out int reindeer) ? Herd[reindeer] : null;

        public bool IsUsed(int reindeer) => guesses.ContainsValue(reindeer);

        // A reindeer already given to another trail moves to this one.
        public PuzzleFeedback Match(int trail, int reindeer)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            foreach (int other in guesses.Where(guess => guess.Value == reindeer).Select(guess => guess.Key).ToArray())
            {
                guesses.Remove(other);
            }

            guesses[trail] = reindeer;
            Attempts++;
            return Feedback = Judge();
        }

        // Rubs out every name. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            guesses.Clear();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "Four trails, four reindeer. Which is Juniper's?");

        private PuzzleFeedback Judge()
        {
            if (guesses.Count < Trails.Count)
            {
                return new PuzzleFeedback(PuzzleOutcome.Progress, $"{guesses.Count} of {Trails.Count} trails have a name.");
            }

            int right = guesses.Count(guess => Trails[guess.Key] == Herd[guess.Value].Trail);
            return right == Trails.Count
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "Got it! Juniper's trail goes behind the haystack.")
                : new PuzzleFeedback(PuzzleOutcome.WrongWay, $"{right} of {Trails.Count} are right. Read the clues again.");
        }
    }
}
