namespace ElfHelp.MusicBaker
{
    // A named stretch of a song: its chords bar by bar and the written music of every voice that plays; the rest are silent.
    public sealed record Section(string Name, string Chords, IReadOnlyDictionary<string, string> Scores);
}
