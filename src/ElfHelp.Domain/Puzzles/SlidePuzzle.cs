namespace ElfHelp.Domain.Puzzles
{
    public enum SlideDirection
    {
        Up,
        Left,
        Right,
        Down,
    }

    // Counts from 0 at the top left.
    public readonly record struct IcePlace(int Column, int Row);

    // Somebody on slippery ice, who keeps going until something stops them.
    public sealed class SlidePuzzle : IPuzzle
    {
        private const char Iceberg = '#';
        private const char StartMark = 'S';
        private const char GoalMark = 'G';

        private readonly HintLadder hints;
        private readonly IcePlace start;

        // Each row is a line of the map: # an iceberg, S the start, G the goal and anything else open ice.
        public SlidePuzzle(string id, string title, IReadOnlyList<string> map, HintLadder hints)
        {
            Id = id;
            Title = title;
            this.hints = hints;
            Rows = map.Count;
            Columns = map[0].Length;
            Icebergs = [.. PlacesMarked(map, Iceberg)];
            start = PlacesMarked(map, StartMark).Single();
            Goal = PlacesMarked(map, GoalMark).Single();
            Slider = start;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Pick a way to push off. Waddles slides until something gets in the way!";

        public int Columns { get; }

        public int Rows { get; }

        public IReadOnlyList<IcePlace> Icebergs { get; }

        public IcePlace Goal { get; }

        public IcePlace Slider { get; private set; }

        public bool IsSolved => Slider == Goal;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public PuzzleFeedback Slide(SlideDirection direction)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            IcePlace before = Slider;
            while (!IsSolved && IsOpen(NextTo(Slider, direction)))
            {
                Slider = NextTo(Slider, direction);
            }

            Attempts += Slider == before ? 0 : 1;
            return Feedback = Judge(before);
        }

        // Back to the start. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            Slider = start;
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "\"Ready when you are! Which way?\"");

        private static IEnumerable<IcePlace> PlacesMarked(IReadOnlyList<string> map, char mark) =>
            map.SelectMany((line, row) => line.Select((symbol, column) => (symbol, place: new IcePlace(column, row))))
                .Where(cell => cell.symbol == mark)
                .Select(cell => cell.place);

        private static IcePlace NextTo(IcePlace place, SlideDirection direction) => direction switch
        {
            SlideDirection.Up => place with { Row = place.Row - 1 },
            SlideDirection.Down => place with { Row = place.Row + 1 },
            SlideDirection.Left => place with { Column = place.Column - 1 },
            _ => place with { Column = place.Column + 1 },
        };

        private bool IsOpen(IcePlace place) =>
            place.Column >= 0 && place.Column < Columns && place.Row >= 0 && place.Row < Rows && !Icebergs.Contains(place);

        private PuzzleFeedback Judge(IcePlace before)
        {
            if (IsSolved)
            {
                return new PuzzleFeedback(PuzzleOutcome.Solved, "\"Got the jetty! I'm home!\"");
            }

            return Slider == before
                ? new PuzzleFeedback(PuzzleOutcome.NotAllowed, "\"Bonk! I can't go that way.\"")
                : new PuzzleFeedback(PuzzleOutcome.Progress, "\"Wheeeee! ...Bump. Where next?\"");
        }
    }
}
