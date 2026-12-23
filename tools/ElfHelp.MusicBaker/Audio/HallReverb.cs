namespace ElfHelp.MusicBaker
{
    // A small algorithmic concert-hall reverb (no impulse responses): pre-delay, a tapped early-reflection pattern that
    // alternates between the sides, input diffusion through allpasses, then an 8-line feedback delay network with a
    // Householder matrix whose lines lose high frequencies faster than lows (damping), for a warm late tail. The left
    // input feeds four lines and the right four, so the tail keeps some of the stage's left/right image.
    public sealed class HallReverb
    {
        private static readonly double[] LineMilliseconds = { 37.1, 41.3, 47.9, 53.7, 59.3, 67.1, 73.9, 81.7 };
        private static readonly double[] EarlyMilliseconds = { 7.3, 11.9, 16.7, 23.1, 29.9, 37.3, 46.1, 57.7 };
        private static readonly double[] DiffuserMilliseconds = { 4.77, 3.59, 12.73, 9.29 };

        private readonly HallPreset preset;
        private readonly int sampleRate;

        public HallReverb(HallPreset preset, int sampleRate)
        {
            this.preset = preset;
            this.sampleRate = sampleRate;
        }

        // The wet signal for a loop's reverb send, as the circular steady state: the loop is fed through twice and the
        // second pass kept, so the tail of the end rings into the start exactly as it would on endless playback.
        public StereoLoop ProcessCircular(StereoLoop send)
        {
            int length = send.Length;
            int preDelay = (int)Math.Round(preset.PreDelayMs / 1000 * sampleRate);
            int[] lineLengths = LineMilliseconds.Select(ms => (int)Math.Round(ms * preset.SizeScale / 1000 * sampleRate)).ToArray();
            int[] earlyTaps = EarlyMilliseconds.Select(ms => (int)Math.Round(ms * preset.SizeScale / 1000 * sampleRate)).ToArray();
            double[] lineGains = lineLengths.Select(samples => Math.Pow(10, -3.0 * samples / (preset.Rt60Seconds * sampleRate))).ToArray();
            double damping = Math.Exp(-2 * Math.PI * preset.DampingHz / sampleRate);
            double inputLowCut = Math.Exp(-2 * Math.PI * 140.0 / sampleRate);

            DelayLine preLeft = new DelayLine(preDelay + earlyTaps.Max() + 8);
            DelayLine preRight = new DelayLine(preDelay + earlyTaps.Max() + 8);
            DelayLine[] lines = lineLengths.Select(samples => new DelayLine(samples + 1)).ToArray();
            double[] lineDamp = new double[lines.Length];
            Allpass[] diffusersLeft = { new Allpass(Samples(DiffuserMilliseconds[0]), 0.62), new Allpass(Samples(DiffuserMilliseconds[2]), 0.55) };
            Allpass[] diffusersRight = { new Allpass(Samples(DiffuserMilliseconds[1]), 0.62), new Allpass(Samples(DiffuserMilliseconds[3]), 0.55) };
            double lowLeft = 0;
            double lowRight = 0;
            double wet = AudioMath.DbToGain(preset.WetDb);
            StereoLoop output = new StereoLoop(length);
            double[] outputs = new double[lines.Length];

            for (int pass = 0; pass < 2; pass++)
            {
                for (int index = 0; index < length; index++)
                {
                    // Remove the lowest frequencies from the send so the hall does not boom.
                    double inLeft = send.Left[index];
                    double inRight = send.Right[index];
                    lowLeft = inputLowCut * lowLeft + (1 - inputLowCut) * inLeft;
                    lowRight = inputLowCut * lowRight + (1 - inputLowCut) * inRight;
                    preLeft.Write(inLeft - lowLeft);
                    preRight.Write(inRight - lowRight);

                    // Early reflections: taps after the pre-delay, alternating sides, falling off.
                    double earlyLeft = 0;
                    double earlyRight = 0;
                    for (int tap = 0; tap < earlyTaps.Length; tap++)
                    {
                        double gain = 0.55 * Math.Pow(0.82, tap);
                        int delay = preDelay + earlyTaps[tap];
                        if (tap % 2 == 0)
                        {
                            earlyLeft += gain * preLeft.Read(delay);
                            earlyRight += 0.6 * gain * preLeft.Read(delay + 3);
                        }
                        else
                        {
                            earlyRight += gain * preRight.Read(delay);
                            earlyLeft += 0.6 * gain * preRight.Read(delay + 3);
                        }
                    }

                    double diffusedLeft = Diffuse(diffusersLeft, preLeft.Read(preDelay));
                    double diffusedRight = Diffuse(diffusersRight, preRight.Read(preDelay));

                    // Late tail: damped line outputs, mixed by the Householder matrix, fed back with the input.
                    double total = 0;
                    for (int line = 0; line < lines.Length; line++)
                    {
                        double raw = lines[line].Read(lineLengths[line]);
                        lineDamp[line] = damping * lineDamp[line] + (1 - damping) * raw;
                        outputs[line] = lineDamp[line] * lineGains[line];
                        total += outputs[line];
                    }

                    double householder = 2.0 / lines.Length * total;
                    double lateLeft = 0;
                    double lateRight = 0;
                    for (int line = 0; line < lines.Length; line++)
                    {
                        double feed = line < 4 ? diffusedLeft : diffusedRight;
                        lines[line].Write(outputs[line] - householder + feed * 0.35);
                        double sign = (line & 1) == 0 ? 1 : -1;
                        lateLeft += (line < 4 ? 1.0 : 0.55) * sign * outputs[line];
                        lateRight += (line < 4 ? 0.55 : 1.0) * (line % 3 == 0 ? -sign : sign) * outputs[line];
                    }

                    if (pass == 1)
                    {
                        output.Left[index] = wet * (0.6 * earlyLeft + 0.45 * lateLeft);
                        output.Right[index] = wet * (0.6 * earlyRight + 0.45 * lateRight);
                    }
                }
            }

            return output;
        }

        private int Samples(double milliseconds) => Math.Max(1, (int)Math.Round(milliseconds * preset.SizeScale / 1000 * sampleRate));

        private static double Diffuse(Allpass[] diffusers, double input)
        {
            double signal = input;
            foreach (Allpass diffuser in diffusers)
            {
                signal = diffuser.Process(signal);
            }

            return signal;
        }

        // A circular delay buffer: Write pushes one sample, Read(n) returns the sample written n writes ago.
        private sealed class DelayLine
        {
            private readonly double[] buffer;
            private int position;

            public DelayLine(int capacity)
            {
                buffer = new double[capacity];
            }

            public void Write(double value)
            {
                position = (position + 1) % buffer.Length;
                buffer[position] = value;
            }

            public double Read(int delay) => buffer[((position - delay + 1) % buffer.Length + buffer.Length) % buffer.Length];
        }

        // A Schroeder allpass: smears transients into a dense cloud without colouring the spectrum.
        private sealed class Allpass
        {
            private readonly double[] buffer;
            private readonly double gain;
            private int position;

            public Allpass(int delay, double gain)
            {
                buffer = new double[delay];
                this.gain = gain;
            }

            public double Process(double input)
            {
                double delayed = buffer[position];
                double fed = input + gain * delayed;
                buffer[position] = fed;
                position = (position + 1) % buffer.Length;
                return delayed - gain * fed;
            }
        }
    }
}
