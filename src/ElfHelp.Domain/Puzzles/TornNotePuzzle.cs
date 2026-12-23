namespace ElfHelp.Domain.Puzzles
{
    // Home is the place the piece belongs, counting along the rows. QuarterTurns is clockwise from upright.
    public sealed record NotePiece(int Home, int QuarterTurns);

    public sealed class TornNotePuzzle : IPuzzle
    {
        private const int TurnsInACircle = 4;

        private readonly HintLadder hints;
        private readonly IReadOnlyList<NotePiece> start;
        private readonly List<NotePiece> pieces;

        public TornNotePuzzle(string id, string title, int columns, IReadOnlyList<string> noteText, IReadOnlyList<NotePiece> start, HintLadder hints)
        {
            Id = id;
            Title = title;
            Columns = columns;
            NoteText = noteText;
            this.start = start;
            this.hints = hints;
            pieces = [.. start];
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Tap a piece, then tap it again to turn it, or tap another piece to swap them.";

        public int Columns { get; }

        public int Rows => pieces.Count / Columns;

        public IReadOnlyList<string> NoteText { get; }

        // Listed by place, counting along the rows from the top left.
        public IReadOnlyList<NotePiece> Pieces => pieces;

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public bool IsInPlace(int place) => pieces[place] == new NotePiece(place, 0);

        public PuzzleFeedback Swap(int first, int second)
        {
            if (IsSolved || first == second)
            {
                return Feedback;
            }

            (pieces[first], pieces[second]) = (pieces[second], pieces[first]);
            return CountTry();
        }

        public PuzzleFeedback Turn(int place)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            NotePiece piece = pieces[place];
            pieces[place] = piece with { QuarterTurns = (piece.QuarterTurns + 1) % TurnsInACircle };
            return CountTry();
        }

        // Puts the pieces back. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            pieces.Clear();
            pieces.AddRange(start);
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The note has been torn to bits.");

        private PuzzleFeedback CountTry()
        {
            Attempts++;
            int inPlace = Enumerable.Range(0, pieces.Count).Count(IsInPlace);
            return Feedback = inPlace == pieces.Count
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "There! The note is whole again.")
                : new PuzzleFeedback(PuzzleOutcome.Progress, $"{inPlace} of {pieces.Count} pieces are in place.");
        }
    }
}
