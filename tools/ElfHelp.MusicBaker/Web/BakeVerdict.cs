namespace ElfHelp.MusicBaker
{
    // The pass/fail rules of the self-checks, applied to a baked track (see BakeVerdict.Problems for the thresholds).
    public static class BakeVerdict
    {
        public const double LoudnessToleranceLu = 1.5;
        public const double MinCorrelation = 0.2;
        // A mix of mostly centred instruments measures up to 0.99;
        // a collapsed (mono) mix measures 1.00.
        public const double MaxCorrelation = 0.995;
        public const double MaxDc = 0.001;
        public const double MaxBalanceDb = 3.0;
        // The decoded audio around the loop start against that around the loop end (the same samples before encoding). A
        // misplaced loop compares unrelated audio, about +3 dB; what remains of a right one is the codec's waveform noise,
        // which a perceptual codec does not keep small: Opus at 96 kbit/s measures -16 to -30 dB,
        // MP3 at 128 kbit/s -20 to -30 dB, while all of them sound alike and join without a click (the
        // junction step ratio below is the click test). -12 dB still tells a right loop from a wrong one by 15 dB.
        public const double MaxDecodedSeamErrorDb = -12;
        public const double MaxJunctionStepRatio = 1.5;
        public const double MaxLengthErrorMilliseconds = 5;

        public static IReadOnlyList<string> Problems(ScoreTrack score, MasterResult master, AnalysisResult analysis, IReadOnlyList<EncodedCheck> encoded, int padFrames)
        {
            List<string> problems = new List<string>();
            if (Math.Abs(master.LoudnessLufs - Mastering.TargetLufs) > LoudnessToleranceLu)
            {
                problems.Add($"{score.Id}: loudness {master.LoudnessLufs:0.0} LUFS is outside {Mastering.TargetLufs} +/- {LoudnessToleranceLu}.");
            }

            if (master.TruePeakDbtp > Mastering.CeilingDbtp)
            {
                problems.Add($"{score.Id}: true peak {master.TruePeakDbtp:0.00} dBTP is above {Mastering.CeilingDbtp} dBTP.");
            }

            if (master.ClippedSamples > 0)
            {
                problems.Add($"{score.Id}: {master.ClippedSamples} samples clipped.");
            }

            if (analysis.Correlation < MinCorrelation || analysis.Correlation > MaxCorrelation)
            {
                problems.Add($"{score.Id}: stereo correlation {analysis.Correlation:0.00} is outside {MinCorrelation}..{MaxCorrelation} (near-mono or phasey).");
            }

            if (Math.Abs(analysis.BalanceDb) > MaxBalanceDb)
            {
                problems.Add($"{score.Id}: the mix leans {(analysis.BalanceDb > 0 ? "left" : "right")} by {Math.Abs(analysis.BalanceDb):0.0} dB.");
            }

            if (Math.Abs(analysis.DcLeft) > MaxDc || Math.Abs(analysis.DcRight) > MaxDc)
            {
                problems.Add($"{score.Id}: DC offset {analysis.DcLeft:0.00000} / {analysis.DcRight:0.00000}.");
            }

            if (analysis.SeamStepLsb > Math.Max(analysis.TypicalStepLsb, 32))
            {
                problems.Add($"{score.Id}: the loop seam jumps {analysis.SeamStepLsb} LSB (typical step {analysis.TypicalStepLsb}).");
            }

            problems.AddRange(EncodedProblems(score.Id, encoded, padFrames));
            return problems;
        }

        // The checks of the encoded web files against the padded master.
        public static IReadOnlyList<string> EncodedProblems(string trackId, IReadOnlyList<EncodedCheck> encoded, int padFrames)
        {
            List<string> problems = new List<string>();
            foreach (EncodedCheck check in encoded)
            {
                if (Math.Abs(check.DelayFrames) >= padFrames)
                {
                    problems.Add($"{trackId} {check.Format}: decoder delay {check.DelayFrames} frames is not covered by the {padFrames}-frame padding.");
                }

                // The player loops at the manifest's sample positions, so the decoded file must be as long as the padded master
                // (Opus is coded at 48 kHz and trimmed by its end granule; a decoder that ignored that would shift the loop end).
                double lengthErrorMs = (check.DecodedFrames - check.ExpectedFrames) * 1000.0 / AudioMath.SampleRate;
                if (Math.Abs(lengthErrorMs) > MaxLengthErrorMilliseconds)
                {
                    problems.Add($"{trackId} {check.Format}: decoded length is {lengthErrorMs:0.0} ms off the master's.");
                }

                if (check.SeamErrorDb > MaxDecodedSeamErrorDb)
                {
                    problems.Add($"{trackId} {check.Format}: decoded loop start and end differ by {check.SeamErrorDb:0.0} dB.");
                }

                if (check.JunctionStepRatio > MaxJunctionStepRatio)
                {
                    problems.Add($"{trackId} {check.Format}: the decoded loop junction jumps {check.JunctionStepRatio:0.00}x the typical step.");
                }
            }

            return problems;
        }
    }
}
