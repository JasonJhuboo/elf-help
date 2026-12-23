namespace ElfHelp.MusicBaker
{
    // A track's orchestral mix as one seamless loop (before mastering).
    public sealed record MixResult(StereoLoop Mix, IReadOnlyList<StemReport> Stems);
}
