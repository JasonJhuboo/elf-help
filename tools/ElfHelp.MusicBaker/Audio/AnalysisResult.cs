namespace ElfHelp.MusicBaker
{
    // Self-check measurements of a mastered loop. Correlation: +1 is mono, 0 unrelated, below 0 out of phase. SideToMidDb:
    // the stereo width (side energy against mid). BalanceDb: left energy against right (positive leans left). Bands: share
    // of the energy per band, in percent. Seam: the jump from the last sample back to the first, against the 99.9th
    // percentile of the sample-to-sample steps inside the loop.
    public sealed record AnalysisResult(
        double Correlation,
        double SideToMidDb,
        double BalanceDb,
        double DcLeft,
        double DcRight,
        IReadOnlyList<(string Band, double Percent)> Bands,
        double SeamStepLsb,
        double TypicalStepLsb);
}
