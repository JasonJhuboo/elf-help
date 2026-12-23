namespace ElfHelp.MusicBaker
{
    // How one layer went into the mix: its own loudness as rendered, the gain that set it to its level, and its seat.
    public sealed record StemReport(string Name, int Notes, double RenderedLufs, double AppliedGainDb, double Pan, double Depth);
}
