namespace ElfHelp.MusicBaker
{
    // How the accompaniment spells a chord: its bass note, the bass's second note, and the upper notes from low to high.
    public sealed record Voicing(string Bass, string AlternateBass, IReadOnlyList<string> Upper)
    {
        public static Voicing Of(string bass, string alternateBass, string upper) => new Voicing(bass, alternateBass, upper.Split(' '));
    }
}
