namespace ElfHelp.Domain.Puzzles
{
    // Picks the clearer hint as tries or time stuck mount up, whichever is further along.
    public sealed class HintLadder
    {
        public static readonly TimeSpan TimePerLevel = TimeSpan.FromSeconds(60);

        private readonly IReadOnlyList<string> hints;
        private readonly int attemptsPerLevel;

        public HintLadder(int attemptsPerLevel, string nudge, string clearer, string clearest)
        {
            this.attemptsPerLevel = attemptsPerLevel;
            hints = [nudge, clearer, clearest];
        }

        public PuzzleHint Choose(int attempts, TimeSpan timeStuck)
        {
            int byAttempts = attempts / attemptsPerLevel;
            int byTime = (int)(timeStuck / TimePerLevel);
            int step = Math.Clamp(Math.Max(byAttempts, byTime), 0, hints.Count - 1);
            return new PuzzleHint(step + 1, hints[step]);
        }
    }
}
