namespace ElfHelp.MusicBaker
{
    public sealed record ChordSlot(string Symbol, double StartBeat, double Beats)
    {
        public double EndBeat => StartBeat + Beats;
    }
}
