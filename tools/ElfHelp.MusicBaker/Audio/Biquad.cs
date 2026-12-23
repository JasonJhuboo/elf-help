namespace ElfHelp.MusicBaker
{
    // A direct-form-I biquad (normalised so a0 = 1) with its own state; Reset clears the state.
    public sealed class Biquad
    {
        private readonly double b0;
        private readonly double b1;
        private readonly double b2;
        private readonly double a1;
        private readonly double a2;
        private double x1;
        private double x2;
        private double y1;
        private double y2;

        public Biquad(double b0, double b1, double b2, double a1, double a2)
        {
            this.b0 = b0;
            this.b1 = b1;
            this.b2 = b2;
            this.a1 = a1;
            this.a2 = a2;
        }

        // RBJ cookbook shelving and pass filters.
        public static Biquad HighShelf(double sampleRate, double frequency, double gainDb, double q) => Shelf(sampleRate, frequency, gainDb, q, true);

        public static Biquad LowShelf(double sampleRate, double frequency, double gainDb, double q) => Shelf(sampleRate, frequency, gainDb, q, false);

        public static Biquad HighPass(double sampleRate, double frequency, double q)
        {
            double w = 2 * Math.PI * frequency / sampleRate;
            double alpha = Math.Sin(w) / (2 * q);
            double cos = Math.Cos(w);
            double a0 = 1 + alpha;
            return new Biquad((1 + cos) / 2 / a0, -(1 + cos) / a0, (1 + cos) / 2 / a0, -2 * cos / a0, (1 - alpha) / a0);
        }

        public static Biquad LowPass(double sampleRate, double frequency, double q)
        {
            double w = 2 * Math.PI * frequency / sampleRate;
            double alpha = Math.Sin(w) / (2 * q);
            double cos = Math.Cos(w);
            double a0 = 1 + alpha;
            return new Biquad((1 - cos) / 2 / a0, (1 - cos) / a0, (1 - cos) / 2 / a0, -2 * cos / a0, (1 - alpha) / a0);
        }

        public double Process(double input)
        {
            double output = b0 * input + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
            x2 = x1;
            x1 = input;
            y2 = y1;
            y1 = output;
            return output;
        }

        public void Reset()
        {
            x1 = 0;
            x2 = 0;
            y1 = 0;
            y2 = 0;
        }

        // Runs a loop through the filter twice and keeps the second pass, so the result is the circular steady state.
        public static void ProcessCircular(double[] samples, Func<Biquad> create)
        {
            Biquad filter = create();
            foreach (double sample in samples)
            {
                filter.Process(sample);
            }

            for (int index = 0; index < samples.Length; index++)
            {
                samples[index] = filter.Process(samples[index]);
            }
        }

        private static Biquad Shelf(double sampleRate, double frequency, double gainDb, double q, bool high)
        {
            double a = Math.Pow(10, gainDb / 40);
            double w = 2 * Math.PI * frequency / sampleRate;
            double cos = Math.Cos(w);
            double alpha = Math.Sin(w) / (2 * q);
            double root = 2 * Math.Sqrt(a) * alpha;
            double sign = high ? 1 : -1;
            double a0 = (a + 1) - sign * (a - 1) * cos + root;
            double b0 = a * ((a + 1) + sign * (a - 1) * cos + root);
            double b1 = -sign * 2 * a * ((a - 1) + sign * (a + 1) * cos);
            double b2 = a * ((a + 1) + sign * (a - 1) * cos - root);
            double a1 = sign * 2 * ((a - 1) - sign * (a + 1) * cos);
            double a2 = (a + 1) - sign * (a - 1) * cos - root;
            return new Biquad(b0 / a0, b1 / a0, b2 / a0, a1 / a0, a2 / a0);
        }
    }
}
