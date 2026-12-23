namespace ElfHelp.MusicBaker
{
    // Mixes a track: every layer is rendered as its own stem, set to its level by measured loudness (so a quiet
    // SoundFont preset and a loud one sit where the arrangement says), placed in depth (instruments further back are a
    // little quieter, duller and wetter), then folded onto the loop: the stem is rendered from just before the loop start
    // to a few seconds past its end, and every sample is added at its position modulo the loop length, so release tails
    // past the end land on the start (overlap-add) exactly as they would when the loop repeats. The summed reverb send
    // goes through the hall circularly, which wraps the reverb tail the same way.
    public sealed class TrackMixer
    {
        public const double TailSeconds = 7.0;

        // Loudness a layer at 0 dB is set to before the master bus.
        public const double StemReferenceLufs = -23;

        private readonly StemRenderer renderer;

        public TrackMixer(StemRenderer renderer)
        {
            this.renderer = renderer;
        }

        public static int LoopSamples(ScoreTrack score) => (int)Math.Round(score.DurationSeconds * AudioMath.SampleRate);

        public MixResult Mix(ScoreTrack score)
        {
            IReadOnlyList<PerformanceLayer> layers = Arranger.Arrange(score);
            int loopLength = LoopSamples(score);
            int preRoll = (int)Math.Round(Arranger.PreRollSeconds * AudioMath.SampleRate);
            int total = preRoll + loopLength + (int)Math.Round(TailSeconds * AudioMath.SampleRate);
            StereoLoop dry = new StereoLoop(loopLength);
            StereoLoop send = new StereoLoop(loopLength);
            List<StemReport> stems = new List<StemReport>();

            foreach (PerformanceLayer layer in layers)
            {
                (float[] left, float[] right) = renderer.Render(layer, total, Arranger.PreRollSeconds);
                double[] stemLeft = left.Select(sample => (double)sample).ToArray();
                double[] stemRight = right.Select(sample => (double)sample).ToArray();

                double loudness = LoudnessMeter.Integrated(stemLeft, stemRight, AudioMath.SampleRate, false);
                if (loudness <= LoudnessMeter.SilenceLufs + 1)
                {
                    stems.Add(new StemReport(layer.Name, layer.SourceNotes, loudness, 0, layer.Pan, layer.Depth));
                    continue;
                }

                double gainDb = StemReferenceLufs + layer.GainDb - loudness;
                double gain = AudioMath.DbToGain(gainDb);
                double dryGain = gain * (1 - 0.3 * layer.Depth);
                double sendGain = gain * (0.22 + 0.5 * layer.Depth);
                double cutoff = 20000 * (1 - 0.5 * layer.Depth);
                double smoothing = Math.Exp(-2 * Math.PI * cutoff / AudioMath.SampleRate);
                double lowLeft = 0;
                double lowRight = 0;
                for (int index = 0; index < total; index++)
                {
                    lowLeft = smoothing * lowLeft + (1 - smoothing) * stemLeft[index];
                    lowRight = smoothing * lowRight + (1 - smoothing) * stemRight[index];
                    int position = ((index - preRoll) % loopLength + loopLength) % loopLength;
                    dry.Left[position] += dryGain * lowLeft;
                    dry.Right[position] += dryGain * lowRight;
                    send.Left[position] += sendGain * stemLeft[index];
                    send.Right[position] += sendGain * stemRight[index];
                }

                stems.Add(new StemReport(layer.Name, layer.SourceNotes, loudness, gainDb, layer.Pan, layer.Depth));
            }

            HallPreset hall = HallPreset.Get(score.Song.Hall);
            HallReverb reverb = new HallReverb(hall, AudioMath.SampleRate);
            StereoLoop wet = reverb.ProcessCircular(send);
            for (int index = 0; index < loopLength; index++)
            {
                dry.Left[index] += wet.Left[index];
                dry.Right[index] += wet.Right[index];
            }

            return new MixResult(dry, stems);
        }
    }
}
