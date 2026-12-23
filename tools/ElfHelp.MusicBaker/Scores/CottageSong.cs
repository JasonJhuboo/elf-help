namespace ElfHelp.MusicBaker
{
    // "Kettle on the Hearth": a waltz in F major with a trio in B flat, 80 bars at 120 beats a minute, exactly two minutes.
    // The clarinet leads. The second half of the trio repeats the clarinet's tune while the cello, underneath, plays Pip's
    // theme stretched into three-time. The coda ends on the dominant for the loop.
    public static class CottageSong
    {
        private const string Clarinet = "clarinet";
        private const string Counter = "counter";
        private const string Celesta = "celesta";
        private const string Sparks = "sparks";
        private const string Flute = "flute";
        private const string Cello = "cello";
        private const string Harp = "harp";
        private const string Pizzicato = "pizzicato";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string SleighBells = "sleigh-bells";
        private const string Triangle = "triangle";

        private const string WaltzOpeningChords = "F | C7/E | Bb6 | F/A | Dm | G7 | C7 | C7";
        private const string WaltzClosingChords = "F | C7/E | Bb6 | Bbm6 | F/C | C7 | F | F";
        private const string WaltzChords = WaltzOpeningChords + " | " + WaltzClosingChords;
        private const string TrioChords = "Bb | Bb Bb Eb | Bb/D | F7 | Cm7 | F7/A | Bb/F Bb/F F7 | Bb";
        private const string TrioReturnChords = "Bb | Bb Bb Eb | Bb/D | F7 | Cm7 | F7/A | Bb/F Bb/F F7 | Bb Bb C7";

        private const string WaltzOpening =
            "C5/8 F5/8 A5/4 G5/4 | E5/4 C5/2 | D5/8 F5/8 Bb5/4 G5/4 | A5/2 R/4 | " +
            "A4/8 D5/8 F5/4 D5/4 | B4/2 D5/4 | G4/8 C5/8 E5/4 D5/4 | C5/2 R/4";

        private const string WaltzClosing =
            "C5/8 F5/8 A5/4 G5/4 | E5/4 C5/2 | D5/8 F5/8 Bb5/4 G5/4 | Db5/8 F5/8 Bb5/4 G5/4 | " +
            "A5/4. G5/8 F5/4 | E5/8 F5/8 G5/4 Bb4/4 | F5/2 C5/4 | F5/2 R/4";

        private const string WaltzSparks =
            "R/2. | R/2. | R/2. | R/4 C6/8 F6/8 A6/4 | R/2. | R/2. | R/2. | R/4 E6/8 G6/8 Bb6/4 | " +
            "R/2. | R/2. | R/2. | R/2. | R/2. | R/2. | R/2. | R/4 A5/8 C6/8 F6/4";

        private const string CelloWaltz =
            "A3/2 C4/4 | Bb3/2 G3/4 | F3/2 Bb3/4 | C4/2 A3/4 | D4/2 A3/4 | F4/2 D4/4 | E4/2 G3/4 | C4/2 Bb3/4 | " +
            "A3/2 C4/4 | Bb3/2 G3/4 | F3/2 D4/4 | Db4/2 F4/4 | C4/2 F4/4 | E4/2 G4/4 | F4/2 A3/4 | F3/2 R/4";

        private const string TrioOpening =
            "F5/2 D5/4 | D5/4 F5/4 G5/4 | F5/2. | Eb5/4 D5/8 C5/8 A4/4 | G5/2 Eb5/4 | C5/4 Eb5/4 F5/4 | F5/2 Eb5/4 | ";

        private const string PipsThemeInThree =
            "D4/4. F4/8 C5/4 | Bb4/2 G4/4 | F4/2. | F4/2 R/4 | Eb4/4. G4/8 Bb4/4 | A4/2 F4/4 | D5/4 C5/4 A4/4 | Bb4/2.";

        private const string SleighLilt = "R/4 X/4 X/8 X/8";
        private const string TriangleEveryOtherBar = "X/2. | R/2.";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.Waltz, new Dictionary<string, Voicing>
        {
            ["F"] = Voicing.Of("F2", "C3", "A3 C4 F4 A4"),
            ["F/A"] = Voicing.Of("A2", "C3", "A3 C4 F4 A4"),
            ["F/C"] = Voicing.Of("C3", "F2", "A3 C4 F4 A4"),
            ["F7"] = Voicing.Of("F2", "C3", "A3 C4 Eb4 F4"),
            ["F7/A"] = Voicing.Of("A2", "C3", "A3 C4 Eb4 F4"),
            ["Gm"] = Voicing.Of("G2", "D3", "Bb3 D4 G4 Bb4"),
            ["Gm7"] = Voicing.Of("G2", "D3", "Bb3 D4 F4 G4"),
            ["G7"] = Voicing.Of("G2", "D3", "B3 D4 F4 G4"),
            ["A7"] = Voicing.Of("A2", "E3", "A3 C#4 E4 G4"),
            ["Bb"] = Voicing.Of("Bb2", "F2", "Bb3 D4 F4 Bb4"),
            ["Bb/D"] = Voicing.Of("D3", "F2", "Bb3 D4 F4 Bb4"),
            ["Bb/F"] = Voicing.Of("F2", "Bb2", "Bb3 D4 F4 Bb4"),
            ["Bb6"] = Voicing.Of("Bb2", "F2", "Bb3 D4 F4 G4"),
            ["Bbm6"] = Voicing.Of("Bb2", "F2", "Bb3 Db4 F4 G4"),
            ["C7"] = Voicing.Of("C3", "G2", "Bb3 C4 E4 G4"),
            ["C7/E"] = Voicing.Of("E2", "C3", "Bb3 C4 E4 G4"),
            ["Cm7"] = Voicing.Of("C3", "G2", "Bb3 C4 Eb4 G4"),
            ["D7"] = Voicing.Of("D3", "A2", "A3 C4 D4 F#4"),
            ["Dm"] = Voicing.Of("D3", "A2", "A3 D4 F4 A4"),
            ["Eb"] = Voicing.Of("Eb3", "Bb2", "Bb3 Eb4 G4 Bb4"),
        });

        public static Song Create() => new Song(
            "cottage",
            "Kettle on the Hearth",
            "F major, trio in B flat major",
            120,
            Metre.Waltz,
            HallPreset.Chamber,
            2612,
            Parts(),
            new[] { EmbersGlow(), FiresideWaltz(), LowStrain(), CelestaWaltz(), Trio(), TrioWithPipBeneath(), FullWaltz(), Coda() });

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Clarinet, VoiceRole.Lead, new LayerSpec("clarinet", 0)),
            new VoicePart(Counter, VoiceRole.Harmony, new LayerSpec("clarinet", -7)),
            new VoicePart(Celesta, VoiceRole.Lead,
                new LayerSpec("celesta", -1),
                new LayerSpec("glockenspiel", -11, Velocity: 0.7),
                new LayerSpec("harp", -9, Octave: -1)),
            new VoicePart(Sparks, VoiceRole.Arpeggio,
                new LayerSpec("celesta", -5),
                new LayerSpec("glockenspiel", -12, Velocity: 0.7)),
            new VoicePart(Flute, VoiceRole.Harmony, new LayerSpec("flute", -11)),
            new VoicePart(Cello, VoiceRole.Harmony,
                new LayerSpec("cellos", -5),
                new LayerSpec("bassoon", -13)),
            new VoicePart(Harp, VoiceRole.Arpeggio, new LayerSpec("harp", -8)),
            new VoicePart(Pizzicato, VoiceRole.Harmony, new LayerSpec("pizzicato", -11)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -14)),
            new VoicePart(Bass, VoiceRole.Bass,
                new LayerSpec("pizzicato-basses", -7),
                new LayerSpec("cellos", -16)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -18, Velocity: 0.7)),
            new VoicePart(Triangle, VoiceRole.Percussion, new LayerSpec("triangle", -21, Velocity: 0.7)),
        };

        private static Section EmbersGlow()
        {
            const string chords = "F | Dm | Gm7 | C7";
            return new Section("Embers glow", chords, new Dictionary<string, string>
            {
                [Sparks] = "R/4 C6/8 F6/8 A6/4 | R/4 A5/8 D6/8 F6/4 | R/4 Bb5/8 D6/8 G6/4 | E6/4 D6/8 C6/8 Bb5/4",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.RisingEighths),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzBass),
                [Triangle] = $"({TriangleEveryOtherBar})x2",
            });
        }

        private static Section FiresideWaltz() => new Section("Fireside waltz", WaltzChords, new Dictionary<string, string>
        {
            [Clarinet] = $"{WaltzOpening} | {WaltzClosing}",
            [Sparks] = WaltzSparks,
            [Harp] = Accompaniment.Play(WaltzChords, AccompanimentPatterns.RisingEighths),
            [Pizzicato] = Accompaniment.Play(WaltzChords, AccompanimentPatterns.WaltzChords),
            [Bass] = Accompaniment.Play(WaltzChords, AccompanimentPatterns.WaltzBass),
            [SleighBells] = $"(R/2.)x8 ({SleighLilt})x8",
        });

        private static Section LowStrain()
        {
            const string chords = "Dm | A7 | Dm | F | Gm | D7 | Gm | C7 | F | F7/A | Bb | Bbm6 | F/C | D7 | G7 | C7";
            return new Section("Low strain", chords, new Dictionary<string, string>
            {
                [Clarinet] =
                    "D4/4 F4/4 A4/4 | G4/4. F4/8 E4/4 | F4/4 A4/4 D5/4 | C5/2 R/4 | " +
                    "G4/4 Bb4/4 D5/4 | C5/4. Bb4/8 A4/4 | Bb4/4 D5/4 G5/4 | E5/2 R/4 | " +
                    "F5/4 C5/8 D5/8 C5/4 | Eb5/4 C5/4 A4/4 | D5/4 F5/4 Bb5/4 | G5/2 Db5/4 | " +
                    "C5/4 F5/4 A5/4 | A5/4. G5/8 F#5/4 | G5/4 F5/4 D5/4 | E5/4 D5/8 C5/8 Bb4/4",
                [Sparks] =
                    "R/2. | R/2. | R/2. | R/4 A5/8 C6/8 F6/4 | R/2. | R/2. | R/2. | R/4 G5/8 Bb5/8 E6/4 | (R/2.)x8",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.RisingEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzBass),
                [Triangle] = $"({TriangleEveryOtherBar})x8",
            });
        }

        private static Section CelestaWaltz() => new Section("Celesta waltz", WaltzClosingChords, new Dictionary<string, string>
        {
            [Celesta] = OctaveShift.Apply(WaltzClosing, 1),
            [Counter] =
                "A4/2. | G4/2 Bb4/4 | Bb4/2 D5/4 | Db5/2 Bb4/4 | C5/2 A4/4 | Bb4/2 G4/4 | A4/4 F4/4 A4/4 | F4/2 R/4",
            [Pizzicato] = Accompaniment.Play(WaltzClosingChords, AccompanimentPatterns.WaltzChords),
            [Bass] = Accompaniment.Play(WaltzClosingChords, AccompanimentPatterns.WaltzBass),
            [SleighBells] = $"({SleighLilt})x8",
        });

        private static Section Trio() => new Section("Trio", TrioChords, new Dictionary<string, string>
        {
            [Clarinet] = TrioOpening + "D5/2.",
            [Harp] = Accompaniment.Play(TrioChords, AccompanimentPatterns.RisingEighths),
            [Strings] = Accompaniment.Play(TrioChords, AccompanimentPatterns.HeldChord),
            [Bass] = Accompaniment.Play(TrioChords, AccompanimentPatterns.WaltzBass),
            [Triangle] = $"({TriangleEveryOtherBar})x4",
        });

        private static Section TrioWithPipBeneath() => new Section("Trio, Pip's theme beneath", TrioReturnChords, new Dictionary<string, string>
        {
            [Clarinet] = TrioOpening + "D5/2 E5/4",
            [Cello] = PipsThemeInThree,
            [Harp] = Accompaniment.Play(TrioReturnChords, AccompanimentPatterns.RisingEighths),
            [Pizzicato] = Accompaniment.Play(TrioReturnChords, AccompanimentPatterns.WaltzChords),
            [Bass] = Accompaniment.Play(TrioReturnChords, AccompanimentPatterns.WaltzBass),
            [Triangle] = $"({TriangleEveryOtherBar})x4",
        });

        private static Section FullWaltz() => new Section("Full waltz", WaltzChords, new Dictionary<string, string>
        {
            [Clarinet] = $"{WaltzOpening} | {WaltzClosing}",
            [Flute] = OctaveShift.Apply(CelloWaltz, 2),
            [Cello] = CelloWaltz,
            [Sparks] = WaltzSparks,
            [Harp] = Accompaniment.Play(WaltzChords, AccompanimentPatterns.RisingEighths),
            [Pizzicato] = Accompaniment.Play(WaltzChords, AccompanimentPatterns.WaltzChords),
            [Strings] = Accompaniment.Play(WaltzChords, AccompanimentPatterns.HeldChord),
            [Bass] = Accompaniment.Play(WaltzChords, AccompanimentPatterns.WaltzBass),
            [SleighBells] = $"({SleighLilt})x16",
        });

        private static Section Coda()
        {
            const string chords = "Bb6 | Bbm6 | F/C | C7";
            return new Section("Coda", chords, new Dictionary<string, string>
            {
                [Clarinet] = "D5/8 F5/8 Bb5/4 G5/4 | Db5/8 F5/8 G5/4 F5/4 | C5/4 F5/4 A5/4 | G5/2 R/4",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.RisingEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzBass),
                [Triangle] = $"({TriangleEveryOtherBar})x2",
            });
        }
    }
}
