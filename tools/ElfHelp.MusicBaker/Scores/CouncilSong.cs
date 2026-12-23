namespace ElfHelp.MusicBaker
{
    // "The Case of the Missing Crumbs": B flat minor with a thinking section in D flat major, a laid-back swing, 60 bars at
    // 120 beats a minute, exactly two minutes. A clarinet snoops, with a muted trumpet at its shoulder, over a tiptoeing
    // bass and brushes. Then the council thinks: the vibraphone asks questions, and the clarinet finds the answer in
    // Pip's theme.
    public static class CouncilSong
    {
        private const double SwingRatio = 2.0 / 3;
        private const double SharpAttackCeilingDbtp = -1.5;

        private const string Snoop = "snoop";
        private const string Questions = "questions";
        private const string PipsAnswer = "pips-answer";
        private const string Murmur = "murmur";
        private const string Fills = "fills";
        private const string Comping = "comping";
        private const string Strings = "strings";
        private const string TiptoeBass = "tiptoe-bass";
        private const string BrushTaps = "brush-taps";
        private const string BrushSwirls = "brush-swirls";
        private const string Ride = "ride";
        private const string SleighBells = "sleigh-bells";
        private const string Tick = "tick";

        private const string SnoopChords =
            "Bbm7 | Bbm7 | Ebm | F7 | Bbm7 | Gb7 | Cdim F7 | Bbm | Bbm7 | Bbm7 | Ebm | Ab7 | Db | Gb | Cdim F7 | Bbm";

        private const string SnoopTune =
            "R/4 F4/8 Bb4/8 R/8 Db5/8 C5/8 Bb4/8 | F5/4. Db5/8 Bb4/4 R/4 | R/4 Eb5/8 Gb5/8 R/8 F5/8 Eb5/8 C5/8 | A4/4. C5/8 Eb5/4 R/4 | " +
            "Db5/8 C5/8 Db5/8 F5/8 R/8 Bb5/8 Ab5/4 | Gb5/4. E5/8 Db5/4 Bb4/4 | C5/8 Eb5/8 Gb5/8 Eb5/8 Eb5/8 C5/8 A4/4 | Bb4/4 R/4 R/2 | " +
            "R/4 F4/8 Bb4/8 R/8 Db5/8 C5/8 Bb4/8 | F5/4. Db5/8 Bb4/4 R/4 | R/4 Eb5/8 Gb5/8 R/8 F5/8 Eb5/8 C5/8 | C5/4. Eb5/8 Gb5/4 R/4 | " +
            "F5/8 Ab5/8 F5/8 Db5/8 R/8 Ab4/8 Db5/4 | Bb5/4. Gb5/8 Db5/4 Bb4/4 | Eb5/8 Gb5/8 C5/8 Eb5/8 A4/4 C5/4 | Bb4/4 R/8 F4/8 Bb4/4 R/4";

        private const string SnoopFills =
            "(R/1)x3 | R/2 R/4 A5/8 C6/8 | (R/1)x3 | R/4 F5/8 Db5/8 C5/8 Db5/8 F5/4 | " +
            "(R/1)x3 | R/2 R/4 C6/8 Eb6/8 | (R/1)x4";

        private const string ThinkingChords = "Db | Bbm7 | Ebm | Ab7 | Db | Gb7 | Fdim | Ab7";
        private const string AnswerChords = "Db | Gb Db/F | Ebm Absus>Ab | Db Ab7 | Db Db7/F | Gb Gbm6 | Db/Ab Ab7 | Db F7";

        private const string SwingRide = "(X/4 X/8 X/8)x2";
        private const string Backbeat = "(R/4 X/4)x2";
        private const string TickTock = "(X/8 R/8)x4";

        private static readonly string SnoopBass = Tiptoeing(
            "Bb2 C3 Db3 F3 Bb2 C3 Db3 D3 Eb3 Gb3 F3 E3 F3 Eb3 C3 A2 Bb2 Db3 F3 G3 Gb3 E3 Db3 B2 C3 Eb3 F3 A2 Bb2 F2 Bb2 A2 " +
            "Bb2 C3 Db3 F3 Bb2 C3 Db3 D3 Eb3 Gb3 F3 Eb3 Ab2 C3 Eb3 C3 Db3 F3 Ab3 F3 Gb3 F3 Db3 B2 C3 Eb3 F3 A2 Bb2 F2 Bb2 F2");

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.March, new Dictionary<string, Voicing>
        {
            ["Ab"] = Voicing.Of("Ab2", "Eb3", "C4 Eb4 Ab4"),
            ["Absus"] = Voicing.Of("Ab2", "Eb3", "Db4 Eb4 Ab4"),
            ["Ab7"] = Voicing.Of("Ab2", "Eb3", "C4 Eb4 Gb4"),
            ["Bbm"] = Voicing.Of("Bb2", "F2", "Db4 F4 Bb4"),
            ["Bbm7"] = Voicing.Of("Bb2", "F2", "Db4 F4 Ab4"),
            ["Cdim"] = Voicing.Of("C3", "Gb2", "C4 Eb4 Gb4"),
            ["Db"] = Voicing.Of("Db3", "Ab2", "Db4 F4 Ab4"),
            ["Db/F"] = Voicing.Of("F2", "Ab2", "Db4 F4 Ab4"),
            ["Db/Ab"] = Voicing.Of("Ab2", "Db3", "Db4 F4 Ab4"),
            ["Db7/F"] = Voicing.Of("F2", "Ab2", "B3 Db4 Ab4"),
            ["Ebm"] = Voicing.Of("Eb3", "Bb2", "Bb3 Eb4 Gb4"),
            ["Fdim"] = Voicing.Of("F2", "B2", "B3 D4 Ab4"),
            ["F7"] = Voicing.Of("F2", "C3", "A3 C4 Eb4"),
            ["Gb"] = Voicing.Of("Gb2", "Db3", "Bb3 Db4 Gb4"),
            ["Gb7"] = Voicing.Of("Gb2", "Db3", "Bb3 Db4 E4"),
            ["Gbm6"] = Voicing.Of("Gb2", "Db3", "A3 Db4 Eb4"),
        });

        public static Song Create() => new Song(
            "council",
            "The Case of the Missing Crumbs",
            "B flat minor, middle section in D flat major",
            120,
            Metre.March,
            HallPreset.Chamber,
            3312,
            Parts(),
            new[] { FootprintsInFlour(), Snooping(), CouncilThinks(), PipHasIt(), EveryoneSnoops(), PointingPaws() },
            SwingRatio,
            SharpAttackCeilingDbtp);

        private static string Tiptoeing(string notes) => string.Join(" ", notes.Split(' ').Select(note => $"{note}/8 R/8"));

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Snoop, VoiceRole.Lead,
                new LayerSpec("muted-trumpet", -8),
                new LayerSpec("clarinet", 0),
                new LayerSpec("vibraphone", -6)),
            new VoicePart(Questions, VoiceRole.Lead,
                new LayerSpec("vibraphone", -1),
                new LayerSpec("celesta", -7, Octave: 1)),
            new VoicePart(PipsAnswer, VoiceRole.Lead,
                new LayerSpec("clarinet", 0),
                new LayerSpec("glockenspiel", -12, Octave: 1)),
            new VoicePart(Murmur, VoiceRole.Harmony, new LayerSpec("clarinet", -10)),
            new VoicePart(Fills, VoiceRole.Arpeggio,
                new LayerSpec("vibraphone", -5),
                new LayerSpec("glockenspiel", -8)),
            new VoicePart(Comping, VoiceRole.Harmony,
                new LayerSpec("pizzicato", -9),
                new LayerSpec("vibraphone", -14)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -15)),
            new VoicePart(TiptoeBass, VoiceRole.Bass, new LayerSpec("acoustic-bass", -3)),
            new VoicePart(BrushTaps, VoiceRole.Percussion, new LayerSpec("brush-tap", -14)),
            new VoicePart(BrushSwirls, VoiceRole.Percussion, new LayerSpec("brush-swirl", -19, Velocity: 0.8)),
            new VoicePart(Ride, VoiceRole.Percussion, new LayerSpec("ride", -20, Velocity: 0.8)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -15, Velocity: 0.8)),
            new VoicePart(Tick, VoiceRole.Percussion, new LayerSpec("woodblock", -21, Velocity: 0.7)),
        };

        private static Section FootprintsInFlour()
        {
            const string chords = "Bbm7 | Bbm7 | Cdim F7 | F7";
            return new Section("Footprints in the flour", chords, new Dictionary<string, string>
            {
                [TiptoeBass] = Tiptoeing("Bb2 C3 Db3 F3 Bb2 Db3 C3 B2 C3 Eb3 F3 A2 F2 A2 C3 A2"),
                [Fills] = "R/1 | R/2 R/4 F5/8 Ab5/8 | R/1 | R/4 C6/8 A5/8 Eb5/4 R/4",
                [BrushSwirls] = "(X/2)x8",
                [BrushTaps] = $"(R/1)x2 ({Backbeat})x2",
                [SleighBells] = $"(R/1)x2 ({Backbeat})x2",
            });
        }

        private static Section Snooping() => new Section("Snooping", SnoopChords, new Dictionary<string, string>
        {
            [Snoop] = SnoopTune,
            [Fills] = SnoopFills,
            [Comping] = Accompaniment.Play(SnoopChords, AccompanimentPatterns.BackbeatChords),
            [TiptoeBass] = SnoopBass,
            [BrushTaps] = $"({Backbeat})x16",
            [BrushSwirls] = "(X/2)x32",
            [SleighBells] = $"(R/1)x8 ({Backbeat})x8",
        });

        private static Section CouncilThinks() => new Section("The council thinks", ThinkingChords, new Dictionary<string, string>
        {
            [Questions] =
                "R/4 Ab4/8 Db5/8 F5/2 | R/4 F5/8 Db5/8 Ab5/2 | R/4 Bb4/8 Eb5/8 Gb5/2 | R/4 Eb5/8 C5/8 Gb5/2 | " +
                "R/4 Ab4/8 Db5/8 F5/2 | R/4 Db5/8 E5/8 Bb5/2 | R/4 F5/8 Ab5/8 B5/2 | C6/4 Gb5/4 Eb5/4 R/4",
            [Strings] = Accompaniment.Play(ThinkingChords, AccompanimentPatterns.HeldChord),
            [TiptoeBass] = Accompaniment.Play(ThinkingChords, AccompanimentPatterns.MarchBass),
            [Tick] = $"({TickTock})x8",
        });

        private static Section PipHasIt() => new Section("Pip has it", AnswerChords, new Dictionary<string, string>
        {
            [PipsAnswer] =
                "F4/4. Ab4/8 Eb5/4 Db5/4 | Bb4/2 Ab4/2 | Gb4/4. Bb4/8 Db5/4 C5/4 | Ab4/2. R/4 | " +
                "F4/4. Ab4/8 Eb5/4 Db5/4 | Bb4/2 Db5/2 | F5/4 Eb5/4 Bb4/4 C5/4 | Db5/2 R/2",
            [Comping] = Accompaniment.Play(AnswerChords, AccompanimentPatterns.BackbeatChords),
            [Strings] = Accompaniment.Play(AnswerChords, AccompanimentPatterns.HeldChord),
            [TiptoeBass] = Accompaniment.Play(AnswerChords, AccompanimentPatterns.WalkingBass),
            [BrushSwirls] = "(X/2)x16",
            [Ride] = $"({SwingRide})x8",
            [SleighBells] = $"({Backbeat})x8",
        });

        private static Section EveryoneSnoops() => new Section("Everyone snoops", SnoopChords, new Dictionary<string, string>
        {
            [Snoop] = SnoopTune,
            [Murmur] =
                "Db4/1 | F4/1 | Gb4/1 | Eb4/1 | F4/1 | E4/1 | Eb4/1 | Db4/2 R/2 | " +
                "Db4/1 | F4/1 | Gb4/1 | Gb4/1 | F4/1 | Gb4/1 | Eb4/1 | Db4/2 R/2",
            [Fills] = SnoopFills,
            [Comping] = Accompaniment.Play(SnoopChords, AccompanimentPatterns.OffbeatChords),
            [TiptoeBass] = SnoopBass,
            [BrushTaps] = $"({Backbeat})x16",
            [Ride] = $"({SwingRide})x16",
            [SleighBells] = $"({SwingRide})x16",
        });

        private static Section PointingPaws()
        {
            const string chords = "Ebm | Bbm7 | Ebm | Bbm7 | Gb7 | Gb7 | Cdim F7 | F7";
            return new Section("Pointing paws", chords, new Dictionary<string, string>
            {
                [Snoop] =
                    "R/4 Eb5/8 Gb5/8 R/8 Bb5/8 Gb5/4 | F5/4. Db5/8 Bb4/4 R/4 | R/4 Gb5/8 Eb5/8 R/8 Bb4/8 Eb5/4 | Db5/4. F5/8 Ab5/4 R/4 | " +
                    "Gb5/8 E5/8 Db5/8 Bb4/8 E5/4 R/4 | Gb5/8 E5/8 Db5/8 E5/8 Bb5/4 R/4 | C5/8 Eb5/8 Gb5/8 Eb5/8 A5/4 C5/4 | F5/4 R/4 F4/4 R/4",
                [Comping] = Accompaniment.Play(chords, AccompanimentPatterns.BackbeatChords),
                [TiptoeBass] = Tiptoeing(
                    "Eb3 Gb3 Bb3 Gb3 Bb2 Db3 F3 D3 Eb3 Gb3 F3 C3 Bb2 Db3 F3 G3 Gb3 E3 Db3 Bb2 Gb2 Bb2 Db3 B2 C3 Eb3 F3 C3 F2 C3 A2 F2"),
                [BrushTaps] = $"({Backbeat})x8",
                [BrushSwirls] = "(X/2)x16",
                [SleighBells] = $"({Backbeat})x8",
            });
        }
    }
}
