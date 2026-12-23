using System.Globalization;
using System.Text;

namespace ElfHelp.MusicBaker
{
    // Everything measured about one baked track, as text for the console.
    public static class ReportWriter
    {
        public static string Write(TrackBakeResult result)
        {
            StringBuilder report = new StringBuilder();
            ScoreTrack score = result.Score;
            MasterResult master = result.Master;
            AnalysisResult analysis = result.Analysis;
            Line(report, $"{score.Id}: {score.Title}, {score.Song.Key}, {score.Song.BeatsPerMinute} bpm, {score.TotalBeats / score.Song.Metre.BeatsPerBar:0} bars");
            Line(report, $"  length      {master.Frames / (double)AudioMath.SampleRate:0.000} s ({master.Frames} samples)");
            Line(report, $"  loudness    {master.LoudnessLufs:0.00} LUFS integrated, true peak {master.TruePeakDbtp:0.00} dBTP, limiter {master.LimiterReductionDb:0.0} dB, clipped {master.ClippedSamples}");
            Line(report, $"  harmony     {result.Harmony.NotesRead} tuned notes, {result.Harmony.PairsCompared} sounding pairs, {result.Harmony.Problems.Count} clashes");
            Line(report, $"  loop join   step {analysis.SeamStepLsb:0} LSB (usual largest {analysis.TypicalStepLsb:0})");
            Line(report, $"  image       correlation {analysis.Correlation:0.00}, balance {analysis.BalanceDb:+0.0;-0.0} dB");
            Line(report, $"  spectrum    {string.Join(", ", analysis.Bands.Select(band => string.Create(CultureInfo.InvariantCulture, $"{band.Band} {band.Percent:0.0}%")))}");
            result.Encoded.ToList().ForEach(check => Encoded(report, check));
            score.Sections.ToList().ForEach(section => SectionLoudness(report, section, score, master));
            result.Stems.ToList().ForEach(stem => Line(report, $"  stem        {stem.Name} [{stem.Notes} notes, {stem.RenderedLufs:0.0} LUFS, gain {stem.AppliedGainDb:+0.0;-0.0} dB]"));
            result.Problems.ToList().ForEach(problem => Line(report, $"  PROBLEM     {problem}"));
            return report.ToString();
        }

        private static void Encoded(StringBuilder report, EncodedCheck check) => Line(report,
            $"  {check.Format,-11} {check.Bytes} bytes, {check.KilobitsPerSecond:0} kbit/s, decoded {check.DecodedFrames} of {check.ExpectedFrames} samples, delay {check.DelayFrames}, join error {check.SeamErrorDb:0.0} dB, join step {check.JunctionStepRatio:0.00}x, true peak {check.DecodedTruePeakDbtp:0.00} dBTP");

        private static void SectionLoudness(StringBuilder report, PlacedSection section, ScoreTrack score, MasterResult master)
        {
            StereoLoop audio = Mastering.FromPcm16(master.Interleaved);
            Range samples = SampleAt(section.StartBeat, score)..SampleAt(section.EndBeat, score);
            double loudness = LoudnessMeter.Integrated(audio.Left[samples], audio.Right[samples], AudioMath.SampleRate, false);
            Line(report, $"  section     {section.Name}: {section.Beats / score.Song.Metre.BeatsPerBar:0} bars, {loudness:0.0} LUFS");
        }

        private static int SampleAt(double beat, ScoreTrack score) => (int)Math.Round(beat * score.SecondsPerBeat * AudioMath.SampleRate);

        private static void Line(StringBuilder report, FormattableString text) => report.AppendLine(text.ToString(CultureInfo.InvariantCulture));
    }
}
