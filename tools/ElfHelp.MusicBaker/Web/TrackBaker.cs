namespace ElfHelp.MusicBaker
{
    // Bakes one song end to end: score, harmony check, mix, master, web files, measurements.
    public sealed class TrackBaker
    {
        private readonly TrackMixer mixer;
        private readonly WebFileWriter webFiles;

        public TrackBaker(TrackMixer mixer, WebFileWriter webFiles)
        {
            this.mixer = mixer;
            this.webFiles = webFiles;
        }

        public TrackBakeResult Bake(Song song)
        {
            ScoreTrack score = SongAssembler.Assemble(song);
            HarmonyFindings harmony = HarmonyCheck.Inspect(score);
            MixResult mix = mixer.Mix(score);
            MasterResult master = Mastering.Master(mix.Mix, song.Seed, song.PeakCeilingDbtp);
            AnalysisResult analysis = AudioAnalysis.Analyze(master.Interleaved);
            IReadOnlyList<EncodedCheck> encoded = webFiles.Write(song.Id, master);
            List<string> problems = harmony.Problems
                .Concat(SilentStems(song.Id, mix.Stems))
                .Concat(BakeVerdict.Problems(score, master, analysis, encoded, WebFileWriter.PadFrames))
                .ToList();
            return new TrackBakeResult(score, harmony, master, analysis, mix.Stems, encoded, problems);
        }

        private static IEnumerable<string> SilentStems(string id, IReadOnlyList<StemReport> stems) =>
            stems.Where(stem => stem.RenderedLufs <= LoudnessMeter.SilenceLufs + 1).Select(stem => $"{id}: '{stem.Name}' rendered silent.");
    }
}
