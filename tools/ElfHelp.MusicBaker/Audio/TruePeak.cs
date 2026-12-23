namespace ElfHelp.MusicBaker
{
    // Inter-sample ("true") peaks after BS.1770 Annex 2: 4x oversampling with a windowed-sinc interpolator, so peaks
    // that fall between samples (and would clip a DAC or a lossy decoder) are seen. Loops are read circularly.
    public static class TruePeak
    {
        public const int Oversampling = 4;
        private const int HalfTaps = 16;

        // Phases 1..3 of the interpolator (phase 0 is the sample itself), taps j = -HalfTaps+1 .. HalfTaps.
        private static readonly double[][] Phases = BuildPhases();

        // The largest absolute value of each sample and the three interpolated points after it, over both channels.
        public static double[] Envelope(double[] left, double[] right, bool circular)
        {
            double[] envelope = new double[left.Length];
            for (int index = 0; index < left.Length; index++)
            {
                envelope[index] = Math.Max(PeakAt(left, index, circular), PeakAt(right, index, circular));
            }

            return envelope;
        }

        public static double MaxDb(double[] left, double[] right, bool circular) => AudioMath.GainToDb(Envelope(left, right, circular).Max());

        public static double MaxDb(StereoLoop loop) => MaxDb(loop.Left, loop.Right, true);

        private static double PeakAt(double[] samples, int index, bool circular)
        {
            double peak = Math.Abs(samples[index]);
            int length = samples.Length;
            int first = index - HalfTaps + 1;
            bool inside = first >= 0 && first + 2 * HalfTaps <= length;
            foreach (double[] phase in Phases)
            {
                double sum = 0;
                for (int tap = 0; tap < phase.Length; tap++)
                {
                    int position = first + tap;
                    if (inside)
                    {
                        sum += samples[position] * phase[tap];
                    }
                    else if (circular)
                    {
                        sum += samples[((position % length) + length) % length] * phase[tap];
                    }
                    else if (position >= 0 && position < length)
                    {
                        sum += samples[position] * phase[tap];
                    }
                }

                peak = Math.Max(peak, Math.Abs(sum));
            }

            return peak;
        }

        private static double[][] BuildPhases()
        {
            double[][] phases = new double[Oversampling - 1][];
            for (int phase = 1; phase < Oversampling; phase++)
            {
                double fraction = phase / (double)Oversampling;
                double[] taps = new double[2 * HalfTaps];
                double sum = 0;
                for (int tap = 0; tap < taps.Length; tap++)
                {
                    int j = tap - HalfTaps + 1;
                    double x = fraction - j;
                    double sinc = Math.Abs(x) < 1e-12 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x);
                    double windowPosition = (x + HalfTaps) / (2.0 * HalfTaps);
                    double window = 0.42 - 0.5 * Math.Cos(2 * Math.PI * windowPosition) + 0.08 * Math.Cos(4 * Math.PI * windowPosition);
                    taps[tap] = sinc * window;
                    sum += taps[tap];
                }

                for (int tap = 0; tap < taps.Length; tap++)
                {
                    taps[tap] /= sum;
                }

                phases[phase - 1] = taps;
            }

            return phases;
        }
    }
}
