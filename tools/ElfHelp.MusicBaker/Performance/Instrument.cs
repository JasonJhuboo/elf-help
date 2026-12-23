namespace ElfHelp.MusicBaker
{
    // A General MIDI instrument (or one piece of the GS orchestral drum kit when KitKey is set) with its seat in the hall:
    // Pan -1 (left) .. 1 (right) and Depth 0 (front of the stage) .. 1 (back wall). LowKey..HighKey is the playable range
    // (an octave doubling that would leave it is skipped). RingSeconds is how long a struck or plucked note is let ring.
    // Bank selects a GS variation of the program (0 = the General MIDI sound).
    public sealed record Instrument(
        string Name,
        InstrumentFamily Family,
        int Program,
        int? KitKey,
        double Pan,
        double Depth,
        int LowKey,
        int HighKey,
        double RingSeconds,
        int Bank = 0)
    {
        public bool IsDrumKit => KitKey.HasValue;

        public bool Sustains => Family is InstrumentFamily.Strings or InstrumentFamily.Woodwinds or InstrumentFamily.Brass or InstrumentFamily.Choir;

        public bool InRange(int key) => key >= LowKey && key <= HighKey;
    }
}
