using MeltySynth;

namespace ElfHelp.MusicBaker
{
    // Renders one performed layer through MeltySynth into a stereo float buffer that starts PreRollSeconds before the
    // loop start and runs on past the loop end for the release tails. The synth's own reverb and chorus are off: the hall
    // is added later, per seat. Events land on 16-sample blocks (0.36 ms), far finer than the humanising.
    public sealed class StemRenderer
    {
        private const int BlockSize = 16;
        private readonly SoundFont soundFont;

        public StemRenderer(SoundFont soundFont)
        {
            this.soundFont = soundFont;
        }

        public (float[] Left, float[] Right) Render(PerformanceLayer layer, int totalSamples, double preRollSeconds)
        {
            SynthesizerSettings settings = new SynthesizerSettings(AudioMath.SampleRate)
            {
                BlockSize = BlockSize,
                MaximumPolyphony = 128,
                EnableReverbAndChorus = false,
            };
            Synthesizer synthesizer = new Synthesizer(soundFont, settings);
            int channel = layer.IsDrumKit ? 9 : 0;
            if (!layer.IsDrumKit)
            {
                synthesizer.ProcessMidiMessage(channel, 0xB0, 0, layer.Bank);
            }

            synthesizer.ProcessMidiMessage(channel, 0xC0, layer.Program, 0);

            float[] left = new float[totalSamples];
            float[] right = new float[totalSamples];
            int rendered = 0;
            foreach (PerformanceEvent performed in layer.Events)
            {
                int at = Math.Clamp((int)Math.Round((performed.Seconds + preRollSeconds) * AudioMath.SampleRate), 0, totalSamples);
                if (at > rendered)
                {
                    synthesizer.Render(left.AsSpan(rendered, at - rendered), right.AsSpan(rendered, at - rendered));
                    rendered = at;
                }

                switch (performed.Kind)
                {
                    case PerformanceEventKind.NoteOn:
                        synthesizer.NoteOn(channel, performed.Data1, performed.Data2);
                        break;
                    case PerformanceEventKind.NoteOff:
                        synthesizer.NoteOff(channel, performed.Data1);
                        break;
                    default:
                        synthesizer.ProcessMidiMessage(channel, 0xB0, performed.Data1, performed.Data2);
                        break;
                }
            }

            if (rendered < totalSamples)
            {
                synthesizer.Render(left.AsSpan(rendered), right.AsSpan(rendered));
            }

            return (left, right);
        }
    }
}
