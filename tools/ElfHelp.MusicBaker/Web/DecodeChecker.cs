namespace ElfHelp.MusicBaker
{
    // Measures a decoded web file against the padded master it was encoded from (see EncodedCheck).
    public static class DecodeChecker
    {
        private const int SearchFrames = 2048;
        private const int CorrelationFrames = 8192;
        private const int SeamWindowFrames = 4096;

        public static EncodedCheck Check(string format, string path, short[] padded, short[] decoded, int pad, int loopFrames)
        {
            int expectedFrames = padded.Length / 2;
            int decodedFrames = decoded.Length / 2;
            int delay = FindDelay(padded, decoded, pad);
            int loopStart = pad + delay;
            int loopEnd = pad + loopFrames + delay;

            double errorEnergy = 0;
            double signalEnergy = 0;
            for (int offset = -SeamWindowFrames; offset < SeamWindowFrames; offset++)
            {
                for (int channel = 0; channel < 2; channel++)
                {
                    double atStart = Sample(decoded, loopStart + offset, channel);
                    double atEnd = Sample(decoded, loopEnd + offset, channel);
                    errorEnergy += (atStart - atEnd) * (atStart - atEnd);
                    signalEnergy += atStart * atStart;
                }
            }

            double seamErrorDb = 10 * Math.Log10(Math.Max(1e-12, errorEnergy) / Math.Max(1e-12, signalEnergy));
            short[] window = decoded.Skip(Math.Max(0, (loopStart) * 2)).Take(loopFrames * 2).ToArray();
            double typical = Math.Max(1, AudioAnalysis.TypicalStep(window));
            double junction = Math.Max(
                Math.Abs(Sample(decoded, loopEnd - 1, 0) - Sample(decoded, loopStart, 0)),
                Math.Abs(Sample(decoded, loopEnd - 1, 1) - Sample(decoded, loopStart, 1)));
            StereoLoop decodedLoop = Mastering.FromPcm16(window);
            long bytes = new FileInfo(path).Length;
            double seconds = decodedFrames / (double)AudioMath.SampleRate;
            return new EncodedCheck(format, Path.GetFileName(path), bytes, bytes * 8 / 1000.0 / Math.Max(1e-9, seconds), decodedFrames, expectedFrames,
                delay, seamErrorDb, junction / typical, TruePeak.MaxDb(decodedLoop));
        }

        // The lag (decoded minus master, in frames) with the best correlation over a stretch just after the loop start.
        private static int FindDelay(short[] padded, short[] decoded, int pad)
        {
            int bestLag = 0;
            double best = double.MinValue;
            for (int lag = -SearchFrames; lag <= SearchFrames; lag++)
            {
                double sum = 0;
                for (int frame = pad; frame < pad + CorrelationFrames; frame++)
                {
                    sum += Sample(padded, frame, 0) * Sample(decoded, frame + lag, 0);
                }

                if (sum > best)
                {
                    best = sum;
                    bestLag = lag;
                }
            }

            return bestLag;
        }

        private static double Sample(short[] interleaved, int frame, int channel)
        {
            int index = 2 * frame + channel;
            return index >= 0 && index < interleaved.Length ? interleaved[index] : 0;
        }
    }
}
