namespace ElfHelp.MusicBaker
{
    // "Lanterns Under the Leaves": E major in six-eight, 96 bars at 96 pulses a minute (144 quarters), exactly two minutes.
    // A skipping flute over plucked strings, with a low, secretive strain for the clarinet. In the glade the bells play the
    // story's own tune once, alone in front: 1-3-5, 5-6-5-3, 1-2-3-5-1, one note to a pulse.
    public static class ForestSong
    {
        private const string Flute = "flute";
        private const string Clarinet = "clarinet";
        private const string Counter = "counter";
        private const string Dancers = "dancers";
        private const string StoryBells = "story-bells";
        private const string Sparks = "sparks";
        private const string Plucked = "plucked";
        private const string Harp = "harp";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string SleighBells = "sleigh-bells";
        private const string Triangle = "triangle";

        private const string SkippingOpeningChords = "E | C#m | A | E | F#m | B7 | E C#m | F#m B7";
        private const string SkippingClosingChords = "E | C#m | A | Am6 | E/B | B7 | E | E";
        private const string SkippingChords = SkippingOpeningChords + " | " + SkippingClosingChords;

        private const string SkippingOpening =
            "B5/4 G#5/8 A5/8 B5/8 E6/8 | C#6/4 G#5/8 E5/4 R/8 | A5/4 C#6/8 B5/8 A5/8 C#6/8 | B5/4. G#5/4 R/8 | " +
            "A5/4 F#5/8 G#5/8 A5/8 C#6/8 | D#6/4 B5/8 A5/4 F#5/8 | G#5/8 B5/8 E6/8 C#6/4 G#5/8 | A5/4 F#5/8 B5/4 R/8";

        private const string SkippingClosing =
            "B5/4 G#5/8 A5/8 B5/8 E6/8 | C#6/4 G#5/8 E5/4 R/8 | A5/4 C#6/8 E6/8 C#6/8 A5/8 | C6/4. A5/4 F#5/8 | " +
            "G#5/8 B5/8 E6/8 G#6/4 E6/8 | F#6/4 D#6/8 B5/8 A5/8 F#5/8 | E5/8 G#5/8 B5/8 E6/4 B5/8 | E6/4. R/4.";

        private const string CounterOpening =
            "G#4/2. | E5/4. C#5/4. | C#5/2. | B4/4. G#4/4. | A4/4. C#5/4. | D#5/4. A4/4. | B4/4. G#4/4. | A4/4. B4/4.";

        private const string CounterClosing =
            "G#4/2. | E5/4. C#5/4. | C#5/2. | C5/4. E5/4. | E5/4. B4/4. | D#5/4. A4/4. | G#4/4. B4/4. | G#4/4. R/4.";

        private const string StoryTune =
            "E5/4. G#5/4. | B5/2. | B5/4. C#6/4. | B5/4. G#5/4. | E5/4. F#5/4. | G#5/4. B5/4. | E5/2. | R/2.";

        private const string SleighPulse = "(X/4.)x2";
        private const string SleighSkip = "(X/4 X/8)x2";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.Jig, new Dictionary<string, Voicing>
        {
            ["E"] = Voicing.Of("E3", "B2", "B3 E4 G#4"),
            ["E/B"] = Voicing.Of("B2", "E3", "B3 E4 G#4"),
            ["E7"] = Voicing.Of("E3", "B2", "B3 D4 G#4"),
            ["F#m"] = Voicing.Of("F#2", "C#3", "C#4 F#4 A4"),
            ["G"] = Voicing.Of("G2", "D3", "B3 D4 G4"),
            ["G#m"] = Voicing.Of("G#2", "D#3", "B3 D#4 G#4"),
            ["G#7"] = Voicing.Of("G#2", "D#3", "C4 D#4 F#4"),
            ["A"] = Voicing.Of("A2", "E3", "C#4 E4 A4"),
            ["Am6"] = Voicing.Of("A2", "E3", "C4 E4 F#4"),
            ["Bm"] = Voicing.Of("B2", "F#2", "B3 D4 F#4"),
            ["B7"] = Voicing.Of("B2", "F#2", "B3 D#4 A4"),
            ["C"] = Voicing.Of("C3", "G2", "C4 E4 G4"),
            ["C#m"] = Voicing.Of("C#3", "G#2", "C#4 E4 G#4"),
            ["D"] = Voicing.Of("D3", "A2", "D4 F#4 A4"),
        });

        public static Song Create() => new Song(
            "forest",
            "Lanterns Under the Leaves",
            "E major, dance in A major",
            144,
            Metre.Jig,
            HallPreset.Concert,
            2812,
            Parts(),
            new[]
            {
                LanternsFlicker(), Skipping(), SecretPath(), SkippingInCompany(),
                BellsInTheGlade(), FairyDance(), SkippingHome(), Coda(),
            });

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Flute, VoiceRole.Lead,
                new LayerSpec("flute", 0),
                new LayerSpec("celesta", -8, Octave: 1),
                new LayerSpec("glockenspiel", -11, Octave: 1, Velocity: 0.8)),
            new VoicePart(Clarinet, VoiceRole.Lead,
                new LayerSpec("clarinet", -1),
                new LayerSpec("pizzicato", -7)),
            new VoicePart(Counter, VoiceRole.Harmony, new LayerSpec("clarinet", -10)),
            new VoicePart(Dancers, VoiceRole.Lead,
                new LayerSpec("flute", -2),
                new LayerSpec("oboe", -8),
                new LayerSpec("celesta", -5)),
            new VoicePart(StoryBells, VoiceRole.Lead,
                new LayerSpec("celesta", 0),
                new LayerSpec("glockenspiel", -3),
                new LayerSpec("music-box", -8, Octave: 1)),
            new VoicePart(Sparks, VoiceRole.Arpeggio,
                new LayerSpec("celesta", -4),
                new LayerSpec("glockenspiel", -8, Velocity: 0.7)),
            new VoicePart(Plucked, VoiceRole.Harmony,
                new LayerSpec("pizzicato", -8),
                new LayerSpec("harp", -13)),
            new VoicePart(Harp, VoiceRole.Arpeggio, new LayerSpec("harp", -11)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -16)),
            new VoicePart(Bass, VoiceRole.Bass, new LayerSpec("pizzicato-basses", -7)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -20, Velocity: 0.7)),
            new VoicePart(Triangle, VoiceRole.Percussion, new LayerSpec("triangle", -21, Velocity: 0.7)),
        };

        private static Section LanternsFlicker()
        {
            const string chords = "E | C#m | A | B7";
            return new Section("Lanterns flicker", chords, new Dictionary<string, string>
            {
                [Sparks] = "R/4. B6/8 G#6/8 E6/8 | R/4. C#7/8 G#6/8 E6/8 | R/4. C#7/8 A6/8 E6/8 | F#6/8 D#6/8 B5/8 A5/4 R/8",
                [Plucked] = "R/2. | " + Accompaniment.Play("C#m | A | B7", JigPatterns.SkippingChords),
                [Bass] = Accompaniment.Play(chords, JigPatterns.SkippingBass),
                [Triangle] = "X/2. | R/2. | X/2. | R/2.",
            });
        }

        private static Section Skipping() => new Section("Skipping", SkippingChords, new Dictionary<string, string>
        {
            [Flute] = $"{SkippingOpening} | {SkippingClosing}",
            [Sparks] = "(R/2.)x3 | R/4. E6/8 G#6/8 B6/8 | (R/2.)x11 | R/4. B5/8 E6/8 G#6/8",
            [Plucked] = Accompaniment.Play(SkippingChords, JigPatterns.SkippingChords),
            [Bass] = Accompaniment.Play(SkippingChords, JigPatterns.SkippingBass),
            [SleighBells] = $"(R/2.)x8 ({SleighPulse})x8",
        });

        private static Section SecretPath()
        {
            const string chords = "C#m | C#m | G#7 | C#m | F#m | C#m | G#7 | G#7 | C#m | A | F#m | E | C | G | Am6 | B7";
            return new Section("Secret path", chords, new Dictionary<string, string>
            {
                [Clarinet] =
                    "C#5/8 R/8 G#4/8 C#5/8 D#5/8 E5/8 | D#5/8 R/8 C#5/8 G#4/4 R/8 | C5/8 R/8 G#4/8 C5/8 D#5/8 F#5/8 | E5/4 C#5/8 G#4/4 R/8 | " +
                    "A4/8 R/8 F#4/8 A4/8 C#5/8 F#5/8 | E5/4 D#5/8 C#5/4 R/8 | D#5/8 C5/8 G#4/8 F#4/8 G#4/8 C5/8 | D#5/4. R/4. | " +
                    "E5/4 G#5/8 F#5/8 E5/8 C#5/8 | C#5/4 E5/8 A5/4 E5/8 | F#5/4 A5/8 G#5/8 F#5/8 C#5/8 | B4/4. E5/4 R/8 | " +
                    "G5/4 E5/8 C5/8 E5/8 G5/8 | D5/4 G5/8 B5/4 G5/8 | A5/4 F#5/8 E5/8 C5/8 E5/8 | D#5/4 F#5/8 B5/4 R/8",
                [Sparks] =
                    "R/2. | R/4. R/8 G#6/8 C#7/8 | R/2. | R/4. R/8 E6/8 G#6/8 | R/2. | R/4. R/8 G#6/8 C#7/8 | R/2. | R/4. D#6/8 F#6/8 C7/8 | " +
                    "(R/2.)x3 | R/4. B5/8 E6/8 G#6/8 | (R/2.)x3 | R/4. D#6/8 F#6/8 A6/8",
                [Plucked] = Accompaniment.Play(chords, JigPatterns.SkippingChords),
                [Strings] = $"(R/2.)x8 {Accompaniment.Play("C#m | A | F#m | E | C | G | Am6 | B7", JigPatterns.HeldChord)}",
                [Bass] = Accompaniment.Play(chords, JigPatterns.SkippingBass),
                [Triangle] = "(X/2. | R/2.)x8",
            });
        }

        private static Section SkippingInCompany() => new Section("Skipping in company", SkippingClosingChords, new Dictionary<string, string>
        {
            [Flute] = SkippingClosing,
            [Counter] = CounterClosing,
            [Plucked] = Accompaniment.Play(SkippingClosingChords, JigPatterns.SkippingChords),
            [Bass] = Accompaniment.Play(SkippingClosingChords, JigPatterns.SkippingBass),
            [SleighBells] = $"({SleighPulse})x8",
        });

        private static Section BellsInTheGlade()
        {
            const string storyChords = "E | E | E A | E | E B7 | E | E | E";
            const string replyChords = "C#m | A | F#m | B7 | G#m | C#m | F#m | B7";
            const string chords = storyChords + " | " + replyChords;
            return new Section("Bells in the glade", chords, new Dictionary<string, string>
            {
                [StoryBells] = $"{StoryTune} | (R/2.)x8",
                [Flute] =
                    "(R/2.)x8 | E6/4. C#6/4. | A5/4 B5/8 C#6/4. | A5/4. C#6/4. | D#6/4. B5/4. | " +
                    "B5/4 D#6/8 G#6/4. | E6/4. C#6/4. | A5/4 C#6/8 F#6/4 E6/8 | D#6/4. R/4.",
                [Harp] = $"(R/2.)x8 {Accompaniment.Play(replyChords, JigPatterns.RollingEighths)}",
                [Strings] = Accompaniment.Play(chords, JigPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, JigPatterns.HeldBass),
            });
        }

        private static Section FairyDance()
        {
            const string chords = "A | D | E7 | A | F#m | Bm | E7 | A | A | D | E7 | C#m | D | A | F#m | B7";
            return new Section("Fairy dance", chords, new Dictionary<string, string>
            {
                [Dancers] =
                    "E5/8 A5/8 C#6/8 E6/4 C#6/8 | D6/4 A5/8 F#5/4 R/8 | E5/8 G#5/8 B5/8 D6/4 B5/8 | C#6/4. A5/4 R/8 | " +
                    "C#6/4 A5/8 F#5/8 A5/8 C#6/8 | D6/4 B5/8 F#5/4 D6/8 | G#5/8 B5/8 D6/8 E6/4 D6/8 | C#6/4 E6/8 A5/4 R/8 | " +
                    "E5/8 A5/8 C#6/8 E6/4 C#6/8 | D6/4 A5/8 F#5/4 R/8 | E5/8 G#5/8 B5/8 D6/4 B5/8 | E6/4. C#6/4 R/8 | " +
                    "F#6/4 D6/8 A5/8 D6/8 F#6/8 | E6/4 C#6/8 A5/4 C#6/8 | A5/8 C#6/8 F#6/8 E6/8 C#6/8 A5/8 | B5/4 D#6/8 F#6/4 R/8",
                [Plucked] = Accompaniment.Play(chords, JigPatterns.SkippingChords),
                [Harp] = Accompaniment.Play(chords, JigPatterns.RollingEighths),
                [Bass] = Accompaniment.Play(chords, JigPatterns.SkippingBass),
                [SleighBells] = $"({SleighSkip})x16",
                [Triangle] = "(X/2. | R/2.)x8",
            });
        }

        private static Section SkippingHome() => new Section("Skipping home", SkippingChords, new Dictionary<string, string>
        {
            [Flute] = $"{SkippingOpening} | {SkippingClosing}",
            [Counter] = $"{CounterOpening} | {CounterClosing}",
            [Sparks] =
                "R/2. | R/4. R/8 G#6/8 C#7/8 | R/2. | R/4. E6/8 G#6/8 B6/8 | R/2. | R/2. | R/2. | R/4. D#6/8 F#6/8 A6/8 | " +
                "R/2. | R/4. R/8 G#6/8 C#7/8 | (R/2.)x5 | R/4. B5/8 E6/8 G#6/8",
            [Plucked] = Accompaniment.Play(SkippingChords, JigPatterns.SkippingChords),
            [Harp] = Accompaniment.Play(SkippingChords, JigPatterns.RollingEighths),
            [Strings] = Accompaniment.Play(SkippingChords, JigPatterns.HeldChord),
            [Bass] = Accompaniment.Play(SkippingChords, JigPatterns.SkippingBass),
            [SleighBells] = $"({SleighSkip})x16",
        });

        private static Section Coda()
        {
            const string chords = "A | Am6 | E/B | B7";
            return new Section("Coda", chords, new Dictionary<string, string>
            {
                [Flute] = "C#6/4 A5/8 E5/8 A5/8 C#6/8 | C6/4. F#5/4 A5/8 | G#5/4 B5/8 E6/4 B5/8 | A5/4 F#5/8 D#5/4 R/8",
                [Plucked] = Accompaniment.Play(chords, JigPatterns.SkippingChords),
                [Strings] = Accompaniment.Play(chords, JigPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, JigPatterns.SkippingBass),
                [SleighBells] = $"({SleighPulse})x4",
            });
        }
    }
}
