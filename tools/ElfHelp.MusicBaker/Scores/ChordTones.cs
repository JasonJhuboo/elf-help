namespace ElfHelp.MusicBaker
{
    // The pitch classes named by a chord symbol such as "Em7" or "D7/F#".
    public sealed class ChordTones
    {
        private const int Ninth = 2;

        private static readonly Dictionary<string, int[]> Intervals = new Dictionary<string, int[]>(StringComparer.Ordinal)
        {
            [""] = new[] { 0, 4, 7 },
            ["m"] = new[] { 0, 3, 7 },
            ["6"] = new[] { 0, 4, 7, 9 },
            ["m6"] = new[] { 0, 3, 7, 9 },
            ["7"] = new[] { 0, 4, 7, 10 },
            ["m7"] = new[] { 0, 3, 7, 10 },
            ["maj7"] = new[] { 0, 4, 7, 11 },
            ["dim"] = new[] { 0, 3, 6, 9 },
            ["sus"] = new[] { 0, 5, 7 },
        };

        private readonly HashSet<int> pitchClasses;
        private readonly int root;

        private ChordTones(int root, HashSet<int> pitchClasses)
        {
            this.root = root;
            this.pitchClasses = pitchClasses;
        }

        public static ChordTones Parse(string symbol)
        {
            string[] parts = symbol.Split('/');
            (int root, int length) = PitchName.ReadPitchClass(parts[0]);
            int[] intervals = Intervals.TryGetValue(parts[0][length..], out int[]? known) ? known : throw new FormatException($"Unknown chord '{symbol}'.");
            HashSet<int> tones = intervals.Select(interval => (root + interval) % 12).ToHashSet();
            if (parts.Length > 1)
            {
                tones.Add(PitchName.ReadPitchClass(parts[1]).PitchClass);
            }

            return new ChordTones(root, tones);
        }

        public bool Contains(int key) => pitchClasses.Contains(key % 12);

        public bool ContainsOrColours(int key) => Contains(key) || key % 12 == (root + Ninth) % 12;
    }
}
