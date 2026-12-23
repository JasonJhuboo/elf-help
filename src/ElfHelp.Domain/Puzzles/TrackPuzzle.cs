namespace ElfHelp.Domain.Puzzles
{
    // Counts from 0 at the top left.
    public readonly record struct TrackPlace(int Column, int Row);

    // Turns are quarter turns clockwise. An unturned straight runs across, and an unturned bend joins the left to the top.
    public sealed record TrackPiece(TrackPlace Place, bool IsBend, int Turns);

    // Turn the pieces of railway until a cart coming in on the left can roll all the way out on the right.
    public sealed class TrackPuzzle : IPuzzle
    {
        private const char BendMark = 'L';
        private const char StraightMark = 'I';
        private const int QuarterTurns = 4;

        // Left, up, right, down: each is one quarter turn on from the last.
        private static readonly IReadOnlyList<(int Across, int Down)> Ways = [(-1, 0), (0, -1), (1, 0), (0, 1)];

        private readonly HintLadder hints;
        private readonly IReadOnlyList<TrackPiece> start;
        private readonly List<TrackPiece> pieces;

        // Each row of the map is a line of pieces, L a bend and I a straight. The turns are given in the same order.
        public TrackPuzzle(string id, string title, IReadOnlyList<string> map, IReadOnlyList<int> turns, int entryRow, int exitRow, HintLadder hints)
        {
            Id = id;
            Title = title;
            this.hints = hints;
            Rows = map.Count;
            Columns = map[0].Length;
            EntryRow = entryRow;
            ExitRow = exitRow;
            Rocks = [.. PlacesWhere(map, mark => mark is not (BendMark or StraightMark))];
            start = [.. PlacesWhere(map, mark => mark is BendMark or StraightMark).Zip(turns, (place, turn) => new TrackPiece(place, map[place.Row][place.Column] == BendMark, turn))];
            pieces = [.. start];
            Route = Roll();
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Tap a piece of track to turn it. Get the cart from the left to the way out.";

        public int Columns { get; }

        public int Rows { get; }

        public int EntryRow { get; }

        public int ExitRow { get; }

        public IReadOnlyList<TrackPlace> Rocks { get; }

        public IReadOnlyList<TrackPiece> Pieces => pieces;

        // How far the cart would roll, in order.
        public IReadOnlyList<TrackPlace> Route { get; private set; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsJoined(TrackPlace place) => Route.Contains(place);

        public PuzzleFeedback Turn(int piece)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            pieces[piece] = pieces[piece] with { Turns = (pieces[piece].Turns + 1) % QuarterTurns };
            Attempts++;
            Route = Roll();
            return Feedback = Judge();
        }

        // Turns the pieces back. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            pieces.Clear();
            pieces.AddRange(start);
            Route = Roll();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The cart is ready to roll.");

        private static IEnumerable<TrackPlace> PlacesWhere(IReadOnlyList<string> map, Func<char, bool> isWanted) =>
            map.SelectMany((line, row) => line.Select((mark, column) => (mark, place: new TrackPlace(column, row))))
                .Where(cell => isWanted(cell.mark))
                .Select(cell => cell.place);

        // The two sides a piece joins, as places in the list of ways.
        private static (int First, int Second) EndsOf(TrackPiece piece) =>
            (piece.Turns % QuarterTurns, (piece.Turns + (piece.IsBend ? 1 : 2)) % QuarterTurns);

        private static int Opposite(int way) => (way + 2) % QuarterTurns;

        // Where a cart comes out after rolling in from a side, or null if the piece does not reach that side.
        private static int? WayOut(TrackPiece piece, int cameFrom)
        {
            (int first, int second) = EndsOf(piece);
            if (first == cameFrom)
            {
                return second;
            }

            return second == cameFrom ? first : null;
        }

        private List<TrackPlace> Roll()
        {
            List<TrackPlace> route = [];
            TrackPlace place = new TrackPlace(0, EntryRow);
            int cameFrom = 0;
            while (PieceAt(place) is { } piece && !route.Contains(place) && WayOut(piece, cameFrom) is { } way)
            {
                route.Add(place);
                place = new TrackPlace(place.Column + Ways[way].Across, place.Row + Ways[way].Down);
                cameFrom = Opposite(way);
            }

            if (place == new TrackPlace(Columns, ExitRow))
            {
                route.Add(place);
            }

            return route;
        }

        private TrackPiece? PieceAt(TrackPlace place) => pieces.Find(piece => piece.Place == place);

        private PuzzleFeedback Judge() => Route.Contains(new TrackPlace(Columns, ExitRow))
            ? new PuzzleFeedback(PuzzleOutcome.Solved, "Clickety-clack! The line is clear!")
            : new PuzzleFeedback(PuzzleOutcome.Progress, Route.Count == 0 ? "The cart can't even set off." : $"The cart can roll over {Route.Count} piece{(Route.Count == 1 ? string.Empty : "s")} of track.");
    }
}
