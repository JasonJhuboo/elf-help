namespace ElfHelp.MusicBaker
{
    // The players the songs draw from, each with a seat on the stage. Tuned programs are General MIDI; kit pieces are keys of
    // the GS Orchestral or Standard drum kit.
    public static class InstrumentCatalog
    {
        public const int OrchestralKitProgram = 48;
        public const int StandardKitProgram = 0;
        public const int BrushKitProgram = 40;

        private static readonly Dictionary<string, Instrument> Instruments = new Instrument[]
        {
            // Strings.
            new Instrument("strings-pad", InstrumentFamily.Strings, 49, null, -0.05, 0.25, 36, 100, 0),  // Slow Strings
            new Instrument("cellos", InstrumentFamily.Strings, 42, null, 0.45, 0.18, 36, 79, 0),         // Cello
            new Instrument("pizzicato", InstrumentFamily.PluckedOrStruck, 45, null, -0.3, 0.2, 28, 100, 0.6),
            new Instrument("harp", InstrumentFamily.PluckedOrStruck, 46, null, -0.68, 0.35, 23, 103, 1.6),

            // Woodwinds (centre, behind the strings).
            new Instrument("flute", InstrumentFamily.Woodwinds, 73, null, -0.12, 0.5, 60, 98, 0),
            new Instrument("oboe", InstrumentFamily.Woodwinds, 68, null, 0.06, 0.5, 58, 93, 0),
            new Instrument("clarinet", InstrumentFamily.Woodwinds, 71, null, -0.06, 0.55, 50, 94, 0),
            new Instrument("bassoon", InstrumentFamily.Woodwinds, 70, null, 0.16, 0.56, 34, 75, 0),

            new Instrument("tuba", InstrumentFamily.Brass, 58, null, 0.6, 0.8, 26, 58, 0),

            new Instrument("celesta", InstrumentFamily.PluckedOrStruck, 8, null, -0.4, 0.55, 60, 108, 1.2),
            new Instrument("glockenspiel", InstrumentFamily.PluckedOrStruck, 9, null, -0.25, 0.78, 67, 108, 1.4),

            // Orchestral drum kit pieces (centre back).
            new Instrument("snare", InstrumentFamily.Percussion, OrchestralKitProgram, 38, 0.12, 0.84, 0, 127, 0.35),
            new Instrument("triangle", InstrumentFamily.Percussion, OrchestralKitProgram, 81, -0.22, 0.82, 0, 127, 1.2),
            new Instrument("woodblock", InstrumentFamily.Percussion, OrchestralKitProgram, 76, -0.15, 0.82, 0, 127, 0.2),

            // Detective band and bakers.
            new Instrument("acoustic-bass", InstrumentFamily.PluckedOrStruck, 32, null, 0.1, 0.15, 28, 60, 0.4),
            new Instrument("vibraphone", InstrumentFamily.PluckedOrStruck, 11, null, -0.3, 0.35, 53, 89, 1.2),
            new Instrument("muted-trumpet", InstrumentFamily.Brass, 59, null, 0.15, 0.3, 54, 86, 0),
            new Instrument("voices", InstrumentFamily.Choir, 53, null, 0.0, 0.45, 40, 84, 0),
            new Instrument("brush-tap", InstrumentFamily.Percussion, BrushKitProgram, 38, 0.1, 0.4, 0, 127, 0.3),
            new Instrument("brush-swirl", InstrumentFamily.Percussion, BrushKitProgram, 40, 0.1, 0.4, 0, 127, 0.9),
            new Instrument("ride", InstrumentFamily.Percussion, BrushKitProgram, 51, 0.3, 0.5, 0, 127, 1.0),
            new Instrument("tambourine", InstrumentFamily.Percussion, OrchestralKitProgram, 54, -0.25, 0.6, 0, 127, 0.4),

            // Fairground and mountain top.
            new Instrument("fair-organ", InstrumentFamily.Woodwinds, 20, null, 0.1, 0.3, 48, 96, 0),
            new Instrument("fair-organ-chords", InstrumentFamily.Woodwinds, 20, null, 0.4, 0.4, 48, 96, 0),
            new Instrument("chimes", InstrumentFamily.PluckedOrStruck, 14, null, 0.25, 0.7, 60, 77, 2.5),
            new Instrument("bell-tree", InstrumentFamily.Percussion, StandardKitProgram, 84, 0.2, 0.6, 0, 127, 2.0),

            // Ridge riders.
            new Instrument("horns", InstrumentFamily.Brass, 60, null, 0.28, 0.45, 34, 77, 0),
            new Instrument("trumpets", InstrumentFamily.Brass, 56, null, 0.36, 0.7, 54, 86, 0),
            new Instrument("violins", InstrumentFamily.Strings, 48, null, -0.45, 0.15, 55, 103, 0),
            new Instrument("galloping-strings", InstrumentFamily.Strings, 48, null, -0.05, 0.25, 48, 91, 0),
            new Instrument("timpani", InstrumentFamily.Percussion, 47, null, -0.12, 0.7, 36, 57, 0.8),

            // Harbour band.
            new Instrument("accordion", InstrumentFamily.Woodwinds, 21, null, 0.12, 0.2, 53, 93, 0),
            new Instrument("accordion-chords", InstrumentFamily.Woodwinds, 21, null, -0.35, 0.35, 48, 93, 0),
            new Instrument("xylophone", InstrumentFamily.PluckedOrStruck, 13, null, -0.2, 0.35, 65, 108, 0.4),
            new Instrument("piccolo", InstrumentFamily.Woodwinds, 72, null, -0.18, 0.45, 74, 108, 0),
            new Instrument("shaker", InstrumentFamily.Percussion, OrchestralKitProgram, 82, -0.3, 0.6, 0, 127, 0.15),

            // Toy box.
            new Instrument("ocarina", InstrumentFamily.Woodwinds, 79, null, -0.1, 0.35, 60, 98, 0),
            new Instrument("marimba", InstrumentFamily.PluckedOrStruck, 12, null, 0.3, 0.4, 45, 96, 0.6),
            new Instrument("music-box", InstrumentFamily.PluckedOrStruck, 10, null, -0.1, 0.4, 60, 108, 1.2),
            new Instrument("pizzicato-basses", InstrumentFamily.PluckedOrStruck, 45, null, 0.3, 0.25, 28, 60, 0.6),
            new Instrument("woodblock-low", InstrumentFamily.Percussion, StandardKitProgram, 77, 0.15, 0.6, 0, 127, 0.2),
            new Instrument("sleigh-bells", InstrumentFamily.Percussion, StandardKitProgram, 83, 0.25, 0.6, 0, 127, 0.5),
        }.ToDictionary(instrument => instrument.Name, StringComparer.Ordinal);

        public static Instrument Get(string name) =>
            Instruments.TryGetValue(name, out Instrument? instrument)
                ? instrument
                : throw new InvalidOperationException($"Unknown instrument '{name}'.");
    }
}
