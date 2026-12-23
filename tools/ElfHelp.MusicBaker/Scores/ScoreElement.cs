namespace ElfHelp.MusicBaker
{
    // One token of written music: a note or chord (Keys), a rest (no keys), or a bar line (no keys, no length).
    public sealed record ScoreElement(IReadOnlyList<int> Keys, double Beats)
    {
        public static ScoreElement BarLine { get; } = new ScoreElement(Array.Empty<int>(), 0);

        public bool IsBarLine => Beats == 0;
    }
}
