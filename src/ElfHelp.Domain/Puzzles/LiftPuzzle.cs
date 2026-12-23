namespace ElfHelp.Domain.Puzzles
{
    // Weight is in buns.
    public sealed record Rider(string Name, int Weight, bool CanWorkLift = true);

    // Get everybody down in a lift that can't carry them all at once, and that somebody has to bring back up.
    public sealed class LiftPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly HashSet<Rider> below = [];
        private readonly HashSet<Rider> aboard = [];

        public LiftPuzzle(string id, string title, IReadOnlyList<Rider> riders, int mostWeight, HintLadder hints)
        {
            Id = id;
            Title = title;
            Riders = riders;
            MostWeight = mostWeight;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => $"Get everybody down. The lift can carry {MostWeight} buns, and somebody has to turn the handle.";

        public IReadOnlyList<Rider> Riders { get; }

        public int MostWeight { get; }

        public int Weight => aboard.Sum(rider => rider.Weight);

        public bool IsLiftBelow { get; private set; }

        public bool IsSolved => below.Count == Riders.Count;

        // Counts rides, whichever way they went.
        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsBelow(Rider rider) => below.Contains(rider);

        public bool IsAboard(Rider rider) => aboard.Contains(rider);

        public PuzzleFeedback Step(Rider rider)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            if (IsBelow(rider) != IsLiftBelow)
            {
                return Feedback = new PuzzleFeedback(PuzzleOutcome.NotAllowed, "The lift is on the other floor just now.");
            }

            if (!aboard.Remove(rider))
            {
                aboard.Add(rider);
            }

            return Feedback = new PuzzleFeedback(PuzzleOutcome.Progress, $"The lift is holding {Weight} of {MostWeight} buns.");
        }

        public PuzzleFeedback Ride()
        {
            if (IsSolved || WhyStuck() is not { } reason)
            {
                return IsSolved ? Feedback : Feedback = Travel();
            }

            return Feedback = new PuzzleFeedback(PuzzleOutcome.Jammed, reason);
        }

        public void Reset()
        {
            below.Clear();
            aboard.Clear();
            IsLiftBelow = false;
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private string? WhyStuck()
        {
            if (aboard.Count == 0)
            {
                return "The lift is empty. Somebody has to turn the handle.";
            }

            if (Weight > MostWeight)
            {
                return $"Creeeak! That's {Weight} buns. The lift can only carry {MostWeight}.";
            }

            return aboard.Any(rider => rider.CanWorkLift) ? null : $"The handle is much too stiff for {aboard.Single().Name}.";
        }

        private PuzzleFeedback Travel()
        {
            Attempts++;
            IsLiftBelow = !IsLiftBelow;
            if (IsLiftBelow)
            {
                below.UnionWith(aboard);
            }
            else
            {
                below.ExceptWith(aboard);
            }

            aboard.Clear();
            return IsSolved
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "Everybody is down! That's what I call teamwork.")
                : new PuzzleFeedback(PuzzleOutcome.Progress, IsLiftBelow ? "Rattle, rattle, bump. Down you go." : "Squeak, squeak, squeak. Up you come.");
        }

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "Who goes first?");
    }
}
