namespace ElfHelp.Domain.Puzzles
{
    // Turn a whole globe on its side, and everything loose inside tumbles. Get the key to fall into the keyhole.
    public sealed class TurningPuzzle : IPuzzle
    {
        private const char WallMark = '#';
        private const char KeyMark = 'K';
        private const char KeyholeMark = 'G';
        private const int QuarterTurns = 4;

        // Which way is down on the map after each quarter turn clockwise.
        private static readonly IReadOnlyList<(int Across, int Down)> Falls = [(0, 1), (1, 0), (0, -1), (-1, 0)];

        private readonly HintLadder hints;
        private readonly PathPlace start;

        // A square map: # a wall, K the key, G the keyhole and anything else empty. The key must already rest on something.
        public TurningPuzzle(string id, string title, IReadOnlyList<string> map, HintLadder hints)
        {
            Id = id;
            Title = title;
            this.hints = hints;
            Size = map.Count;
            Walls = PlacesMarked(map, WallMark);
            start = PlacesMarked(map, KeyMark).Single();
            Keyhole = PlacesMarked(map, KeyholeMark).Single();
            Key = start;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Turn the globe. The key falls until something stops it.";

        public int Size { get; }

        public IReadOnlyList<PathPlace> Walls { get; }

        public PathPlace Keyhole { get; }

        public PathPlace Key { get; private set; }

        // Quarter turns clockwise since the start; below zero for the other way. It keeps counting so that a picture can turn smoothly.
        public int Turns { get; private set; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public PuzzleFeedback Turn(bool clockwise)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            Turns += clockwise ? 1 : -1;
            Attempts++;
            Key = Fall();
            return Feedback = Key == Keyhole
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "Click! The key turns, and the globe begins to hum!")
                : new PuzzleFeedback(PuzzleOutcome.Progress, "Tumble, tumble, clunk!");
        }

        // The right way up again. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            Key = start;
            Turns = 0;
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The key is lying at the bottom.");

        private static PathPlace[] PlacesMarked(IReadOnlyList<string> map, char mark) =>
        [
            .. map.SelectMany((line, row) => line.Select((symbol, column) => (symbol, place: new PathPlace(column, row))))
                .Where(cell => cell.symbol == mark)
                .Select(cell => cell.place),
        ];

        private PathPlace Fall()
        {
            (int across, int down) = Falls[((Turns % QuarterTurns) + QuarterTurns) % QuarterTurns];
            PathPlace place = Key;
            PathPlace next = new PathPlace(place.Column + across, place.Row + down);
            while (place != Keyhole && IsOpen(next))
            {
                place = next;
                next = new PathPlace(place.Column + across, place.Row + down);
            }

            return place;
        }

        private bool IsOpen(PathPlace place) =>
            place.Column >= 0 && place.Row >= 0 && place.Column < Size && place.Row < Size && !Walls.Contains(place);
    }
}
