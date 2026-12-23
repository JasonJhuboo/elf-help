namespace ElfHelp.MusicBaker
{
    public sealed record MusicManifest(IReadOnlyList<ManifestTrack> Tracks);

    // Loop points are positions in the decoded file: the loop sits between its two pads.
    public sealed record ManifestTrack(
        string Id,
        string Title,
        double DurationSeconds,
        int SampleRate,
        int LoopStartSample,
        int LoopEndSample,
        int TotalSamples,
        IReadOnlyList<ManifestFile> Files);

    public sealed record ManifestFile(string Format, string Url, string Mime, long Bytes);
}
