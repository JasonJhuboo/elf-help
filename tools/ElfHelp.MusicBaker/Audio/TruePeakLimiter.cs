namespace ElfHelp.MusicBaker
{
    // A look-ahead, stereo-linked true-peak limiter for a loop. The gain each sample needs (ceiling / true peak) is
    // spread with a sliding minimum over +/- the look-ahead, smoothed with a box filter half as wide (which can never rise
    // above the need, so no peak escapes), then released slowly. Everything wraps round the loop, so the gain at the end
    // meets the gain at the start and the seam stays continuous.
    public static class TruePeakLimiter
    {
        public const double LookAheadSeconds = 0.003;
        public const double ReleaseSeconds = 0.12;

        // Returns the deepest gain reduction applied, in dB (0 when nothing reached the ceiling).
        public static double Apply(StereoLoop loop, double ceilingDb, int sampleRate)
        {
            double ceiling = AudioMath.DbToGain(ceilingDb);
            double[] envelope = TruePeak.Envelope(loop.Left, loop.Right, true);
            int length = loop.Length;
            double[] needed = new double[length];
            for (int index = 0; index < length; index++)
            {
                needed[index] = envelope[index] > ceiling ? ceiling / envelope[index] : 1.0;
            }

            if (needed.Min() >= 1.0)
            {
                return 0;
            }

            int radius = Math.Max(1, (int)Math.Round(LookAheadSeconds * sampleRate));
            double[] spread = SlidingMinimum(needed, radius);
            double[] smooth = BoxAverage(spread, radius / 2);
            double[] gain = Release(smooth, ReleaseSeconds * sampleRate);
            for (int index = 0; index < length; index++)
            {
                loop.Left[index] *= gain[index];
                loop.Right[index] *= gain[index];
            }

            return AudioMath.GainToDb(gain.Min());
        }

        // The minimum over [i - radius, i + radius], circularly (a monotonic deque over the doubled-up loop).
        private static double[] SlidingMinimum(double[] values, int radius)
        {
            int length = values.Length;
            double[] result = new double[length];
            LinkedList<int> window = new LinkedList<int>();
            for (int position = -2 * radius; position < length + radius; position++)
            {
                int incoming = position + radius;
                double incomingValue = values[Wrap(incoming, length)];
                while (window.Count > 0 && values[Wrap(window.Last!.Value, length)] >= incomingValue)
                {
                    window.RemoveLast();
                }

                window.AddLast(incoming);
                while (window.First!.Value < position - radius)
                {
                    window.RemoveFirst();
                }

                if (position >= 0 && position < length)
                {
                    result[position] = values[Wrap(window.First.Value, length)];
                }
            }

            return result;
        }

        private static double[] BoxAverage(double[] values, int radius)
        {
            int length = values.Length;
            double[] result = new double[length];
            double sum = 0;
            for (int offset = -radius; offset <= radius; offset++)
            {
                sum += values[Wrap(offset, length)];
            }

            int width = 2 * radius + 1;
            for (int index = 0; index < length; index++)
            {
                result[index] = sum / width;
                sum += values[Wrap(index + radius + 1, length)] - values[Wrap(index - radius, length)];
            }

            return result;
        }

        // Falls instantly, recovers with a one-pole curve; run twice round the loop so the start sees the end's state.
        private static double[] Release(double[] values, double releaseSamples)
        {
            int length = values.Length;
            double[] result = new double[length];
            double coefficient = 1.0 / Math.Max(1.0, releaseSamples);
            double state = 1.0;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int index = 0; index < length; index++)
                {
                    double target = values[index];
                    state = target < state ? target : state + (target - state) * coefficient;
                    result[index] = state;
                }
            }

            return result;
        }

        private static int Wrap(int index, int length) => ((index % length) + length) % length;
    }
}
