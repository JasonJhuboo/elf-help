namespace ElfHelp.MusicBaker
{
    // Reduction from floating point to 16-bit PCM with TPDF dither: the sum of two independent uniform values of one
    // LSB each (a triangular distribution of +/- 1 LSB) is added before rounding, which turns the rounding error into
    // benign, signal-independent noise at about -96 dBFS. Seeded, so a re-bake is bit-identical.
    public static class Dither
    {
        public static (short[] Interleaved, int Clipped) ToPcm16(StereoLoop loop, int seed)
        {
            Random random = new Random(seed);
            short[] interleaved = new short[loop.Length * 2];
            int clipped = 0;
            for (int frame = 0; frame < loop.Length; frame++)
            {
                for (int channel = 0; channel < 2; channel++)
                {
                    double sample = (channel == 0 ? loop.Left[frame] : loop.Right[frame]) * 32768.0;
                    double noise = random.NextDouble() - random.NextDouble();
                    double rounded = Math.Round(sample + noise);
                    if (rounded > short.MaxValue || rounded < short.MinValue)
                    {
                        clipped++;
                    }

                    interleaved[2 * frame + channel] = (short)Math.Clamp(rounded, short.MinValue, short.MaxValue);
                }
            }

            return (interleaved, clipped);
        }
    }
}
