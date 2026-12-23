namespace ElfHelp.MusicBaker
{
    // A mastered loop as 16-bit stereo PCM (interleaved L, R), with the levels measured on those 16-bit samples and the
    // corrections the master bus made (limiter depth, make-up gain, balance pulled back towards the centre).
    public sealed record MasterResult(
        short[] Interleaved,
        int Frames,
        double LoudnessLufs,
        double TruePeakDbtp,
        double SamplePeakDbfs,
        double LimiterReductionDb,
        double MakeUpGainDb,
        double BalanceCorrectionDb,
        int ClippedSamples);
}
