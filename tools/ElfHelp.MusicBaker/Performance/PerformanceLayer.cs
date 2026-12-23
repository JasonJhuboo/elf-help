namespace ElfHelp.MusicBaker
{
    public sealed record PerformanceLayer(
        string Name,
        Instrument Instrument,
        double GainDb,
        int SourceNotes,
        IReadOnlyList<PerformanceEvent> Events)
    {
        private const int DrumBank = 128;

        public bool IsDrumKit => Instrument.IsDrumKit;

        public int Bank => IsDrumKit ? DrumBank : Instrument.Bank;

        public int Program => Instrument.Program;

        public double Pan => Instrument.Pan;

        public double Depth => Instrument.Depth;
    }
}
