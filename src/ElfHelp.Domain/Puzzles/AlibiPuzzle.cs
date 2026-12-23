namespace ElfHelp.Domain.Puzzles
{
    // Something known about the night, and who it keeps out of where.
    public sealed record AlibiRule(string Text, IReadOnlyList<string> People, IReadOnlyList<string> KeptOutOf)
    {
        public bool Forbids(string person, string place) => People.Contains(person) && KeptOutOf.Contains(place);
    }

    // Work out who was where. Each place had exactly one person in it.
    public sealed class AlibiPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly Dictionary<string, string> placeOf = [];

        public AlibiPuzzle(string id, string title, IReadOnlyList<string> people, IReadOnlyList<string> places, IReadOnlyList<AlibiRule> rules, HintLadder hints)
        {
            Id = id;
            Title = title;
            People = people;
            Places = places;
            Rules = rules;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Where was everybody when the sledge set off? Pick somebody, then a place.";

        public IReadOnlyList<string> People { get; }

        public IReadOnlyList<string> Places { get; }

        public IReadOnlyList<AlibiRule> Rules { get; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public string? PersonAt(string place) => People.FirstOrDefault(person => placeOf.GetValueOrDefault(person) == place);

        public bool IsPlaced(string person) => placeOf.ContainsKey(person);

        // Everybody the rule is about has been put somewhere it allows.
        public bool IsMet(AlibiRule rule) => rule.People.All(IsPlaced) && !IsBroken(rule);

        // Anybody already there comes out again.
        public PuzzleFeedback Put(string person, string place)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            if (PersonAt(place) is { } before)
            {
                placeOf.Remove(before);
            }

            placeOf[person] = place;
            return Feedback = placeOf.Count < People.Count
                ? new PuzzleFeedback(PuzzleOutcome.Progress, $"{person} goes there. Does that fit?")
                : CheckEverybody();
        }

        public void Reset()
        {
            placeOf.Clear();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private bool IsBroken(AlibiRule rule) => placeOf.Any(placed => rule.Forbids(placed.Key, placed.Value));

        private PuzzleFeedback CheckEverybody()
        {
            if (Rules.FirstOrDefault(IsBroken) is { } broken)
            {
                Attempts++;
                return new PuzzleFeedback(PuzzleOutcome.WrongWay, $"That can't be right. {broken.Text}");
            }

            return new PuzzleFeedback(PuzzleOutcome.Solved, "It all fits! None of them was driving the sledge.");
        }

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "Everybody was somewhere different.");
    }
}
