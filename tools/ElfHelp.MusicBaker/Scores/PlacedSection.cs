namespace ElfHelp.MusicBaker
{
    public sealed record PlacedSection(string Name, double StartBeat, double Beats)
    {
        public double EndBeat => StartBeat + Beats;
    }
}
