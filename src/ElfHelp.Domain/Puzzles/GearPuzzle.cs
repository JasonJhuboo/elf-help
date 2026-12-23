namespace ElfHelp.Domain.Puzzles
{
    // The fixed drive gear and machine gear, the empty pegs between them and the loose gears to hand.
    public sealed record GearBoard(
        PlacedGear Driver,
        Spin DriverSpin,
        PlacedGear Machine,
        Spin WantedSpin,
        IReadOnlyList<Peg> Pegs,
        IReadOnlyList<GearSize> LooseGears);

    public sealed class GearPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly Dictionary<string, PlacedGear> placed = [];

        public GearPuzzle(string id, string title, GearBoard board, HintLadder hints)
        {
            Id = id;
            Title = title;
            Board = board;
            this.hints = hints;
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Put gears on the pegs to carry the turning to the toy machine. Touching gears turn opposite ways.";

        public GearBoard Board { get; }

        public IReadOnlyCollection<PlacedGear> PlacedGears => placed.Values;

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        public int Spare(GearSize size) => Board.LooseGears.Count(gear => gear == size) - placed.Values.Count(gear => gear.Size == size);

        // Includes the drive gear and the machine gear, by their peg ids.
        public Spin SpinOf(string pegId) => Motion().SpinOf(pegId);

        // Placing on a full peg swaps the old gear back into the box.
        public PuzzleFeedback Place(string pegId, GearSize size)
        {
            if (IsSolved)
            {
                return Feedback;
            }

            PlacedGear gear = new PlacedGear(Board.Pegs.Single(peg => peg.Id == pegId), size);
            string? problem = WhyNot(gear);
            if (problem is not null)
            {
                Attempts++;
                return Feedback = new PuzzleFeedback(PuzzleOutcome.NotAllowed, problem);
            }

            placed[pegId] = gear;
            Attempts++;
            return Feedback = Judge();
        }

        public PuzzleFeedback Remove(string pegId)
        {
            if (IsSolved || !placed.Remove(pegId))
            {
                return Feedback;
            }

            return Feedback = Judge();
        }

        // Clears the pegs. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            placed.Clear();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The toy machine is waiting for its gears.");

        private string? WhyNot(PlacedGear gear)
        {
            bool isInBox = Spare(gear.Size) > 0 || placed.GetValueOrDefault(gear.Peg.Id)?.Size == gear.Size;
            if (!isInBox)
            {
                return "You have no more gears of that size.";
            }

            IEnumerable<PlacedGear> neighbours = [Board.Driver, Board.Machine, .. placed.Values.Where(other => other.Peg.Id != gear.Peg.Id)];
            return neighbours.Any(gear.Overlaps) ? "Bonk! That gear is too big to fit there." : null;
        }

        private GearMotion Motion() => GearTrain.Turn(Board.Driver, Board.DriverSpin, [Board.Machine, .. placed.Values]);

        private PuzzleFeedback Judge()
        {
            GearMotion motion = Motion();
            if (motion.IsJammed)
            {
                return new PuzzleFeedback(PuzzleOutcome.Jammed, "Crunch! The gears are pushing against each other. Nothing can move.");
            }

            Spin machine = motion.SpinOf(Board.Machine.Peg.Id);
            if (machine == Spin.Still)
            {
                return new PuzzleFeedback(PuzzleOutcome.Progress, "Click! The turning has not reached the toy machine yet.");
            }

            return machine == Board.WantedSpin
                ? new PuzzleFeedback(PuzzleOutcome.Solved, "Whirr, clunk, ding! The toy machine is working!")
                : new PuzzleFeedback(PuzzleOutcome.WrongWay, "Uh-oh! The machine is going backwards. Try a different number of gears.");
        }
    }
}
