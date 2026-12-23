namespace ElfHelp.MusicBaker
{
    // "Something Smells of Gingerbread": G sharp minor opening into B major, 68 bars at 136 beats a minute, exactly two
    // minutes. It sneaks in on its toes, leaning three-three-two. Behind the door someone is humming the story's own tune
    // (1-3-5, 5-6-5-3, 1-2-3-5-1), warmly, with moonbells above; then the whole bakery dances to the same three-three-two,
    // with Pip's theme in the middle. The last chord points back to the tiptoe.
    public static class BakerySong
    {
        private const double SharpAttackCeilingDbtp = -1.5;

        private const string Sneak = "sneak";
        private const string Sparks = "sparks";
        private const string Humming = "humming";
        private const string Dancers = "dancers";
        private const string PipsTheme = "pips-theme";
        private const string Singers = "singers";
        private const string Plucked = "plucked";
        private const string Stamps = "stamps";
        private const string Harp = "harp";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string DanceBass = "dance-bass";
        private const string SleighBells = "sleigh-bells";
        private const string Tambourine = "tambourine";
        private const string Snare = "snare";
        private const string Triangle = "triangle";

        private const string DanceOpeningChords = "B | E | F#7 | B | G#m | E | C#7 | F#7 | B | E | F#7 | G#m | E | Em6 | B/F# F#7 | ";
        private const string DanceChords = DanceOpeningChords + "B";
        private const string LastDanceChords = DanceOpeningChords + "B D#7";

        private const string DanceOpening =
            "D#6/4. B5/4. F#5/4 | G#5/8 B5/8 E6/8 B5/8 G#5/8 B5/8 E6/4 | C#6/4. A#5/4. F#5/4 | F#5/8 B5/8 D#6/8 B5/8 F#6/4 D#6/4 | " +
            "D#6/4. B5/4. G#5/4 | E6/8 D#6/8 E6/8 G#6/8 E6/4 B5/4 | F6/4. C#6/4. G#5/4 | A#5/8 C#6/8 E6/8 C#6/8 F#6/4 R/4 | " +
            "D#6/4. B5/4. F#5/4 | G#5/8 B5/8 E6/8 B5/8 G#5/8 B5/8 E6/4 | C#6/4. A#5/4. F#5/4 | G#5/8 B5/8 D#6/8 B5/8 G#6/4 D#6/4 | " +
            "E6/4. G#6/4. E6/4 | G6/4. E6/4. C#6/4 | D#6/8 F#6/8 D#6/8 B5/8 C#6/4 A#5/4 | ";

        private const string HummedTune =
            "B3/2 D#4/2 | F#4/1 | F#4/2 G#4/2 | F#4/2 D#4/2 | B3/2 C#4/2 | D#4/2 F#4/2 | B3/1 | R/1";

        private const string LeaningBeat = "X/8 R/4 X/8 R/4 X/8 R/8";
        private const string SleighTrot = "(X/8)x8";
        private const string SnareTurn = "X/4 X/8 X/8 X/8 X/16 X/16 X/4";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.March, new Dictionary<string, Voicing>
        {
            ["A"] = Voicing.Of("A2", "E3", "C#4 E4 A4"),
            ["Am6"] = Voicing.Of("A2", "E3", "C4 E4 F#4"),
            ["B"] = Voicing.Of("B2", "F#2", "B3 D#4 F#4"),
            ["B/F#"] = Voicing.Of("F#2", "B2", "B3 D#4 F#4"),
            ["Bsus"] = Voicing.Of("B2", "F#2", "B3 E4 F#4"),
            ["B7"] = Voicing.Of("B2", "F#2", "A3 B3 D#4"),
            ["C#m"] = Voicing.Of("C#3", "G#2", "C#4 E4 G#4"),
            ["C#7"] = Voicing.Of("C#3", "G#2", "B3 C#4 F4"),
            ["D#7"] = Voicing.Of("D#3", "A#2", "A#3 C#4 G4"),
            ["E"] = Voicing.Of("E3", "B2", "B3 E4 G#4"),
            ["E/B"] = Voicing.Of("B2", "E3", "B3 E4 G#4"),
            ["E/G#"] = Voicing.Of("G#2", "B2", "B3 E4 G#4"),
            ["E7/G#"] = Voicing.Of("G#2", "B2", "B3 D4 G#4"),
            ["Em6"] = Voicing.Of("E3", "B2", "B3 C#4 G4"),
            ["F#m"] = Voicing.Of("F#2", "C#3", "A3 C#4 F#4"),
            ["F#7"] = Voicing.Of("F#2", "C#3", "A#3 C#4 E4"),
            ["G#m"] = Voicing.Of("G#2", "D#3", "B3 D#4 G#4"),
        });

        public static Song Create() => new Song(
            "bakery",
            "Something Smells of Gingerbread",
            "G sharp minor into B major, Pip's theme in E major",
            136,
            Metre.March,
            HallPreset.Chamber,
            3412,
            Parts(),
            new[] { DownTheBackStairs(), OnTiptoe(), BrambleHums(), BakeryDance(), PipJoinsIn(), EveryoneDances() },
            PeakCeilingDbtp: SharpAttackCeilingDbtp);

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Sneak, VoiceRole.Lead,
                new LayerSpec("clarinet", -3, Articulation: Articulation.Detached),
                new LayerSpec("marimba", -6),
                new LayerSpec("pizzicato", -9, Octave: -1)),
            new VoicePart(Sparks, VoiceRole.Arpeggio,
                new LayerSpec("celesta", -6),
                new LayerSpec("glockenspiel", -11)),
            new VoicePart(Humming, VoiceRole.Lead,
                new LayerSpec("voices", 0),
                new LayerSpec("cellos", -8),
                new LayerSpec("celesta", -5, Octave: 1),
                new LayerSpec("glockenspiel", -9, Octave: 2)),
            new VoicePart(Dancers, VoiceRole.Lead,
                new LayerSpec("violins", 0),
                new LayerSpec("flute", -5),
                new LayerSpec("glockenspiel", -8),
                new LayerSpec("accordion", -9, Octave: -1)),
            new VoicePart(PipsTheme, VoiceRole.Lead,
                new LayerSpec("flute", -1),
                new LayerSpec("music-box", -4),
                new LayerSpec("violins", -6, Octave: -1)),
            new VoicePart(Singers, VoiceRole.Harmony,
                new LayerSpec("voices", -7),
                new LayerSpec("horns", -10)),
            new VoicePart(Plucked, VoiceRole.Harmony, new LayerSpec("pizzicato", -9)),
            new VoicePart(Stamps, VoiceRole.Harmony,
                new LayerSpec("accordion-chords", -10, Articulation: Articulation.Staccato),
                new LayerSpec("pizzicato", -9)),
            new VoicePart(Harp, VoiceRole.Arpeggio, new LayerSpec("harp", -8)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -13)),
            new VoicePart(Bass, VoiceRole.Bass, new LayerSpec("pizzicato-basses", -7)),
            new VoicePart(DanceBass, VoiceRole.Bass,
                new LayerSpec("pizzicato-basses", -4),
                new LayerSpec("tuba", -11, Articulation: Articulation.Staccato)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -12)),
            new VoicePart(Tambourine, VoiceRole.Percussion, new LayerSpec("tambourine", -15)),
            new VoicePart(Snare, VoiceRole.Percussion, new LayerSpec("snare", -18, Velocity: 0.7)),
            new VoicePart(Triangle, VoiceRole.Percussion, new LayerSpec("triangle", -20, Velocity: 0.7)),
        };

        private static Section DownTheBackStairs()
        {
            const string chords = "G#m | G#m | E | D#7";
            return new Section("Down the back stairs", chords, new Dictionary<string, string>
            {
                [Sparks] = "R/1 | R/2 D#6/8 R/8 B5/8 R/8 | R/4 E6/8 R/8 G#6/8 R/8 R/4 | G6/8 R/8 D#6/8 R/8 C#6/4 R/4",
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [Triangle] = "X/1 | (R/1)x3",
            });
        }

        private static Section OnTiptoe()
        {
            const string firstChords = "G#m | D#7 | G#m | E | C#m | G#m | D#7 | D#7";
            const string secondChords = "G#m | D#7 | G#m | E | C#m | F#7 | B | F#7";
            const string chords = firstChords + " | " + secondChords;
            const string opening =
                "G#4/8 R/8 R/8 B4/8 R/8 R/8 D#5/8 R/8 | C#5/8 R/8 R/8 A#4/8 R/8 R/8 G4/8 R/8 | " +
                "G#4/8 A#4/8 B4/8 R/8 D#5/8 R/8 G#5/8 R/8 | E5/4 R/8 B4/8 G#4/4 R/4 | ";
            return new Section("On tiptoe", chords, new Dictionary<string, string>
            {
                [Sneak] =
                    opening +
                    "C#5/8 R/8 R/8 E5/8 R/8 R/8 G#5/8 R/8 | D#5/8 R/8 R/8 B4/8 R/8 R/8 G#4/8 R/8 | " +
                    "G4/8 A#4/8 C#5/8 R/8 D#5/8 C#5/8 A#4/8 R/8 | D#5/4 R/4 G4/4 R/4 | " +
                    opening +
                    "E5/8 R/8 R/8 C#5/8 R/8 R/8 G#4/8 R/8 | A#4/8 C#5/8 E5/8 R/8 F#5/8 E5/8 C#5/8 R/8 | D#5/4. C#5/8 B4/4 R/4 | C#5/4 R/4 F#4/4 R/4",
                [Sparks] =
                    "(R/1)x3 | R/2 R/4 G#5/8 B5/8 | (R/1)x3 | R/4 A#5/8 C#6/8 R/4 G6/8 R/8 | " +
                    "(R/1)x3 | R/2 R/4 G#5/8 B5/8 | (R/1)x3 | R/4 A#5/8 C#6/8 R/4 E6/8 F#6/8",
                [Plucked] = $"(R/1)x4 {Accompaniment.Play("C#m | G#m | D#7 | D#7 | " + secondChords, AccompanimentPatterns.BackbeatChords)}",
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [Triangle] = "(R/1)x7 | X/1 | (R/1)x7 | X/1",
            });
        }

        private static Section BrambleHums()
        {
            const string chords = "B | B | B E | B | B F#7 | B | B | F#7";
            return new Section("Bramble hums", chords, new Dictionary<string, string>
            {
                [Humming] = HummedTune,
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.BrokenEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.RockingBass),
                [Snare] = $"(R/1)x7 {SnareTurn}",
            });
        }

        private static Section BakeryDance() => new Section("Bakery dance", DanceChords, new Dictionary<string, string>
        {
            [Dancers] = DanceOpening + "B5/4. F#5/8 B5/4 R/4",
            [Stamps] = Accompaniment.Play(DanceChords, AccompanimentPatterns.LeaningChords),
            [DanceBass] = Accompaniment.Play(DanceChords, AccompanimentPatterns.LeaningBass),
            [Tambourine] = $"({LeaningBeat})x16",
            [SleighBells] = $"(R/1)x8 ({SleighTrot})x8",
        });

        private static Section PipJoinsIn()
        {
            const string chords = "E | A E/G# | F#m Bsus>B | E B7 | E E7/G# | A Am6 | E/B B7 | E F#7";
            return new Section("Pip joins in", chords, new Dictionary<string, string>
            {
                [PipsTheme] =
                    "G#5/4. B5/8 F#6/4 E6/4 | C#6/2 B5/2 | A5/4. C#6/8 E6/4 D#6/4 | B5/2. R/4 | " +
                    "G#5/4. B5/8 F#6/4 E6/4 | C#6/2 E6/2 | G#6/4 F#6/4 C#6/4 D#6/4 | E6/2. R/4",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.BrokenEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Stamps] = Accompaniment.Play(chords, AccompanimentPatterns.LeaningChords),
                [DanceBass] = Accompaniment.Play(chords, AccompanimentPatterns.LeaningBass),
                [SleighBells] = "((X/4 X/8 X/8)x2)x8",
                [Snare] = $"(R/1)x7 {SnareTurn}",
            });
        }

        private static Section EveryoneDances() => new Section("Everyone dances", LastDanceChords, new Dictionary<string, string>
        {
            [Dancers] = DanceOpening + "B5/4. F#5/8 G5/4 R/4",
            [Singers] =
                "F#4/1 | G#4/1 | A#4/1 | B4/1 | B4/1 | B4/2 G#4/2 | B4/1 | A#4/1 | " +
                "F#4/1 | G#4/1 | A#4/1 | B4/1 | B4/1 | B4/2 C#5/2 | B4/2 A#4/2 | B4/2 A#4/2",
            [Sparks] =
                "(R/1)x3 | R/2 R/4 D#6/8 F#6/8 | (R/1)x3 | R/2 A#6/8 F#6/8 C#7/4 | " +
                "(R/1)x3 | R/2 R/4 B6/8 G#6/8 | (R/1)x4",
            [Stamps] = Accompaniment.Play(LastDanceChords, AccompanimentPatterns.LeaningChords),
            [Harp] = Accompaniment.Play(LastDanceChords, AccompanimentPatterns.BrokenEighths),
            [DanceBass] = Accompaniment.Play(LastDanceChords, AccompanimentPatterns.LeaningBass),
            [Tambourine] = $"({LeaningBeat})x16",
            [SleighBells] = $"({SleighTrot})x16",
        });
    }
}
