namespace ElfHelp.MusicBaker
{
    public sealed record TrackBakeResult(
        ScoreTrack Score,
        HarmonyFindings Harmony,
        MasterResult Master,
        AnalysisResult Analysis,
        IReadOnlyList<StemReport> Stems,
        IReadOnlyList<EncodedCheck> Encoded,
        IReadOnlyList<string> Problems);
}
