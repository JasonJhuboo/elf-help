namespace ElfHelp.Domain.Puzzles
{
    public enum StepDirection
    {
        Up,
        Left,
        Down,
        Right,
    }

    public enum GlobeTile
    {
        Path,
        Wall,
        TinyDoor,
        WideCrack,
        Mushroom,
    }

    public readonly record struct PathPlace(int Column, int Row);

    // Step through a maze where mushrooms make you small or big again. Only the small fit through tiny doors, and only the big can step over cracks.
    public sealed class ShrinkPuzzle : IPuzzle
    {
        private const char StartMark = 'S';
        private const char GoalMark = 'G';

        private static readonly IReadOnlyDictionary<char, GlobeTile> Tiles = new Dictionary<char, GlobeTile>
        {
            ['#'] = GlobeTile.Wall,
            ['s'] = GlobeTile.TinyDoor,
            ['~'] = GlobeTile.WideCrack,
            ['p'] = GlobeTile.Mushroom,
        };

        private readonly HintLadder hints;
        private readonly IReadOnlyList<string> map;
        private readonly PathPlace start;

        // Each row is a line of the map: # a wall, s a tiny door, ~ a crack, p a mushroom, S the start, G the way out and anything else a path.
        public ShrinkPuzzle(string id, string title, IReadOnlyList<string> map, HintLadder hints)
        {
            Id = id;
            Title = title;
            this.map = map;
            this.hints = hints;
            start = PlaceOf(StartMark);
            Goal = PlaceOf(GoalMark);
            Walker = start;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Mushrooms change your size. Small fits through tiny doors. Big steps over cracks.";

        public int Columns => map[0].Length;

        public int Rows => map.Count;

        public PathPlace Goal { get; }

        public PathPlace Walker { get; private set; }

        public bool IsSmall { get; private set; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public GlobeTile TileAt(PathPlace place) =>
            IsOnMap(place) ? Tiles.GetValueOrDefault(map[place.Row][place.Column], GlobeTile.Path) : GlobeTile.Wall;

        public PuzzleFeedback Step(StepDirection direction)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            PathPlace next = Beside(Walker, direction);
            string refusal = WhyNot(TileAt(next));
            if (refusal.Length > 0)
            {
                return Feedback = new PuzzleFeedback(PuzzleOutcome.NotAllowed, refusal);
            }

            Walker = next;
            Attempts++;
            return Feedback = Arrive();
        }

        // Back to the start, and back to full size. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            Walker = start;
            IsSmall = false;
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "You're big. Which way first?");

        private static PathPlace Beside(PathPlace place, StepDirection direction) => direction switch
        {
            StepDirection.Up => place with { Row = place.Row - 1 },
            StepDirection.Down => place with { Row = place.Row + 1 },
            StepDirection.Left => place with { Column = place.Column - 1 },
            _ => place with { Column = place.Column + 1 },
        };

        private string WhyNot(GlobeTile tile) => tile switch
        {
            GlobeTile.Wall => "Bump! No way through there.",
            GlobeTile.TinyDoor when !IsSmall => "Too big! That door is only for somebody small.",
            GlobeTile.WideCrack when IsSmall => "Too small! That crack is far too wide.",
            _ => string.Empty,
        };

        private PuzzleFeedback Arrive()
        {
            if (Walker == Goal)
            {
                return new PuzzleFeedback(PuzzleOutcome.Solved, "Through the garden gate! You're inside the globe!");
            }

            if (TileAt(Walker) != GlobeTile.Mushroom)
            {
                return new PuzzleFeedback(PuzzleOutcome.Progress, IsSmall ? "Pitter, patter. You're small." : "Stomp, stomp. You're big.");
            }

            IsSmall = !IsSmall;
            return new PuzzleFeedback(PuzzleOutcome.Progress, IsSmall ? "Shloop! You're tiny!" : "Whoomp! You're big again!");
        }

        private bool IsOnMap(PathPlace place) => place.Column >= 0 && place.Row >= 0 && place.Column < Columns && place.Row < Rows;

        private PathPlace PlaceOf(char mark)
        {
            int row = map.ToList().FindIndex(line => line.Contains(mark, StringComparison.Ordinal));
            return new PathPlace(map[row].IndexOf(mark, StringComparison.Ordinal), row);
        }
    }
}
