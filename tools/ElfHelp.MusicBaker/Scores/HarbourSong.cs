namespace ElfHelp.MusicBaker
{
    // "The Penguin Shuffle": A major with a middle section in C, 72 bars at 144 beats a minute, exactly two minutes, swung.
    // An accordion waddles over a tuba on ragtime chords; flutes and bells open out in the sunny middle. Then the band
    // tiptoes while the tuba, down below, plays Pip's theme. The coda ends on the dominant for the loop.
    public static class HarbourSong
    {
        private const double ShuffleRatio = 0.64;

        private const string Accordion = "accordion";
        private const string Piper = "piper";
        private const string Answer = "answer";
        private const string Sunshine = "sunshine";
        private const string Bells = "bells";
        private const string Tiptoe = "tiptoe";
        private const string Chugs = "chugs";
        private const string Glitter = "glitter";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string TubaTune = "tuba-tune";
        private const string SleighBells = "sleigh-bells";
        private const string Shaker = "shaker";

        private const string ShuffleOpeningChords = "A | F#7 | B7 | E7 | A A7/C# | D D#dim | A/E E7 | ";
        private const string TurnaroundChords = ShuffleOpeningChords + "A E7";
        private const string ClosingChords = ShuffleOpeningChords + "A";
        private const string LiftingChords = ShuffleOpeningChords + "A G7";

        private const string ShuffleOpening =
            "E5/8 C#5/8 E5/8 A5/8 R/8 E5/8 C#5/4 | E5/8 C#5/8 E5/8 A#5/8 R/8 F#5/8 E5/4 | " +
            "D#5/8 B4/8 D#5/8 A5/8 R/8 F#5/8 D#5/4 | E5/4 G#5/8 B5/8 D6/4 R/4 | " +
            "C#6/8 A5/8 C#6/8 E6/8 R/8 C#6/8 A5/4 | D6/8 A5/8 F#5/8 A5/8 C6/4 A5/4 | " +
            "E6/8 C#6/8 A5/8 C#6/8 B5/4 G#5/4 | ";

        private const string TurnaroundEnding = "A5/4 R/8 E5/8 G#5/4 R/4";
        private const string PlopEnding = "A5/4 C#6/8 A5/8 A4/4 R/4";

        private const string BellAnswers =
            "R/2 R/4 E6/8 A6/8 | R/2 R/4 C#6/8 F#6/8 | R/2 R/4 B5/8 D#6/8 | R/4 E6/8 G#6/8 B6/4 G#6/4 | " +
            "R/2 R/4 E6/8 A6/8 | R/4 A6/8 F#6/8 C7/4 A6/4 | R/2 B6/8 G#6/8 E6/4 | R/2 A6/8 E6/8 A6/4";

        private const string PipsThemeForTuba =
            "C#2/4. E2/8 B2/4 A2/4 | F#2/2 E2/2 | D2/4. F#2/8 A2/4 G#2/4 | E2/2. R/4 | " +
            "C#2/4. E2/8 B2/4 A2/4 | F#2/2 A2/2 | C#3/4 B2/4 F#2/4 G#2/4 | A2/2. R/4";

        private const string SleighBackbeat = "(R/4 X/4)x2";
        private const string SleighShuffle = "(X/4 X/8 X/8)x2";
        private const string ShakerShuffle = "(X/8 X/8)x4";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.March, new Dictionary<string, Voicing>
        {
            ["A"] = Voicing.Of("A2", "E2", "C#4 E4 A4"),
            ["A/C#"] = Voicing.Of("C#3", "E2", "C#4 E4 A4"),
            ["A/E"] = Voicing.Of("E2", "A2", "C#4 E4 A4"),
            ["A7/C#"] = Voicing.Of("C#3", "E2", "C#4 E4 G4"),
            ["Am"] = Voicing.Of("A2", "E2", "C4 E4 A4"),
            ["B7"] = Voicing.Of("B2", "F#2", "B3 D#4 A4"),
            ["Bm"] = Voicing.Of("B2", "F#2", "B3 D4 F#4"),
            ["C"] = Voicing.Of("C3", "G2", "C4 E4 G4"),
            ["C/E"] = Voicing.Of("E2", "G2", "C4 E4 G4"),
            ["C/G"] = Voicing.Of("G2", "C3", "C4 E4 G4"),
            ["C7"] = Voicing.Of("C3", "G2", "Bb3 E4 G4"),
            ["D"] = Voicing.Of("D3", "A2", "D4 F#4 A4"),
            ["Dm6"] = Voicing.Of("D3", "A2", "D4 F4 B4"),
            ["Dm7"] = Voicing.Of("D3", "A2", "C4 F4 A4"),
            ["D#dim"] = Voicing.Of("D#3", "A2", "C4 F#4 A4"),
            ["E"] = Voicing.Of("E2", "B2", "B3 E4 G#4"),
            ["Esus"] = Voicing.Of("E2", "B2", "B3 E4 A4"),
            ["E7"] = Voicing.Of("E2", "B2", "B3 D4 G#4"),
            ["Em"] = Voicing.Of("E2", "B2", "B3 E4 G4"),
            ["F"] = Voicing.Of("F2", "C3", "C4 F4 A4"),
            ["Fm6"] = Voicing.Of("F2", "C3", "D4 F4 Ab4"),
            ["F#7"] = Voicing.Of("F#2", "C#3", "C#4 E4 A#4"),
            ["F#m"] = Voicing.Of("F#2", "C#3", "C#4 F#4 A4"),
            ["G/B"] = Voicing.Of("B2", "D3", "B3 D4 G4"),
            ["G7"] = Voicing.Of("G2", "D3", "B3 D4 F4"),
        });

        public static Song Create() => new Song(
            "harbour",
            "The Penguin Shuffle",
            "A major, middle section in C major",
            144,
            Metre.March,
            HallPreset.Chamber,
            2712,
            Parts(),
            new[]
            {
                TubaWaddlesIn(), Shuffle(), ShuffleWithBells(), CallAndAnswer(), PiperShuffle(),
                SunOnTheIce(), TubaRemembersPip(), FullShuffle(), Coda(),
            },
            ShuffleRatio);

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Accordion, VoiceRole.Lead,
                new LayerSpec("accordion", 0),
                new LayerSpec("xylophone", -8, Octave: 1, Velocity: 0.9)),
            new VoicePart(Piper, VoiceRole.Lead,
                new LayerSpec("xylophone", -2),
                new LayerSpec("piccolo", -6, Octave: 1)),
            new VoicePart(Answer, VoiceRole.Harmony, new LayerSpec("accordion", -7)),
            new VoicePart(Sunshine, VoiceRole.Lead,
                new LayerSpec("flute", 0),
                new LayerSpec("piccolo", -8, Octave: 1),
                new LayerSpec("glockenspiel", -6),
                new LayerSpec("accordion", -9, Octave: -1)),
            new VoicePart(Bells, VoiceRole.Arpeggio,
                new LayerSpec("glockenspiel", -5),
                new LayerSpec("music-box", -11)),
            new VoicePart(Tiptoe, VoiceRole.Lead,
                new LayerSpec("xylophone", -5),
                new LayerSpec("glockenspiel", -12)),
            new VoicePart(Chugs, VoiceRole.Harmony,
                new LayerSpec("accordion-chords", -11, Articulation: Articulation.Staccato),
                new LayerSpec("pizzicato", -11)),
            new VoicePart(Glitter, VoiceRole.Arpeggio, new LayerSpec("celesta", -9)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -14)),
            new VoicePart(Bass, VoiceRole.Bass,
                new LayerSpec("tuba", -4, Articulation: Articulation.Detached),
                new LayerSpec("pizzicato-basses", -9)),
            new VoicePart(TubaTune, VoiceRole.Bass,
                new LayerSpec("tuba", -2, Articulation: Articulation.Normal),
                new LayerSpec("bassoon", -7, Octave: 1)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -16, Velocity: 0.8)),
            new VoicePart(Shaker, VoiceRole.Percussion, new LayerSpec("shaker", -19, Velocity: 0.7)),
        };

        private static Section TubaWaddlesIn()
        {
            const string chords = "A | F#7 | B7 | E7";
            return new Section("Tuba waddles in", chords, new Dictionary<string, string>
            {
                [Bells] = "R/1 | R/1 | R/2 D#6/8 F#6/8 A6/4 | R/4 G#6/8 E6/8 B5/4 D6/4",
                [Chugs] = "R/1 | " + Accompaniment.Play("F#7 | B7 | E7", AccompanimentPatterns.BackbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaddlingBass),
                [SleighBells] = $"({SleighBackbeat})x4",
            });
        }

        private static Section Shuffle() => new Section("Shuffle", TurnaroundChords, new Dictionary<string, string>
        {
            [Accordion] = ShuffleOpening + TurnaroundEnding,
            [Chugs] = Accompaniment.Play(TurnaroundChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(TurnaroundChords, AccompanimentPatterns.WaddlingBass),
            [SleighBells] = $"({SleighBackbeat})x8",
        });

        private static Section ShuffleWithBells() => new Section("Shuffle with bells", ClosingChords, new Dictionary<string, string>
        {
            [Accordion] = ShuffleOpening + PlopEnding,
            [Bells] = BellAnswers,
            [Chugs] = Accompaniment.Play(ClosingChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(ClosingChords, AccompanimentPatterns.WaddlingBass),
            [SleighBells] = $"({SleighBackbeat})x8",
            [Shaker] = $"({ShakerShuffle})x8",
        });

        private static Section CallAndAnswer()
        {
            const string chords = "D | A | D | A | Bm | F#m | B7 | E7";
            return new Section("Call and answer", chords, new Dictionary<string, string>
            {
                [Accordion] =
                    "F#5/4. E5/8 D5/8 F#5/8 A5/4 | E5/4 C#5/4 R/2 | F#5/4. E5/8 F#5/8 A5/8 D6/4 | C#6/4 A5/4 R/2 | " +
                    "B5/8 D6/8 B5/8 F#5/8 D5/4 F#5/4 | A5/8 C#6/8 A5/8 F#5/8 C#5/4 F#5/4 | " +
                    "D#5/8 F#5/8 A5/8 B5/8 D#6/4 B5/4 | E6/4 D6/8 B5/8 G#5/4 R/4",
                [Bells] = "R/1 | R/2 E6/8 A6/8 C#7/4 | R/1 | R/2 C#6/8 E6/8 A6/4 | (R/1)x4",
                [Chugs] = Accompaniment.Play(chords, AccompanimentPatterns.OffbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [Shaker] = $"({ShakerShuffle})x8",
            });
        }

        private static Section PiperShuffle() => new Section("Piper's shuffle", LiftingChords, new Dictionary<string, string>
        {
            [Piper] = ShuffleOpening + PlopEnding,
            [Answer] =
                "C#5/2 E5/2 | C#5/2 A#4/2 | B4/2 D#5/2 | D5/2 B4/2 | E5/2 C#5/2 | D5/2 D#5/2 | E5/2 D5/2 | C#5/2 B4/2",
            [Chugs] = Accompaniment.Play(LiftingChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(LiftingChords, AccompanimentPatterns.WaddlingBass),
            [SleighBells] = $"({SleighBackbeat})x8",
        });

        private static Section SunOnTheIce()
        {
            const string chords = "C | G/B | Am | Em | F | C/E | Dm7 | G7 | C | G/B | Am | C7 | F | Fm6 | C/G G7 | C E7";
            return new Section("Sun on the ice", chords, new Dictionary<string, string>
            {
                [Sunshine] =
                    "G5/2 E5/8 G5/8 C6/4 | D6/2. B5/4 | C6/2 A5/8 C6/8 E6/4 | B5/2. R/4 | " +
                    "A5/2 F5/8 A5/8 C6/4 | G5/2 C6/4 E6/4 | D6/4 C6/8 A5/8 F5/4 A5/4 | B5/2 G5/4 R/4 | " +
                    "G5/2 E5/8 G5/8 C6/4 | D6/2. B5/4 | C6/2 A5/8 C6/8 E6/4 | E6/2 C6/4 Bb5/4 | " +
                    "A5/4 C6/4 F6/2 | F6/4 D6/4 Ab5/2 | G5/4 C6/4 D6/4 B5/4 | C6/2 B5/4 G#5/4",
                [Glitter] = OctaveShift.Apply(Accompaniment.Play(chords, AccompanimentPatterns.BrokenEighths), 1),
                [Chugs] = Accompaniment.Play(chords, AccompanimentPatterns.OffbeatChords),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WalkingBass),
                [SleighBells] = $"({SleighShuffle})x16",
            });
        }

        private static Section TubaRemembersPip()
        {
            const string chords = "A | D A/C# | Bm Esus>E | A E7 | A A7/C# | D Dm6 | A/E E7 | A";
            return new Section("Tuba remembers Pip", chords, new Dictionary<string, string>
            {
                [TubaTune] = PipsThemeForTuba,
                [Tiptoe] =
                    "R/8 E6/8 R/8 C#6/8 R/8 E6/8 A5/4 | R/8 F#6/8 R/8 A5/8 R/8 E6/8 C#6/4 | " +
                    "R/8 F#6/8 R/8 D6/8 R/4 B5/8 E6/8 | R/8 E6/8 C#6/8 A5/8 B5/8 D6/8 E6/4 | " +
                    "R/8 E6/8 R/8 C#6/8 R/8 G6/8 E6/4 | R/8 F#6/8 R/8 D6/8 R/8 F6/8 D6/4 | " +
                    "R/8 E6/8 C#6/8 A5/8 R/8 B5/8 D6/4 | C#6/4 R/8 A5/8 E6/4 R/4",
                [Chugs] = Accompaniment.Play(chords, AccompanimentPatterns.BackbeatChords),
                [SleighBells] = $"({SleighBackbeat})x8",
            });
        }

        private static Section FullShuffle() => new Section("Full shuffle", ClosingChords, new Dictionary<string, string>
        {
            [Accordion] = ShuffleOpening + PlopEnding,
            [Piper] = ShuffleOpening + PlopEnding,
            [Bells] = BellAnswers,
            [Chugs] = Accompaniment.Play(ClosingChords, AccompanimentPatterns.OffbeatChords),
            [Strings] = Accompaniment.Play(ClosingChords, AccompanimentPatterns.HeldChord),
            [Bass] = Accompaniment.Play(ClosingChords, AccompanimentPatterns.WaddlingBass),
            [SleighBells] = $"({SleighShuffle})x8",
            [Shaker] = $"({ShakerShuffle})x8",
        });

        private static Section Coda()
        {
            const string chords = "D D#dim | A/E F#7 | B7 | E7";
            return new Section("Coda", chords, new Dictionary<string, string>
            {
                [Accordion] =
                    "F#5/8 A5/8 D6/8 A5/8 C6/4 A5/4 | E6/8 C#6/8 A5/8 C#6/8 A#5/4 C#6/4 | " +
                    "B5/8 A5/8 F#5/8 D#5/8 B4/4 D#5/4 | E5/4 G#5/4 B5/4 R/4",
                [Chugs] = Accompaniment.Play(chords, AccompanimentPatterns.BackbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaddlingBass),
                [SleighBells] = $"({SleighBackbeat})x4",
            });
        }
    }
}
