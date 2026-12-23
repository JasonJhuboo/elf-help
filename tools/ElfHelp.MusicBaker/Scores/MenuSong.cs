namespace ElfHelp.MusicBaker
{
    // "Snowfall at the Workshop": D major, 24 bars at 96 beats a minute, exactly one minute.
    // Introduces Pip's theme, whose fingerprint is its first bar: a long third, a skip up to the fifth, a leap to the high
    // ninth that sighs down a step (F# . A E D in this key). The last bar is the dominant, leading home to the intro.
    public static class MenuSong
    {
        private const string Tune = "tune";
        private const string Snowflakes = "snowflakes";
        private const string Harp = "harp";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string SleighBells = "sleigh-bells";
        private const string Triangle = "triangle";

        private const string SleighWalk = "(X/4)x4";
        private const string SleighTrot = "(X/4 X/8 X/8)x2";
        private const string TriangleOnTheBar = "X/1";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.March, new Dictionary<string, Voicing>
        {
            ["D"] = Voicing.Of("D3", "A2", "A3 D4 F#4 A4"),
            ["D/F#"] = Voicing.Of("F#2", "D3", "A3 D4 F#4 A4"),
            ["D/A"] = Voicing.Of("A2", "D3", "A3 D4 F#4 A4"),
            ["D7/F#"] = Voicing.Of("F#2", "D3", "A3 C4 D4 F#4"),
            ["G"] = Voicing.Of("G2", "D3", "B3 D4 G4 B4"),
            ["Gmaj7"] = Voicing.Of("G2", "D3", "B3 D4 F#4 B4"),
            ["Gm6"] = Voicing.Of("G2", "D3", "Bb3 D4 E4 G4"),
            ["Em"] = Voicing.Of("E3", "B2", "B3 E4 G4 B4"),
            ["Em7"] = Voicing.Of("E3", "B2", "B3 D4 G4 B4"),
            ["Asus"] = Voicing.Of("A2", "E3", "A3 D4 E4 A4"),
            ["A"] = Voicing.Of("A2", "E3", "A3 C#4 E4 A4"),
            ["A7"] = Voicing.Of("A2", "E3", "G3 C#4 E4 G4"),
            ["Bm"] = Voicing.Of("B2", "F#3", "B3 D4 F#4 B4"),
            ["B7"] = Voicing.Of("B2", "F#3", "A3 D#4 F#4 B4"),
            ["F#m"] = Voicing.Of("F#2", "C#3", "A3 C#4 F#4 A4"),
        });

        public static Song Create() => new Song(
            "menu",
            "Snowfall at the Workshop",
            "D major",
            96,
            Metre.March,
            HallPreset.Concert,
            2412,
            Parts(),
            new[] { FirstFlakes(), PipsTheme(), LampsInTheWindow(), PipsThemeReturns() });

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Tune, VoiceRole.Lead,
                new LayerSpec("music-box", 0),
                new LayerSpec("celesta", -7, Velocity: 0.8),
                new LayerSpec("flute", -10, Octave: -1, Velocity: 0.7)),
            new VoicePart(Snowflakes, VoiceRole.Arpeggio,
                new LayerSpec("celesta", -7),
                new LayerSpec("glockenspiel", -16, Velocity: 0.6)),
            new VoicePart(Harp, VoiceRole.Arpeggio, new LayerSpec("harp", -8)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -13)),
            new VoicePart(Bass, VoiceRole.Bass,
                new LayerSpec("cellos", -12),
                new LayerSpec("pizzicato", -12, Velocity: 0.8)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -20, Velocity: 0.7)),
            new VoicePart(Triangle, VoiceRole.Percussion, new LayerSpec("triangle", -24, Velocity: 0.7)),
        };

        private static Section FirstFlakes()
        {
            const string chords = "D | Gmaj7 | D | Em7 Asus>A";
            return new Section("First flakes", chords, new Dictionary<string, string>
            {
                [Snowflakes] =
                    "R/4 A6/8 F#6/8 E6/8 D6/8 A5/4 | R/4 B6/8 F#6/8 D6/8 B5/8 D6/4 | " +
                    "R/4 A6/8 F#6/8 E6/8 F#6/8 D6/4 | E6/8 D6/8 B5/8 G5/8 A5/4 C#6/4",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.RisingEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.HeldBass),
                [Triangle] = "X/1 | R/1 | X/1 | R/1",
            });
        }

        private static Section PipsTheme()
        {
            const string chords = "D | G D/F# | Em Asus>A | D A7 | D D7/F# | G Gm6 | D/A A7 | D";
            return new Section("Pip's theme", chords, new Dictionary<string, string>
            {
                [Tune] =
                    "F#5/4. A5/8 E6/4 D6/4 | B5/2 A5/2 | G5/4. B5/8 D6/4 C#6/4 | A5/2. R/4 | " +
                    "F#5/4. A5/8 E6/4 D6/4 | B5/2 D6/2 | F#6/4 E6/4 B5/4 C#6/4 | D6/2. R/4",
                [Snowflakes] =
                    "R/1 | R/1 | R/1 | R/2 C#6/8 E6/8 G6/8 E6/8 | " +
                    "R/1 | R/4 D6/8 G6/8 R/4 Bb6/8 G6/8 | R/1 | R/4 F#6/8 A6/8 D7/8 A6/8 F#6/4",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.RisingEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.RockingBass),
                [SleighBells] = $"({SleighWalk})x8",
            });
        }

        private static Section LampsInTheWindow()
        {
            const string chords = "Bm | F#m | G | D | Em7 | A7 | D B7 | Em7 A7";
            return new Section("Lamps in the window", chords, new Dictionary<string, string>
            {
                [Tune] =
                    "D6/4. C#6/8 B5/4 F#5/4 | A5/2. C#6/4 | B5/4. A5/8 G5/4 B5/4 | A5/2 F#5/2 | " +
                    "G5/4. A5/8 B5/4 D6/4 | E6/4. D6/8 C#6/4 A5/4 | F#6/2 D#6/2 | E6/4 B5/4 C#6/4 A5/4",
                [Snowflakes] =
                    "R/1 | R/4 C#6/8 F#6/8 A6/8 F#6/8 R/4 | R/1 | R/4 D6/8 F#6/8 R/4 A6/8 D6/8 | " +
                    "R/1 | R/1 | R/4 A6/8 F#6/8 R/4 B6/8 F#6/8 | R/1",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.RipplingSixteenths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.RockingBass),
                [SleighBells] = $"({SleighTrot})x8",
                [Triangle] = $"({TriangleOnTheBar})x8",
            });
        }

        private static Section PipsThemeReturns()
        {
            const string chords = "D D7/F# | G Gm6 | D/A Em7 | Asus>A A7";
            return new Section("Pip's theme returns", chords, new Dictionary<string, string>
            {
                [Tune] = "F#5/4. A5/8 E6/4 D6/4 | B5/2 D6/2 | F#6/4 E6/4 D6/4 B5/4 | A5/2. R/4",
                [Snowflakes] = "R/1 | R/4 D6/8 G6/8 R/4 Bb6/8 G6/8 | R/1 | R/2 E6/8 G6/8 A6/8 C#7/8",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.RisingEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.HeldBass),
                [SleighBells] = $"({SleighWalk})x4",
            });
        }
    }
}
