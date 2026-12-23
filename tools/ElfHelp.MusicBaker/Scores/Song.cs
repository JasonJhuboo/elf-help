namespace ElfHelp.MusicBaker
{
    public sealed record Song(
        string Id,
        string Title,
        string Key,
        int BeatsPerMinute,
        Metre Metre,
        string Hall,
        int Seed,
        IReadOnlyList<VoicePart> Parts,
        IReadOnlyList<Section> Sections,
        double SwingRatio = Swing.Straight,
        double PeakCeilingDbtp = Mastering.CeilingDbtp);
}
