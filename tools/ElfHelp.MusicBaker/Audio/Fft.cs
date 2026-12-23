namespace ElfHelp.MusicBaker
{
    // An in-place iterative radix-2 complex FFT (the length must be a power of two).
    public static class Fft
    {
        public static void Transform(double[] real, double[] imaginary)
        {
            int length = real.Length;
            if ((length & (length - 1)) != 0 || imaginary.Length != length)
            {
                throw new ArgumentException("The FFT length must be a power of two, the same for both parts.", nameof(real));
            }

            for (int index = 1, reversed = 0; index < length; index++)
            {
                int bit = length >> 1;
                for (; (reversed & bit) != 0; bit >>= 1)
                {
                    reversed ^= bit;
                }

                reversed ^= bit;
                if (index < reversed)
                {
                    (real[index], real[reversed]) = (real[reversed], real[index]);
                    (imaginary[index], imaginary[reversed]) = (imaginary[reversed], imaginary[index]);
                }
            }

            for (int size = 2; size <= length; size <<= 1)
            {
                double angle = -2 * Math.PI / size;
                double stepReal = Math.Cos(angle);
                double stepImaginary = Math.Sin(angle);
                for (int start = 0; start < length; start += size)
                {
                    double twiddleReal = 1;
                    double twiddleImaginary = 0;
                    for (int offset = 0; offset < size / 2; offset++)
                    {
                        int even = start + offset;
                        int odd = even + size / 2;
                        double oddReal = real[odd] * twiddleReal - imaginary[odd] * twiddleImaginary;
                        double oddImaginary = real[odd] * twiddleImaginary + imaginary[odd] * twiddleReal;
                        real[odd] = real[even] - oddReal;
                        imaginary[odd] = imaginary[even] - oddImaginary;
                        real[even] += oddReal;
                        imaginary[even] += oddImaginary;
                        double nextReal = twiddleReal * stepReal - twiddleImaginary * stepImaginary;
                        twiddleImaginary = twiddleReal * stepImaginary + twiddleImaginary * stepReal;
                        twiddleReal = nextReal;
                    }
                }
            }
        }

        // The power spectrum (|X|^2 for bins 0..N/2) of a Hann-windowed frame read circularly from a signal.
        public static double[] PowerSpectrum(double[] signal, int start, int size)
        {
            double[] real = new double[size];
            double[] imaginary = new double[size];
            for (int index = 0; index < size; index++)
            {
                double window = 0.5 - 0.5 * Math.Cos(2 * Math.PI * index / size);
                real[index] = signal[(start + index) % signal.Length] * window;
            }

            Transform(real, imaginary);
            double[] power = new double[size / 2 + 1];
            for (int bin = 0; bin < power.Length; bin++)
            {
                power[bin] = real[bin] * real[bin] + imaginary[bin] * imaginary[bin];
            }

            return power;
        }
    }
}
