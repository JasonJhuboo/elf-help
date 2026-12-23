namespace ElfHelp.MusicBaker
{
    // "Round and Round the Snow Globe": a carousel waltz in C major, 120 quick bars at 180 beats a minute, exactly two
    // minutes. Fairground organ and music box swirl through sidestepping chords. When the snow settles the music box plays
    // the story's own tune once: 1-3-5, 5-6-5-3, 1-2-3-5-1. The last bar is the dominant, ready to go round again.
    public static class GlobeSong
    {
        private const string Organ = "organ";
        private const string MusicBox = "music-box";
        private const string StoryBox = "story-box";
        private const string Reply = "reply";
        private const string Swell = "swell";
        private const string OrganChords = "organ-chords";
        private const string Plucked = "plucked";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string SleighBells = "sleigh-bells";
        private const string Triangle = "triangle";

        private const string CarouselOpeningChords = "C | C | E7 | Am | F | C/G | D7 | G7 | C | C | E7 | Am | F | Fm6 | ";
        private const string CarouselChords = CarouselOpeningChords + "C/G C/G G7 | C";
        private const string LastCarouselChords = CarouselOpeningChords + "C/G C/G G7 | C C G7";

        private const string CarouselOpening =
            "G5/8 E5/8 G5/8 C6/8 E6/4 | E6/8 D6/8 C6/8 G5/8 E5/4 | G#5/8 E5/8 G#5/8 B5/8 E6/4 | C6/2 A5/4 | " +
            "A5/8 F5/8 A5/8 C6/8 F6/4 | E6/4 C6/4 G5/4 | F#5/8 A5/8 C6/8 A5/8 D6/4 | B5/2 R/4 | " +
            "G5/8 E5/8 G5/8 C6/8 E6/4 | E6/8 D6/8 C6/8 G5/8 E5/4 | G#5/8 E5/8 G#5/8 B5/8 E6/4 | C6/4 E6/4 A6/4 | " +
            "A6/4 F6/4 C6/4 | Ab5/8 C6/8 F6/8 D6/8 Ab5/4 | G5/4 E6/4 D6/4 | ";

        private const string CarouselTune = CarouselOpening + "C6/2 R/4";
        private const string LastCarouselTune = CarouselOpening + "C6/4 G5/4 B5/4";

        private const string StoryTune =
            "C5/2 E5/4 | G5/2. | G5/2 A5/4 | G5/2 E5/4 | C5/2 D5/4 | E5/2 G5/4 | C5/2. | R/2.";

        private const string SleighWaltz = "X/4 X/8 X/8 X/8 X/8";
        private const string SleighLilt = "R/4 X/4 X/4";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.Waltz, new Dictionary<string, Voicing>
        {
            ["C"] = Voicing.Of("C3", "G2", "C4 E4 G4"),
            ["C/G"] = Voicing.Of("G2", "C3", "C4 E4 G4"),
            ["C7"] = Voicing.Of("C3", "G2", "Bb3 E4 G4"),
            ["Dm"] = Voicing.Of("D3", "A2", "D4 F4 A4"),
            ["D7"] = Voicing.Of("D3", "A2", "C4 F#4 A4"),
            ["Em"] = Voicing.Of("E2", "B2", "B3 E4 G4"),
            ["E7"] = Voicing.Of("E2", "B2", "B3 D4 G#4"),
            ["F"] = Voicing.Of("F2", "C3", "C4 F4 A4"),
            ["F/C"] = Voicing.Of("C3", "F2", "C4 F4 A4"),
            ["F7"] = Voicing.Of("F2", "C3", "C4 Eb4 A4"),
            ["Fm6"] = Voicing.Of("F2", "C3", "D4 F4 Ab4"),
            ["F#dim"] = Voicing.Of("F#2", "C3", "C4 D#4 A4"),
            ["G"] = Voicing.Of("G2", "D3", "B3 D4 G4"),
            ["G7"] = Voicing.Of("G2", "D3", "B3 D4 F4"),
            ["Am"] = Voicing.Of("A2", "E2", "C4 E4 A4"),
            ["A7"] = Voicing.Of("A2", "E2", "C#4 E4 G4"),
            ["Bb"] = Voicing.Of("Bb2", "F2", "D4 F4 Bb4"),
            ["Bbm6"] = Voicing.Of("Bb2", "F2", "Db4 F4 G4"),
        });

        public static Song Create() => new Song(
            "globe",
            "Round and Round the Snow Globe",
            "C major",
            180,
            Metre.Waltz,
            HallPreset.Chamber,
            3112,
            Parts(),
            new[]
            {
                WindTheKey(), Carousel(), CarouselWithMusicBox(), Leaning(), SnowSettles(),
                PaintedHorses(), FallingFlakes(), LastTurn(),
            });

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Organ, VoiceRole.Lead,
                new LayerSpec("fair-organ", 0),
                new LayerSpec("piccolo", -9),
                new LayerSpec("glockenspiel", -9)),
            new VoicePart(MusicBox, VoiceRole.Lead,
                new LayerSpec("music-box", -1),
                new LayerSpec("glockenspiel", -9),
                new LayerSpec("celesta", -8)),
            new VoicePart(StoryBox, VoiceRole.Lead,
                new LayerSpec("music-box", 0),
                new LayerSpec("music-box", -6, Octave: 1)),
            new VoicePart(Reply, VoiceRole.Lead,
                new LayerSpec("fair-organ", -5),
                new LayerSpec("flute", -7)),
            new VoicePart(Swell, VoiceRole.Harmony, new LayerSpec("fair-organ", -9)),
            new VoicePart(OrganChords, VoiceRole.Harmony, new LayerSpec("fair-organ-chords", -11, Articulation: Articulation.Staccato)),
            new VoicePart(Plucked, VoiceRole.Harmony, new LayerSpec("pizzicato", -10)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -14)),
            new VoicePart(Bass, VoiceRole.Bass,
                new LayerSpec("pizzicato-basses", -6),
                new LayerSpec("tuba", -13, Articulation: Articulation.Staccato)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -17, Velocity: 0.8)),
            new VoicePart(Triangle, VoiceRole.Percussion, new LayerSpec("triangle", -18, Velocity: 0.8)),
        };

        private static Section WindTheKey()
        {
            const string chords = "C | C | F/C | F/C | C | Am | D7 | G7";
            return new Section("Wind the key", chords, new Dictionary<string, string>
            {
                [MusicBox] =
                    "C6/4 R/2 | E6/4 G5/4 R/4 | C6/4 A5/4 R/4 | F6/4 C6/4 A5/4 | " +
                    "G5/8 C6/8 E6/8 C6/8 G5/4 | A5/8 C6/8 E6/8 C6/8 A5/4 | F#5/8 A5/8 C6/8 D6/8 F#6/4 | G6/4 F6/4 D6/4",
                [OrganChords] = $"(R/2.)x4 {Accompaniment.Play("C | Am | D7 | G7", AccompanimentPatterns.WaltzChords)}",
                [Bass] = $"(R/2.)x2 {Accompaniment.Play("F/C | F/C | C | Am | D7 | G7", AccompanimentPatterns.WaltzBass)}",
                [Triangle] = "(X/2. | R/2.)x4",
            });
        }

        private static Section Carousel() => new Section("Carousel", CarouselChords, new Dictionary<string, string>
        {
            [Organ] = CarouselTune,
            [OrganChords] = Accompaniment.Play(CarouselChords, AccompanimentPatterns.WaltzChords),
            [Plucked] = Accompaniment.Play(CarouselChords, AccompanimentPatterns.WaltzChords),
            [Bass] = Accompaniment.Play(CarouselChords, AccompanimentPatterns.WaltzBass),
            [SleighBells] = $"({SleighLilt})x16",
        });

        private static Section CarouselWithMusicBox() => new Section("Carousel, music box leading", CarouselChords, new Dictionary<string, string>
        {
            [MusicBox] = CarouselTune,
            [Swell] =
                "E5/2. | G5/2. | G#5/2. | A5/2 E5/4 | F5/2. | G5/2. | F#5/2. | G5/2 F5/4 | " +
                "E5/2. | G5/2. | G#5/2. | A5/2. | C6/2. | Ab5/2. | G5/2 F5/4 | E5/2 R/4",
            [Plucked] = Accompaniment.Play(CarouselChords, AccompanimentPatterns.WaltzChords),
            [Bass] = Accompaniment.Play(CarouselChords, AccompanimentPatterns.WaltzBass),
            [Triangle] = "(X/2. | R/2.)x8",
        });

        private static Section Leaning()
        {
            const string chords = "Am | Am | E7 | E7 | Am | D7 | G | G7 | F | F#dim | C/G | A7 | D7 | D7 | G7 | G7";
            return new Section("Leaning on the turns", chords, new Dictionary<string, string>
            {
                [Organ] =
                    "A5/2 C6/4 | E6/2 C6/4 | B5/2 G#5/4 | E5/2 R/4 | C6/2 A5/4 | F#5/2 A5/4 | D6/2 B5/4 | G5/2 R/4 | " +
                    "F5/4 A5/4 C6/4 | F#5/4 A5/4 D#6/4 | E6/2 G5/4 | E5/4 G5/4 C#6/4 | " +
                    "D6/2 A5/4 | F#5/4 A5/4 C6/4 | B5/8 D6/8 F6/8 D6/8 B5/4 | G5/2 R/4",
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [OrganChords] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzBass),
                [SleighBells] = $"({SleighLilt})x16",
            });
        }

        private static Section SnowSettles()
        {
            const string storyChords = "C | C | C C F | C | C C G | C | C | C";
            const string replyChords = "Am | F | Dm | G7 | Em | Am | D7 | G7";
            const string chords = storyChords + " | " + replyChords;
            return new Section("Snow settles", chords, new Dictionary<string, string>
            {
                [StoryBox] = $"{StoryTune} | (R/2.)x8",
                [Reply] =
                    "(R/2.)x8 | E6/2 C6/4 | A5/2 C6/4 | F6/2 D6/4 | B5/2. | G5/2 B5/4 | E6/2 C6/4 | D6/4 C6/4 A5/4 | B5/2 R/4",
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Plucked] = $"(R/2.)x8 {Accompaniment.Play(replyChords, AccompanimentPatterns.WaltzChords)}",
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzBass),
                [Triangle] = "(R/2.)x7 | X/2. | (R/2.)x8",
            });
        }

        private static Section PaintedHorses()
        {
            const string chords = "F | F | C7 | C7 | C7 | C7 | F | F7 | Bb | Bbm6 | F/C | D7 | Dm | Fm6 | G7 | G7";
            return new Section("Painted horses", chords, new Dictionary<string, string>
            {
                [Organ] =
                    "F5/8 G5/8 A5/8 C6/8 F6/4 | C6/2 A5/4 | E5/8 G5/8 Bb5/8 C6/8 E6/4 | Bb5/2 G5/4 | " +
                    "G5/8 Bb5/8 C6/8 E6/8 G6/4 | E6/4 C6/4 Bb5/4 | A5/4 C6/4 F6/4 | Eb6/2 C6/4 | " +
                    "D6/4 F6/4 Bb5/4 | Db6/4 F6/4 Bb5/4 | C6/4 A5/4 F5/4 | F#5/4 A5/4 C6/4 | " +
                    "D6/4 A5/4 F5/4 | Ab5/4 C6/4 D6/4 | B5/8 D6/8 F6/8 D6/8 B5/8 D6/8 | G5/2 R/4",
                [OrganChords] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzChords),
                [Plucked] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzBass),
                [SleighBells] = $"({SleighWaltz})x16",
            });
        }

        private static Section FallingFlakes()
        {
            const string chords = "Am | Em | F | C | Dm | Am | D7 | G7 | F | E7 | Am | Fm6 | C/G | G7 | C | G7";
            return new Section("Falling flakes", chords, new Dictionary<string, string>
            {
                [MusicBox] =
                    "C6/8 E6/8 C6/8 A5/8 E5/4 | B5/8 E6/8 B5/8 G5/8 E5/4 | A5/8 C6/8 A5/8 F5/8 C5/4 | G5/4 E5/4 C5/4 | " +
                    "F5/8 A5/8 D6/8 A5/8 F5/4 | E5/8 A5/8 C6/8 A5/8 E5/4 | D5/8 F#5/8 A5/8 C6/8 F#6/4 | G6/2 R/4 | " +
                    "F6/8 C6/8 A5/8 C6/8 F6/4 | E6/8 B5/8 G#5/8 B5/8 E6/4 | E6/4 C6/4 A5/4 | D6/4 C6/4 Ab5/4 | " +
                    "G5/8 C6/8 E6/8 C6/8 G5/4 | F5/8 B5/8 D6/8 B5/8 G5/4 | C6/4 E6/4 G5/4 | B5/2 R/4",
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Plucked] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WaltzBass),
                [SleighBells] = $"({SleighLilt})x16",
                [Triangle] = "(X/2. | R/2.)x8",
            });
        }

        private static Section LastTurn() => new Section("Last turn", LastCarouselChords, new Dictionary<string, string>
        {
            [Organ] = LastCarouselTune,
            [MusicBox] = LastCarouselTune,
            [OrganChords] = Accompaniment.Play(LastCarouselChords, AccompanimentPatterns.WaltzChords),
            [Plucked] = Accompaniment.Play(LastCarouselChords, AccompanimentPatterns.WaltzChords),
            [Strings] = Accompaniment.Play(LastCarouselChords, AccompanimentPatterns.HeldChord),
            [Bass] = Accompaniment.Play(LastCarouselChords, AccompanimentPatterns.WaltzBass),
            [SleighBells] = $"({SleighWaltz})x16",
        });
    }
}
