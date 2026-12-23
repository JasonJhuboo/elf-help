namespace ElfHelp.MusicBaker
{
    // Integrated loudness after ITU-R BS.1770-4 (as EBU R128 uses it): K-weighting (the head-related high shelf and the
    // RLB high-pass, designed for the actual sample rate), 400 ms blocks with 75% overlap, an absolute gate at -70 LUFS
    // and a relative gate 10 LU under the ungated level. A loop is measured circularly (blocks wrap round the end).
    public static class LoudnessMeter
    {
        public const double SilenceLufs = -120;

        public static double Integrated(double[] left, double[] right, int sampleRate, bool circular)
        {
            double[] weightedLeft = KWeighted(left, sampleRate, circular);
            double[] weightedRight = KWeighted(right, sampleRate, circular);
            int blockLength = (int)Math.Round(0.4 * sampleRate);
            int hop = blockLength / 4;
            int length = left.Length;
            if (length == 0 || (!circular && length < blockLength))
            {
                return SilenceLufs;
            }

            // Running sums of squares make every block a subtraction.
            double[] prefix = new double[length + 1];
            for (int index = 0; index < length; index++)
            {
                prefix[index + 1] = prefix[index] + weightedLeft[index] * weightedLeft[index] + weightedRight[index] * weightedRight[index];
            }

            List<double> blockPowers = new List<double>();
            int lastStart = circular ? length - 1 : length - blockLength;
            for (int start = 0; start <= lastStart; start += hop)
            {
                double sum = BlockSum(prefix, start, blockLength, length);
                blockPowers.Add(sum / blockLength);
            }

            double absoluteGate = Math.Pow(10, (-70 + 0.691) / 10);
            List<double> aboveAbsolute = blockPowers.Where(power => power > absoluteGate).ToList();
            if (aboveAbsolute.Count == 0)
            {
                return SilenceLufs;
            }

            double relativeGate = aboveAbsolute.Average() * Math.Pow(10, -10.0 / 10);
            List<double> gated = aboveAbsolute.Where(power => power > relativeGate).ToList();
            return -0.691 + 10 * Math.Log10(gated.Average());
        }

        public static double Integrated(StereoLoop loop, int sampleRate) => Integrated(loop.Left, loop.Right, sampleRate, true);

        // Both K-weighting stages; a circular signal is warmed up on its own last second first.
        public static double[] KWeighted(double[] samples, int sampleRate, bool circular)
        {
            Biquad shelf = Shelf(sampleRate);
            Biquad highPass = RlbHighPass(sampleRate);
            if (circular)
            {
                int warmup = Math.Min(samples.Length, sampleRate);
                for (int index = samples.Length - warmup; index < samples.Length; index++)
                {
                    highPass.Process(shelf.Process(samples[index]));
                }
            }

            double[] weighted = new double[samples.Length];
            for (int index = 0; index < samples.Length; index++)
            {
                weighted[index] = highPass.Process(shelf.Process(samples[index]));
            }

            return weighted;
        }

        private static double BlockSum(double[] prefix, int start, int blockLength, int length)
        {
            int end = start + blockLength;
            if (end <= length)
            {
                return prefix[end] - prefix[start];
            }

            // Wraps: the tail of the loop plus its beginning (a block can wrap more than once on a very short loop).
            double sum = prefix[length] - prefix[start];
            int remaining = end - length;
            while (remaining > length)
            {
                sum += prefix[length];
                remaining -= length;
            }

            return sum + prefix[remaining];
        }

        // The pre-filter's high shelf (+4 dB above ~1.7 kHz), from the BS.1770 analogue prototype.
        private static Biquad Shelf(int sampleRate)
        {
            const double f0 = 1681.974450955533;
            const double gainDb = 3.999843853973347;
            const double q = 0.7071752369554196;
            double k = Math.Tan(Math.PI * f0 / sampleRate);
            double vh = Math.Pow(10, gainDb / 20);
            double vb = Math.Pow(vh, 0.4996667741545416);
            double a0 = 1 + k / q + k * k;
            return new Biquad(
                (vh + vb * k / q + k * k) / a0,
                2 * (k * k - vh) / a0,
                (vh - vb * k / q + k * k) / a0,
                2 * (k * k - 1) / a0,
                (1 - k / q + k * k) / a0);
        }

        // The revised low-frequency B-curve high-pass (~38 Hz).
        private static Biquad RlbHighPass(int sampleRate)
        {
            const double f0 = 38.13547087602444;
            const double q = 0.5003270373238773;
            double k = Math.Tan(Math.PI * f0 / sampleRate);
            double a0 = 1 + k / q + k * k;
            return new Biquad(1, -2, 1, 2 * (k * k - 1) / a0, (1 - k / q + k * k) / a0);
        }
    }
}
