namespace ElfHelp.MusicBaker
{
    // The master bus, all circular so the loop seam is untouched: a rumble filter and a gentle '90s CD polish (a little
    // less low end below 140 Hz, where the SoundFont's low strings pile up, and +3 dB of air above 8 kHz, which its
    // filtered samples lack), the image centred (CentreImage), gain to the loudness target, the true-peak limiter (re-run
    // until the measured true peak is under the ceiling and the loudness on target), then TPDF dither to 16 bits.
    public static class Mastering
    {
        public const double TargetLufs = -16;
        public const double CeilingDbtp = -1.0;
        public const double BalanceToleranceDb = 1.0;

        // The limiter aims a little under the ceiling: the 16-bit rounding and dither add a fraction of a dB at worst.
        private const double LimiterHeadroomDb = 0.2;

        public static MasterResult Master(StereoLoop mix, int ditherSeed, double ceilingDbtp)
        {
            int sampleRate = AudioMath.SampleRate;
            foreach (double[] channel in new[] { mix.Left, mix.Right })
            {
                Biquad.ProcessCircular(channel, () => Biquad.HighPass(sampleRate, 26, 0.7071));
                Biquad.ProcessCircular(channel, () => Biquad.LowShelf(sampleRate, 140, -1.0, 0.7071));
                Biquad.ProcessCircular(channel, () => Biquad.HighShelf(sampleRate, 8000, 3.0, 0.7071));
            }

            double balanceCorrection = CentreImage(mix);
            double makeUp = TargetLufs - LoudnessMeter.Integrated(mix, sampleRate);
            StereoLoop work = mix;
            double reduction = 0;
            for (int attempt = 0; attempt < 6; attempt++)
            {
                work = Scaled(mix, AudioMath.DbToGain(makeUp));
                reduction = TruePeakLimiter.Apply(work, ceilingDbtp - LimiterHeadroomDb, sampleRate);
                for (int retry = 0; retry < 3 && TruePeak.MaxDb(work) > ceilingDbtp - LimiterHeadroomDb / 2; retry++)
                {
                    reduction = Math.Min(reduction, TruePeakLimiter.Apply(work, ceilingDbtp - LimiterHeadroomDb * (retry + 2), sampleRate));
                }

                double loudness = LoudnessMeter.Integrated(work, sampleRate);
                if (Math.Abs(loudness - TargetLufs) < 0.15)
                {
                    break;
                }

                makeUp += TargetLufs - loudness;
            }

            (short[] interleaved, int clipped) = Dither.ToPcm16(work, ditherSeed);
            StereoLoop quantised = FromPcm16(interleaved);
            return new MasterResult(
                interleaved,
                work.Length,
                LoudnessMeter.Integrated(quantised, sampleRate),
                TruePeak.MaxDb(quantised),
                AudioMath.GainToDb(Math.Max(quantised.Left.Max(Math.Abs), quantised.Right.Max(Math.Abs))),
                reduction,
                makeUp,
                balanceCorrection,
                clipped);
        }

        // The seating plan puts the lead violins left and the low strings and brass right, so a mix can lean; like a
        // console's balance control, a lean of more than BalanceToleranceDb is pulled back to it, half the excess off the
        // louder side and half onto the quieter. Returns the correction in dB (positive turned the left down).
        public static double CentreImage(StereoLoop mix)
        {
            double left = mix.Left.Sum(sample => sample * sample);
            double right = mix.Right.Sum(sample => sample * sample);
            double lean = 10 * Math.Log10(Math.Max(1e-12, left) / Math.Max(1e-12, right));
            if (Math.Abs(lean) <= BalanceToleranceDb)
            {
                return 0;
            }

            double correction = lean - Math.Sign(lean) * BalanceToleranceDb;
            double leftGain = AudioMath.DbToGain(-correction / 2);
            double rightGain = AudioMath.DbToGain(correction / 2);
            for (int index = 0; index < mix.Length; index++)
            {
                mix.Left[index] *= leftGain;
                mix.Right[index] *= rightGain;
            }

            return correction;
        }

        public static StereoLoop FromPcm16(short[] interleaved)
        {
            int frames = interleaved.Length / 2;
            StereoLoop loop = new StereoLoop(frames);
            for (int frame = 0; frame < frames; frame++)
            {
                loop.Left[frame] = interleaved[2 * frame] / 32768.0;
                loop.Right[frame] = interleaved[2 * frame + 1] / 32768.0;
            }

            return loop;
        }

        private static StereoLoop Scaled(StereoLoop source, double gain)
        {
            StereoLoop copy = new StereoLoop((double[])source.Left.Clone(), (double[])source.Right.Clone());
            copy.Scale(gain);
            return copy;
        }
    }
}
