namespace ElfHelp.Domain.Puzzles
{
    // Counts from 0 at the top left.
    public readonly record struct GladePlace(int Column, int Row);

    // LeansRight is a mirror like /, otherwise it is like \.
    public sealed record Mirror(GladePlace Place, bool LeansRight);

    // A moonbeam comes in from the left and bounces off mirrors. It must light every flower on its way to the crystal.
    public sealed class BeamPuzzle : IPuzzle
    {
        private const char TreeMark = '#';
        private const char FlowerMark = '*';
        private const char CrystalMark = 'G';
        private const char RightLeaning = '/';
        private const char LeftLeaning = '\\';

        private readonly HintLadder hints;
        private readonly IReadOnlyList<Mirror> start;
        private readonly List<Mirror> mirrors;
        private readonly int longestBeam;

        // Each row is a line of the map: # a tree, * a flower, G the crystal, / and \ mirrors, and anything else open snow.
        public BeamPuzzle(string id, string title, IReadOnlyList<string> map, int beamRow, HintLadder hints)
        {
            Id = id;
            Title = title;
            this.hints = hints;
            Rows = map.Count;
            Columns = map[0].Length;
            BeamRow = beamRow;
            Trees = PlacesMarked(map, TreeMark);
            Flowers = PlacesMarked(map, FlowerMark);
            Crystal = PlacesMarked(map, CrystalMark).Single();
            start = [.. PlacesMarked(map, RightLeaning).Select(place => new Mirror(place, true)), .. PlacesMarked(map, LeftLeaning).Select(place => new Mirror(place, false))];
            mirrors = [.. start];
            longestBeam = Rows * Columns * 2;
            Beam = Shine();
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Tap a mirror to turn it. Light every flower, then the big crystal.";

        public int Columns { get; }

        public int Rows { get; }

        public int BeamRow { get; }

        public IReadOnlyList<GladePlace> Trees { get; }

        public IReadOnlyList<GladePlace> Flowers { get; }

        public GladePlace Crystal { get; }

        public IReadOnlyList<Mirror> Mirrors => mirrors;

        // Every place the light passes, in order. The last is off the map unless a tree or the crystal stopped it.
        public IReadOnlyList<GladePlace> Beam { get; private set; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsLit(GladePlace place) => Beam.Contains(place);

        public PuzzleFeedback Turn(int mirror)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            mirrors[mirror] = mirrors[mirror] with { LeansRight = !mirrors[mirror].LeansRight };
            Attempts++;
            Beam = Shine();
            return Feedback = Judge();
        }

        // Turns the mirrors back. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            mirrors.Clear();
            mirrors.AddRange(start);
            Beam = Shine();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The moonlight is going the wrong way.");

        private static GladePlace[] PlacesMarked(IReadOnlyList<string> map, char mark) =>
        [
            .. map.SelectMany((line, row) => line.Select((symbol, column) => (symbol, place: new GladePlace(column, row))))
                .Where(cell => cell.symbol == mark)
                .Select(cell => cell.place),
        ];

        private List<GladePlace> Shine()
        {
            List<GladePlace> beam = [];
            GladePlace place = new GladePlace(0, BeamRow);
            (int Across, int Down) way = (1, 0);
            beam.Add(place);
            while (!StopsAt(place) && beam.Count < longestBeam)
            {
                way = Bounce(place, way);
                place = new GladePlace(place.Column + way.Across, place.Row + way.Down);
                beam.Add(place);
            }

            return beam;
        }

        private bool StopsAt(GladePlace place) =>
            place.Column < 0 || place.Row < 0 || place.Column >= Columns || place.Row >= Rows || place == Crystal || Trees.Contains(place);

        private (int Across, int Down) Bounce(GladePlace place, (int Across, int Down) way) =>
            mirrors.Find(mirror => mirror.Place == place) switch
            {
                null => way,
                { LeansRight: true } => (-way.Down, -way.Across),
                _ => (way.Down, way.Across),
            };

        private PuzzleFeedback Judge()
        {
            int lit = Flowers.Count(IsLit);
            if (!IsLit(Crystal))
            {
                return new PuzzleFeedback(PuzzleOutcome.Progress, $"{lit} of {Flowers.Count} flowers are lit.");
            }

            return lit == Flowers.Count
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "The crystal is shining! The whole forest lights up!")
                : new PuzzleFeedback(PuzzleOutcome.WrongWay, $"The light reaches the crystal, but only {lit} of {Flowers.Count} flowers are lit.");
        }
    }
}
