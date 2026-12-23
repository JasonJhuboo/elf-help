namespace ElfHelp.MusicBaker
{
    // How a tune counts, in quarter notes: the length of a bar, the pulse the foot taps, and the beat after the downbeat
    // that is leaned on, if any. Phrases last four bars.
    public sealed record Metre(int BeatsPerBar, double PulseBeats, double? StrongBeat)
    {
        public const double Tolerance = 1e-6;

        private const int BarsPerPhrase = 4;

        public static Metre March { get; } = new Metre(4, 1, 2);

        public static Metre Waltz { get; } = new Metre(3, 1, null);

        // Six-eight: two pulses of three eighths.
        public static Metre Jig { get; } = new Metre(3, 1.5, 1.5);

        // Two-four.
        public static Metre Gallop { get; } = new Metre(2, 1, null);

        public bool IsBarStart(double beat) => PositionInBar(beat) < Tolerance;

        public bool IsStrongBeat(double beat) => StrongBeat is double strong && Math.Abs(PositionInBar(beat) - strong) < Tolerance;

        public bool IsOffPulse(double beat) => PositionInBar(beat) % PulseBeats > Tolerance;

        public int PulsesIn(double beats) => (int)Math.Round(beats / PulseBeats);

        public double PositionInBar(double beat) => (beat + Tolerance / 2) % BeatsPerBar;

        // 0 at the start of a phrase, rising towards 1 at its end.
        public double PositionInPhrase(double beat)
        {
            double phraseBeats = BeatsPerBar * BarsPerPhrase;
            return beat % phraseBeats / phraseBeats;
        }
    }
}
