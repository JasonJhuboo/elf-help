namespace ElfHelp.MusicBaker
{
    // "The Toymakers' March": G major with a trio in C, 64 bars at 128 beats a minute, exactly two minutes.
    // A toy march in the classic shape: intro, march, march with a countermelody, a woodwind strain, the march upside down
    // (tune in the low reeds, bells chattering on top), Pip's theme as the trio in the subdominant, a bridge that sequences
    // the theme's first bar back towards G, the full march and a short coda ending on the dominant for the loop.
    public static class WorkshopSong
    {
        private const string Whistle = "whistle";
        private const string Reeds = "reeds";
        private const string Woodwinds = "woodwinds";
        private const string Pip = "pip";
        private const string Counter = "counter";
        private const string Bells = "bells";
        private const string Offbeats = "offbeats";
        private const string Broken = "broken";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string HighBlock = "high-block";
        private const string LowBlock = "low-block";
        private const string SleighBells = "sleigh-bells";
        private const string ToySnare = "toy-snare";
        private const string Triangle = "triangle";

        private const string MarchChords = "G | G/B | C | D7 | G | Em | Am7 D7 | G";
        private const string MarchReturnChords = "G | G/B | C | D7 | G G7/B | C Cm6 | G/D D7 | G";

        private const string MarchOpening =
            "G5/8 R/8 B5/8 A5/8 D6/4 B5/4 | G5/8 R/8 B5/8 A5/8 G5/8 A5/8 B5/4 | " +
            "G5/8 R/8 C6/8 B5/8 E6/4 C6/4 | A5/8 B5/8 C6/8 A5/8 F#5/4 R/4 | ";

        private const string MarchFirstEnding =
            "G5/8 R/8 B5/8 A5/8 D6/4 B5/4 | E6/8 R/8 D6/8 B5/8 G5/4 B5/4 | " +
            "C6/8 B5/8 A5/8 G5/8 F#5/8 A5/8 D5/8 F#5/8 | G5/4 R/8 D5/8 G5/4 R/4";

        private const string MarchSecondEnding =
            "G5/8 R/8 B5/8 A5/8 D6/4 F6/4 | E6/4 C6/4 Eb6/4 C6/4 | " +
            "D6/8 B5/8 G5/8 B5/8 A5/8 F#5/8 D5/8 F#5/8 | G5/8 A5/8 B5/8 D6/8 G6/4 R/4";

        private const string CounterMelody =
            "B4/4. C5/8 D5/2 | B4/4. A4/8 G4/2 | C5/2 E5/2 | A4/2 C5/2 | " +
            "B4/2 D5/2 | C5/2 Eb5/2 | D5/2 C5/2 | B4/2. R/4";

        private const string BellsOpening =
            "R/4 D6/8 G6/8 B6/4 R/4 | R/4 D6/8 G6/8 D6/4 R/4 | R/4 E6/8 G6/8 C7/4 R/4 | A6/8 F#6/8 D6/8 F#6/8 A6/4 R/4 | ";

        private const string TickTock = "X/8 R/8 R/4 X/8 R/8 R/4";
        private const string TockAnswer = "R/4 X/8 R/8 R/4 X/8 R/8";
        private const string BusyTick = "X/8 R/8 R/8 X/8 X/8 R/8 X/8 X/8";
        private const string SleighBackbeat = "(R/4 X/4)x2";
        private const string SleighTrot = "(X/8)x8";
        private const string SnareMarch = "X/4 X/8 X/8 X/4 X/4";
        private const string SnareTurn = "X/4 X/8 X/8 X/8 X/16 X/16 X/4";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.March, new Dictionary<string, Voicing>
        {
            ["G"] = Voicing.Of("G2", "D3", "B3 D4 G4"),
            ["G/B"] = Voicing.Of("B2", "D3", "B3 D4 G4"),
            ["G/D"] = Voicing.Of("D3", "G2", "B3 D4 G4"),
            ["G7"] = Voicing.Of("G2", "D3", "B3 D4 F4"),
            ["G7/B"] = Voicing.Of("B2", "D3", "B3 D4 F4"),
            ["Gsus"] = Voicing.Of("G2", "D3", "C4 D4 G4"),
            ["C"] = Voicing.Of("C3", "G2", "C4 E4 G4"),
            ["C/E"] = Voicing.Of("E2", "G2", "C4 E4 G4"),
            ["C/G"] = Voicing.Of("G2", "C3", "C4 E4 G4"),
            ["C7/E"] = Voicing.Of("E2", "C3", "Bb3 C4 E4"),
            ["Cm6"] = Voicing.Of("C3", "G2", "C4 Eb4 A4"),
            ["Dsus"] = Voicing.Of("D3", "A2", "D4 G4 A4"),
            ["D"] = Voicing.Of("D3", "A2", "D4 F#4 A4"),
            ["D7"] = Voicing.Of("D3", "A2", "C4 D4 F#4"),
            ["Dm"] = Voicing.Of("D3", "A2", "D4 F4 A4"),
            ["Em"] = Voicing.Of("E2", "B2", "B3 E4 G4"),
            ["F"] = Voicing.Of("F2", "C3", "C4 F4 A4"),
            ["Fm6"] = Voicing.Of("F2", "C3", "Ab3 C4 D4"),
            ["Am"] = Voicing.Of("A2", "E3", "C4 E4 A4"),
            ["Am7"] = Voicing.Of("A2", "E3", "C4 E4 G4"),
            ["A7"] = Voicing.Of("A2", "E3", "C#4 E4 G4"),
            ["Bm"] = Voicing.Of("B2", "F#2", "B3 D4 F#4"),
        });

        public static Song Create() => new Song(
            "workshop",
            "The Toymakers' March",
            "G major, trio in C major",
            128,
            Metre.March,
            HallPreset.Chamber,
            2512,
            Parts(),
            new[] { WindingUp(), March(), MarchWithCountermelody(), WoodwindStrain(), MarchUpsideDown(), PipsTrio(), Bridge(), FullMarch(), Coda() });

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Whistle, VoiceRole.Lead,
                new LayerSpec("ocarina", -1),
                new LayerSpec("glockenspiel", -9, Velocity: 0.85),
                new LayerSpec("pizzicato", -5, Octave: -1)),
            new VoicePart(Reeds, VoiceRole.Lead,
                new LayerSpec("clarinet", 0, Articulation: Articulation.Detached),
                new LayerSpec("bassoon", -5, Articulation: Articulation.Detached)),
            new VoicePart(Woodwinds, VoiceRole.Lead,
                new LayerSpec("flute", -1),
                new LayerSpec("oboe", -9, Velocity: 0.8)),
            new VoicePart(Pip, VoiceRole.Lead,
                new LayerSpec("flute", -1),
                new LayerSpec("music-box", -4, Octave: 1),
                new LayerSpec("clarinet", -9, Octave: -1)),
            new VoicePart(Counter, VoiceRole.Harmony, new LayerSpec("clarinet", -8)),
            new VoicePart(Bells, VoiceRole.Arpeggio,
                new LayerSpec("glockenspiel", -8),
                new LayerSpec("music-box", -12)),
            new VoicePart(Offbeats, VoiceRole.Harmony,
                new LayerSpec("pizzicato", -8),
                new LayerSpec("marimba", -13)),
            new VoicePart(Broken, VoiceRole.Arpeggio,
                new LayerSpec("harp", -9),
                new LayerSpec("music-box", -15, Octave: 1)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -14)),
            new VoicePart(Bass, VoiceRole.Bass,
                new LayerSpec("pizzicato-basses", -5),
                new LayerSpec("tuba", -13, Articulation: Articulation.Staccato)),
            new VoicePart(HighBlock, VoiceRole.Percussion, new LayerSpec("woodblock", -17)),
            new VoicePart(LowBlock, VoiceRole.Percussion, new LayerSpec("woodblock-low", -17)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -18, Velocity: 0.8)),
            new VoicePart(ToySnare, VoiceRole.Percussion, new LayerSpec("snare", -19, Velocity: 0.6)),
            new VoicePart(Triangle, VoiceRole.Percussion, new LayerSpec("triangle", -23, Velocity: 0.7)),
        };

        private static Section WindingUp()
        {
            const string chords = "G | G | C | D7";
            return new Section("Winding up", chords, new Dictionary<string, string>
            {
                [Bells] =
                    "(G6/8 R/8 D6/8 R/8 B5/8 R/8 D6/8 R/8)x2 | " +
                    "E6/8 R/8 C6/8 R/8 G5/8 R/8 C6/8 R/8 | A5/8 R/8 C6/8 R/8 F#6/8 A6/8 R/4",
                [Offbeats] = "R/1 | " + Accompaniment.Play("G | C | D7", AccompanimentPatterns.BackbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [HighBlock] = $"({TickTock})x4",
                [LowBlock] = $"({TockAnswer})x4",
            });
        }

        private static Section March() => new Section("March", MarchChords, new Dictionary<string, string>
        {
            [Whistle] = MarchOpening + MarchFirstEnding,
            [Offbeats] = Accompaniment.Play(MarchChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(MarchChords, AccompanimentPatterns.MarchBass),
            [HighBlock] = $"({TickTock})x8",
            [LowBlock] = $"({TockAnswer})x8",
            [SleighBells] = $"({SleighBackbeat})x8",
        });

        private static Section MarchWithCountermelody() => new Section("March with countermelody", MarchReturnChords, new Dictionary<string, string>
        {
            [Whistle] = MarchOpening + MarchSecondEnding,
            [Counter] = CounterMelody,
            [Offbeats] = Accompaniment.Play(MarchReturnChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(MarchReturnChords, AccompanimentPatterns.WalkingBass),
            [HighBlock] = $"({TickTock})x8",
            [LowBlock] = $"({TockAnswer})x8",
            [SleighBells] = $"({SleighBackbeat})x8",
            [ToySnare] = $"(({SnareMarch})x3 {SnareTurn})x2",
        });

        private static Section WoodwindStrain()
        {
            const string chords = "Em | Bm | C | G | Em | A7 | D | D7";
            return new Section("Woodwind strain", chords, new Dictionary<string, string>
            {
                [Woodwinds] =
                    "B5/4 E6/8 D6/8 B5/4 G5/4 | F#5/4 B5/8 A5/8 F#5/4 D5/4 | E5/8 F#5/8 G5/8 A5/8 G5/4 E5/4 | D5/4 G5/4 B5/2 | " +
                    "B5/4 E6/8 F#6/8 G6/4 E6/4 | C#6/4 E6/8 D6/8 C#6/4 A5/4 | D6/8 C#6/8 D6/8 E6/8 F#6/4 D6/4 | C6/8 A5/8 F#5/8 A5/8 D5/4 R/4",
                [Offbeats] = Accompaniment.Play(chords, AccompanimentPatterns.OffbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [HighBlock] = $"({BusyTick})x8",
                [Triangle] = "(X/1 | R/1)x4",
            });
        }

        private static Section MarchUpsideDown() => new Section("March upside down", MarchChords, new Dictionary<string, string>
        {
            [Reeds] = OctaveShift.Apply(MarchOpening + MarchFirstEnding, -1),
            [Bells] =
                BellsOpening +
                "R/4 D6/8 G6/8 B6/4 R/4 | R/4 E6/8 G6/8 B6/4 R/4 | R/4 C6/8 E6/8 A6/8 F#6/8 D6/4 | G6/4 R/8 D6/8 G6/4 R/4",
            [Offbeats] = Accompaniment.Play(MarchChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(MarchChords, AccompanimentPatterns.MarchBass),
            [HighBlock] = $"({TickTock})x8",
            [LowBlock] = $"({TockAnswer})x8",
            [ToySnare] = $"(({SnareMarch})x3 {SnareTurn})x2",
        });

        private static Section PipsTrio()
        {
            const string chords = "C | F C/E | Dm Gsus>G | C G7 | C C7/E | F Fm6 | C/G G7 | C";
            return new Section("Trio: Pip's theme", chords, new Dictionary<string, string>
            {
                [Pip] =
                    "E5/4. G5/8 D6/4 C6/4 | A5/2 G5/2 | F5/4. A5/8 C6/4 B5/4 | G5/2. R/4 | " +
                    "E5/4. G5/8 D6/4 C6/4 | A5/2 C6/2 | E6/4 D6/4 A5/4 B5/4 | C6/2. R/4",
                [Broken] = Accompaniment.Play(chords, AccompanimentPatterns.BrokenEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [SleighBells] = $"({SleighTrot})x8",
                [Triangle] = "(X/1 | R/1)x4",
            });
        }

        private static Section Bridge()
        {
            const string chords = "Am G/B | Em | F | C | Em D | A7 | Am7 D7 | D7";
            return new Section("Bridge", chords, new Dictionary<string, string>
            {
                [Woodwinds] =
                    "C5/4. E5/8 B5/4 A5/4 | G5/2 B5/4 G5/4 | A5/4. C6/8 G6/4 F6/4 | E6/2 C6/2 | " +
                    "G5/4. B5/8 F#6/4 E6/4 | C#6/2 E6/2 | C6/4 E6/4 D6/4 A5/4 | F#5/8 G5/8 A5/8 B5/8 C6/8 B5/8 A5/8 F#5/8",
                [Broken] = Accompaniment.Play(chords, AccompanimentPatterns.BrokenEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WalkingBass),
                [HighBlock] = $"({TickTock})x4 ({BusyTick})x4",
                [LowBlock] = $"({TockAnswer})x4 (R/1)x4",
                [ToySnare] = $"(R/1)x6 ({SnareTurn})x2",
            });
        }

        private static Section FullMarch() => new Section("Full march", MarchReturnChords, new Dictionary<string, string>
        {
            [Whistle] = MarchOpening + MarchSecondEnding,
            [Counter] = CounterMelody,
            [Bells] =
                BellsOpening +
                "R/4 D6/8 G6/8 B6/4 R/4 | R/4 E6/8 G6/8 R/4 G6/8 A6/8 | R/4 B6/8 G6/8 R/4 A6/8 F#6/8 | R/2 B6/8 D7/8 G6/4",
            [Offbeats] = Accompaniment.Play(MarchReturnChords, AccompanimentPatterns.BackbeatChords),
            [Strings] = Accompaniment.Play(MarchReturnChords, AccompanimentPatterns.HeldChord),
            [Bass] = Accompaniment.Play(MarchReturnChords, AccompanimentPatterns.WalkingBass),
            [HighBlock] = $"({TickTock})x8",
            [LowBlock] = $"({TockAnswer})x8",
            [SleighBells] = $"({SleighTrot})x8",
            [ToySnare] = $"(({SnareMarch})x3 {SnareTurn})x2",
        });

        private static Section Coda()
        {
            const string chords = "Em | C Cm6 | G/D Am7 | Dsus>D D7";
            return new Section("Coda", chords, new Dictionary<string, string>
            {
                [Whistle] =
                    "B5/8 R/8 E5/8 F#5/8 G5/4 B5/4 | E6/8 R/8 C6/8 D6/8 Eb6/4 C6/4 | " +
                    "D6/8 B5/8 G5/8 B5/8 C6/4 A5/4 | G5/4 F#5/4 A5/8 C6/8 R/4",
                [Offbeats] = Accompaniment.Play(chords, AccompanimentPatterns.BackbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [HighBlock] = $"({TickTock})x4",
                [LowBlock] = $"({TockAnswer})x4",
                [SleighBells] = $"({SleighBackbeat})x4",
            });
        }
    }
}
