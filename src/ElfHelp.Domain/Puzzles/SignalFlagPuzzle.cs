namespace ElfHelp.Domain.Puzzles
{
    // A message in signal flags. Each flag is a number standing for one letter, and the same flag always means the same letter.
    public sealed class SignalFlagPuzzle : IPuzzle
    {
        private readonly HintLadder hints;
        private readonly string answer;
        private readonly string message;
        private readonly Dictionary<int, char> readings = [];

        // The flag numbered n stands for the nth letter of flagLetters. Pages are words whose meaning the player has to match up.
        public SignalFlagPuzzle(string id, string title, string flagLetters, string message, IReadOnlyList<string> pages, HintLadder hints)
        {
            Id = id;
            Title = title;
            answer = flagLetters;
            this.message = message;
            this.hints = hints;
            Message = [.. message.Split(' ').Select(InFlags)];
            Pages = [.. pages.Select(InFlags)];
            PageWords = [.. pages.Order(StringComparer.Ordinal)];
            Letters = [.. flagLetters.Order()];
            Feedback = Start();
        }

        public string Id { get; }

        public string Title { get; }

        public string Instructions => "Tap a flag, then its letter. The loose pages spell the three words, but which is which?";

        // Each word as its flags.
        public IReadOnlyList<IReadOnlyList<int>> Message { get; }

        public IReadOnlyList<IReadOnlyList<int>> Pages { get; }

        // The words on the pages, in alphabetical order so as not to give the game away.
        public IReadOnlyList<string> PageWords { get; }

        public IReadOnlyList<char> Letters { get; }

        public bool IsSolved => Feedback.Outcome == PuzzleOutcome.Solved;

        public int Attempts { get; private set; }

        public PuzzleFeedback Feedback { get; private set; }

        // Null until the player gives the flag a letter.
        public char? ReadingOf(int flag) => readings.TryGetValue(flag, out char letter) ? letter : null;

        public bool IsUsed(char letter) => readings.ContainsValue(letter);

        // A letter already given to another flag moves to this one.
        public PuzzleFeedback Read(int flag, char letter)
        {
            if (IsSolved || ReadingOf(flag) == letter)
            {
                return Feedback;
            }

            foreach (int other in readings.Where(reading => reading.Value == letter).Select(reading => reading.Key).ToArray())
            {
                readings.Remove(other);
            }

            readings[flag] = letter;
            Attempts++;
            return Feedback = Judge();
        }

        // Rubs out every letter. Attempts are kept, so hints stay as clear as they were.
        public void Reset()
        {
            readings.Clear();
            Feedback = Start();
        }

        public PuzzleHint Hint(TimeSpan timeStuck) => hints.Choose(Attempts, timeStuck);

        private static PuzzleFeedback Start() => new PuzzleFeedback(PuzzleOutcome.Ready, "The same flag always means the same letter.");

        private int[] InFlags(string word) => [.. word.Select(letter => answer.IndexOf(letter, StringComparison.Ordinal))];

        private PuzzleFeedback Judge()
        {
            if (readings.Count < answer.Length)
            {
                return new PuzzleFeedback(PuzzleOutcome.Progress, $"{readings.Count} of {answer.Length} flags have a letter.");
            }

            int right = readings.Count(reading => answer[reading.Key] == reading.Value);
            return right == answer.Length
                ? new PuzzleFeedback(PuzzleOutcome.Solved, $"It says \"{message}\"!")
                : new PuzzleFeedback(PuzzleOutcome.WrongWay, $"{right} of {answer.Length} letters are right. Check the pages again.");
        }
    }
}
