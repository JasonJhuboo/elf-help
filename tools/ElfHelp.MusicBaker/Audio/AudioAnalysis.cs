namespace ElfHelp.MusicBaker
{
    // The measurements behind the baker's self-checks: stereo correlation and width, DC offset, energy per frequency
    // band (Welch-averaged spectrum of the mid signal) and the size of the loop seam.
    public static class AudioAnalysis
    {
        private static readonly (string Name, double Low, double High)[] BandEdges =
        {
            ("sub <60 Hz", 0, 60),
            ("bass 60-250", 60, 250),
            ("low-mid 250-2k", 250, 2000),
            ("high-mid 2k-6k", 2000, 6000),
            ("air 6k-20k", 6000, 20000),
        };

        public static AnalysisResult Analyze(short[] interleaved)
        {
            int frames = interleaved.Length / 2;
            double sumLeft = 0;
            double sumRight = 0;
            double sumLeftSquared = 0;
            double sumRightSquared = 0;
            double sumProduct = 0;
            double sumMid = 0;
            double sumSide = 0;
            double[] mid = new double[frames];
            for (int frame = 0; frame < frames; frame++)
            {
                double left = interleaved[2 * frame];
                double right = interleaved[2 * frame + 1];
                sumLeft += left;
                sumRight += right;
                sumLeftSquared += left * left;
                sumRightSquared += right * right;
                sumProduct += left * right;
                double m = (left + right) / 2;
                double s = (left - right) / 2;
                sumMid += m * m;
                sumSide += s * s;
                mid[frame] = m / 32768.0;
            }

            double correlation = sumProduct / Math.Sqrt(Math.Max(1e-12, sumLeftSquared * sumRightSquared));
            double width = 10 * Math.Log10(Math.Max(1e-12, sumSide) / Math.Max(1e-12, sumMid));
            return new AnalysisResult(
                correlation,
                width,
                10 * Math.Log10(Math.Max(1e-12, sumLeftSquared) / Math.Max(1e-12, sumRightSquared)),
                sumLeft / frames / 32768.0,
                sumRight / frames / 32768.0,
                BandShares(mid),
                SeamStep(interleaved),
                TypicalStep(interleaved));
        }

        // The largest step across the seam (last frame back to the first), either channel, in LSB.
        public static double SeamStep(short[] interleaved)
        {
            int last = interleaved.Length - 2;
            return Math.Max(Math.Abs(interleaved[0] - interleaved[last]), Math.Abs(interleaved[1] - interleaved[last + 1]));
        }

        // The 99.9th percentile of the sample-to-sample steps inside the loop, both channels, in LSB.
        public static double TypicalStep(short[] interleaved)
        {
            int frames = interleaved.Length / 2;
            int[] histogram = new int[65536];
            for (int frame = 1; frame < frames; frame++)
            {
                histogram[Math.Abs(interleaved[2 * frame] - interleaved[2 * frame - 2])]++;
                histogram[Math.Abs(interleaved[2 * frame + 1] - interleaved[2 * frame - 1])]++;
            }

            long target = (long)(0.999 * 2 * (frames - 1));
            long seen = 0;
            for (int step = 0; step < histogram.Length; step++)
            {
                seen += histogram[step];
                if (seen >= target)
                {
                    return step;
                }
            }

            return histogram.Length - 1;
        }

        private static IReadOnlyList<(string Band, double Percent)> BandShares(double[] mid)
        {
            const int size = 8192;
            double[] total = new double[size / 2 + 1];
            int frames = 0;
            for (int start = 0; start + size <= mid.Length; start += size / 2)
            {
                double[] power = Fft.PowerSpectrum(mid, start, size);
                for (int bin = 0; bin < power.Length; bin++)
                {
                    total[bin] += power[bin];
                }

                frames++;
            }

            double binHz = AudioMath.SampleRate / (double)size;
            double[] energy = new double[BandEdges.Length];
            for (int bin = 1; bin < total.Length; bin++)
            {
                double frequency = bin * binHz;
                for (int band = 0; band < BandEdges.Length; band++)
                {
                    if (frequency >= BandEdges[band].Low && frequency < BandEdges[band].High)
                    {
                        energy[band] += total[bin];
                    }
                }
            }

            double sum = Math.Max(1e-30, energy.Sum());
            return BandEdges.Select((edge, band) => (edge.Name, 100 * energy[band] / sum)).ToList();
        }
    }
}
