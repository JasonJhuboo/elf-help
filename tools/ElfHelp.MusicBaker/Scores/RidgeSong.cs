namespace ElfHelp.MusicBaker
{
    // "Over the Ridge by Starlight": E flat major with a gentle middle in A flat, two-four, 152 bars at 152 beats a minute,
    // exactly two minutes. Horns and strings gallop over sleigh bells. In the middle a hesitant oboe is the young reindeer;
    // when it comes back, the horn underneath steadies it with Pip's theme. The coda ends on the dominant for the loop.
    public static class RidgeSong
    {
        private const string Horns = "horns";
        private const string HornLine = "horn-line";
        private const string Riders = "riders";
        private const string Calf = "young-reindeer";
        private const string SteadyHorn = "steady-horn";
        private const string Stars = "stars";
        private const string Gallop = "gallop";
        private const string Harp = "harp";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string GentleBass = "gentle-bass";
        private const string Timpani = "timpani";
        private const string SleighBells = "sleigh-bells";
        private const string GentleSleigh = "gentle-sleigh";
        private const string Snare = "snare";

        private const string RidgeChords =
            "Eb | Eb | Ab | Eb | Cm | F7 | Bb7 | Bb7 | Eb | Eb/G | Ab | Abm6 | Eb/Bb | Bb7 | Eb | Eb";

        private const string HornTune =
            "Eb5/4. Bb4/8 | G4/8 Bb4/8 Eb5/4 | F5/8 Eb5/8 C5/4 | Bb4/2 | C5/4. G4/8 | A4/8 C5/8 Eb5/4 | D5/8 C5/8 Bb4/8 Ab4/8 | F4/4 R/4 | " +
            "Eb5/4. Bb4/8 | G4/8 Bb4/8 Eb5/4 | F5/8 Eb5/8 C5/8 Eb5/8 | F5/4 B4/4 | Eb5/4 Bb4/8 G4/8 | Ab4/8 Bb4/8 D5/8 F5/8 | Eb5/4. Bb4/8 | Eb5/4 R/4";

        private const string RidersTune =
            "Eb6/8 D6/8 Eb6/8 Bb5/8 | G5/8 Bb5/8 Eb6/4 | F6/8 Eb6/8 C6/8 Ab5/8 | Bb5/2 | " +
            "C6/8 B5/8 C6/8 G5/8 | A5/8 C6/8 Eb6/4 | D6/8 C6/8 Bb5/8 Ab5/8 | F5/4 R/4 | " +
            "Eb6/8 D6/8 Eb6/8 Bb5/8 | G5/8 Bb5/8 Eb6/4 | F6/8 Eb6/8 C6/8 Eb6/8 | F6/4 B5/4 | " +
            "Eb6/8 D6/8 Eb6/8 G6/8 | F6/8 D6/8 Bb5/8 D6/8 | Eb6/4. Bb5/8 | Eb6/4 R/4";

        private const string PipsThemeForHorn =
            "C4/4. Eb4/8 | Bb4/4 Ab4/4 | F4/2 | Eb4/2 | Db4/4. F4/8 | Ab4/4 G4/4 | Eb4/2 | Eb4/4 R/4 | " +
            "C4/4. Eb4/8 | Bb4/4 Ab4/4 | F4/2 | Ab4/2 | C5/4 Bb4/4 | F4/4 G4/4 | Ab4/2 | Ab4/4 R/4";

        private const string SleighGallop = "(X/8 X/16 X/16)x2";
        private const string SleighTrot = "(X/8)x4";
        private const string SleighWalk = "X/4 R/4";
        private const string SnareGallop = "R/4 X/8 X/16 X/16";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.Gallop, new Dictionary<string, Voicing>
        {
            ["Eb"] = Voicing.Of("Eb2", "Bb2", "Bb3 Eb4 G4"),
            ["Eb/G"] = Voicing.Of("G2", "Bb2", "Bb3 Eb4 G4"),
            ["Eb/Bb"] = Voicing.Of("Bb2", "Eb2", "Bb3 Eb4 G4"),
            ["Eb7"] = Voicing.Of("Eb2", "Bb2", "Bb3 Db4 G4"),
            ["Eb7/G"] = Voicing.Of("G2", "Bb2", "Bb3 Db4 G4"),
            ["Ebsus"] = Voicing.Of("Eb2", "Bb2", "Bb3 Eb4 Ab4"),
            ["Ab"] = Voicing.Of("Ab2", "Eb2", "C4 Eb4 Ab4"),
            ["Ab/C"] = Voicing.Of("C3", "Ab2", "C4 Eb4 Ab4"),
            ["Ab/Eb"] = Voicing.Of("Eb2", "Ab2", "C4 Eb4 Ab4"),
            ["Ab7/C"] = Voicing.Of("C3", "Ab2", "C4 Eb4 Gb4"),
            ["Abm6"] = Voicing.Of("Ab2", "Eb2", "B3 Eb4 F4"),
            ["Bb7"] = Voicing.Of("Bb2", "F2", "Ab3 D4 F4"),
            ["Bbm"] = Voicing.Of("Bb2", "F2", "Bb3 Db4 F4"),
            ["C7"] = Voicing.Of("C3", "G2", "Bb3 C4 E4"),
            ["Cm"] = Voicing.Of("C3", "G2", "C4 Eb4 G4"),
            ["Db"] = Voicing.Of("Db3", "Ab2", "Db4 F4 Ab4"),
            ["Dbm6"] = Voicing.Of("Db3", "Ab2", "Db4 E4 Ab4"),
            ["D7"] = Voicing.Of("D3", "A2", "C4 D4 F#4"),
            ["Fm"] = Voicing.Of("F2", "C3", "C4 F4 Ab4"),
            ["Fm7"] = Voicing.Of("F2", "C3", "C4 Eb4 Ab4"),
            ["F7"] = Voicing.Of("F2", "C3", "C4 Eb4 A4"),
            ["Gm"] = Voicing.Of("G2", "D3", "Bb3 D4 G4"),
            ["G7"] = Voicing.Of("G2", "D3", "B3 D4 F4"),
        });

        public static Song Create() => new Song(
            "ridge",
            "Over the Ridge by Starlight",
            "E flat major, middle section in A flat major",
            152,
            Metre.Gallop,
            HallPreset.Concert,
            2912,
            Parts(),
            new[]
            {
                HarnessUp(), HornsRide(), StringsRide(), DarkWood(), HornsRideAgain(),
                YoungReindeer(), SteadiedByTheHorn(), Gathering(), EveryoneRides(), Downhill(), Coda(),
            });

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Horns, VoiceRole.Lead,
                new LayerSpec("horns", 0),
                new LayerSpec("trumpets", -10)),
            new VoicePart(HornLine, VoiceRole.Harmony, new LayerSpec("horns", -6)),
            new VoicePart(Riders, VoiceRole.Lead,
                new LayerSpec("violins", -1),
                new LayerSpec("horns", -8, Octave: -1),
                new LayerSpec("piccolo", -13)),
            new VoicePart(Calf, VoiceRole.Lead, new LayerSpec("oboe", -3)),
            new VoicePart(SteadyHorn, VoiceRole.Harmony,
                new LayerSpec("horns", -5),
                new LayerSpec("cellos", -12)),
            new VoicePart(Stars, VoiceRole.Arpeggio,
                new LayerSpec("glockenspiel", -7),
                new LayerSpec("celesta", -10)),
            new VoicePart(Gallop, VoiceRole.Harmony,
                new LayerSpec("galloping-strings", -9, Articulation: Articulation.Detached),
                new LayerSpec("pizzicato", -13)),
            new VoicePart(Harp, VoiceRole.Arpeggio, new LayerSpec("harp", -9)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -14)),
            new VoicePart(Bass, VoiceRole.Bass,
                new LayerSpec("cellos", -8, Articulation: Articulation.Detached),
                new LayerSpec("pizzicato-basses", -8)),
            new VoicePart(GentleBass, VoiceRole.Bass, new LayerSpec("cellos", -13)),
            new VoicePart(Timpani, VoiceRole.Bass, new LayerSpec("timpani", -12)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -10)),
            new VoicePart(GentleSleigh, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -23, Velocity: 0.7)),
            new VoicePart(Snare, VoiceRole.Percussion, new LayerSpec("snare", -18, Velocity: 0.7)),
        };

        private static Section HarnessUp()
        {
            const string chords = "Eb | Eb | Ab | Ab | Eb | Cm | F7 | Bb7";
            return new Section("Harness up", chords, new Dictionary<string, string>
            {
                [Horns] = "R/2 | R/2 | Eb5/4. C5/8 | Ab4/8 C5/8 Eb5/4 | R/2 | R/2 | C5/8 A4/8 C5/8 Eb5/8 | D5/4 R/4",
                [Gallop] = "(R/2)x4 " + Accompaniment.Play("Eb | Cm | F7 | Bb7", AccompanimentPatterns.GallopingChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingBass),
                [SleighBells] = $"({SleighTrot})x8",
            });
        }

        private static Section HornsRide() => new Section("Horns ride", RidgeChords, new Dictionary<string, string>
        {
            [Horns] = HornTune,
            [Gallop] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingChords),
            [Bass] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingBass),
            [SleighBells] = $"({SleighTrot})x16",
        });

        private static Section StringsRide() => new Section("Strings ride", RidgeChords, new Dictionary<string, string>
        {
            [Riders] = RidersTune,
            [HornLine] =
                "G4/2 | Bb4/2 | C5/2 | Bb4/4 G4/4 | G4/2 | A4/2 | Bb4/2 | Ab4/2 | " +
                "G4/2 | Bb4/2 | C5/2 | B4/2 | Bb4/2 | Ab4/2 | G4/2 | G4/4 R/4",
            [Gallop] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingChords),
            [Bass] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingBass),
            [Timpani] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.MarchBass),
            [SleighBells] = $"({SleighGallop})x16",
        });

        private static Section DarkWood()
        {
            const string chords = "Cm | G7 | Cm | Ab | Fm | Cm | D7 | G7 | Ab | Bb7 | Gm | Cm | Fm7 | F7 | Bb7 | Bb7";
            return new Section("Dark wood", chords, new Dictionary<string, string>
            {
                [Riders] =
                    "G5/4. Eb5/8 | D5/8 F5/8 B5/4 | C6/4. G5/8 | Ab5/4 C6/4 | Ab5/8 G5/8 F5/8 Ab5/8 | G5/4 Eb5/4 | F#5/8 A5/8 C6/8 A5/8 | B5/4 G5/4 | " +
                    "C6/4. Ab5/8 | Bb5/8 Ab5/8 F5/8 D5/8 | Bb5/4. G5/8 | Eb6/4 C6/4 | Ab5/8 C6/8 Eb6/8 C6/8 | A5/4 C6/4 | Bb5/8 C6/8 D6/8 F6/8 | Bb5/4 R/4",
                [Gallop] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingBass),
                [Timpani] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [SleighBells] = $"({SleighTrot})x16",
                [Snare] = $"({SnareGallop})x16",
            });
        }

        private static Section HornsRideAgain() => new Section("Horns ride again", RidgeChords, new Dictionary<string, string>
        {
            [Horns] = HornTune,
            [Stars] =
                "R/2 | R/2 | R/2 | R/8 Eb6/8 G6/8 Bb6/8 | R/2 | R/2 | R/2 | R/8 D6/8 F6/8 Ab6/8 | " +
                "R/2 | R/2 | R/2 | R/2 | R/2 | R/2 | R/2 | R/8 G6/8 Bb6/8 Eb7/8",
            [Gallop] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingChords),
            [Bass] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingBass),
            [Timpani] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.MarchBass),
            [SleighBells] = $"({SleighGallop})x16",
        });

        private static Section YoungReindeer()
        {
            const string chords = "Ab | Eb7/G | Fm | Cm | Db | Ab/C | Bb7 | Eb7 | Ab | Eb7/G | Fm | Cm | Db | Dbm6 | Ab/Eb | Eb7";
            return new Section("Young reindeer", chords, new Dictionary<string, string>
            {
                [Calf] =
                    "C5/8 R/8 Eb5/4 | Db5/8 R/8 Bb4/4 | Ab4/8 C5/8 F5/4 | Eb5/4 R/4 | F5/8 R/8 Ab5/4 | Eb5/8 R/8 C5/4 | D5/8 F5/8 Ab5/4 | G5/4 R/4 | " +
                    "C5/8 Eb5/8 Ab5/4 | G5/4 Eb5/8 Db5/8 | C5/8 F5/8 Ab5/4 | G5/4 Eb5/4 | F5/4 Ab5/8 F5/8 | E5/4 Db5/4 | Eb5/4 C5/8 Eb5/8 | Bb4/4 Db5/4",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.BrokenEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [GentleBass] = Accompaniment.Play(chords, AccompanimentPatterns.HeldBass),
                [GentleSleigh] = $"({SleighWalk})x16",
            });
        }

        private static Section SteadiedByTheHorn()
        {
            const string chords = "Ab | Ab | Db | Ab/C | Bbm | Ebsus Eb7 | Ab | Eb7 | Ab | Ab7/C | Db | Dbm6 | Ab/Eb | Eb7 | Ab | Ab";
            return new Section("Steadied by the horn", chords, new Dictionary<string, string>
            {
                [SteadyHorn] = PipsThemeForHorn,
                [Calf] =
                    "Ab5/2 | R/2 | R/4 Ab5/8 F5/8 | Eb5/2 | R/2 | R/4 Bb5/8 G5/8 | Ab5/8 C6/8 Ab5/4 | G5/8 Bb5/8 Db6/4 | " +
                    "C6/2 | R/2 | R/4 Ab5/8 F5/8 | E5/2 | Eb5/4 Ab5/4 | G5/4 Bb5/4 | C6/4 Ab5/4 | C6/4 R/4",
                [Harp] = Accompaniment.Play(chords, AccompanimentPatterns.BrokenEighths),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [GentleBass] = Accompaniment.Play(chords, AccompanimentPatterns.HeldBass),
                [GentleSleigh] = $"({SleighWalk})x16",
            });
        }

        private static Section Gathering()
        {
            const string chords = "Fm7 | Fm7 | Bb7 | Bb7 | Gm | Cm | F7 | Bb7";
            return new Section("Gathering", chords, new Dictionary<string, string>
            {
                [Riders] =
                    "Ab4/8 C5/8 Eb5/4 | F5/8 Eb5/8 C5/8 Ab4/8 | Bb4/8 D5/8 F5/4 | Ab5/8 F5/8 D5/8 Bb4/8 | " +
                    "G5/8 D5/8 G5/8 Bb5/8 | C6/8 G5/8 C6/8 Eb6/8 | Eb6/8 C6/8 A5/8 C6/8 | D6/8 F6/8 Bb5/4",
                [Gallop] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingBass),
                [Timpani] = "(R/2)x4 " + Accompaniment.Play("Gm | Cm | F7 | Bb7", AccompanimentPatterns.MarchBass),
                [SleighBells] = $"({SleighTrot})x8",
                [Snare] = $"(R/2)x4 ({SnareGallop})x4",
            });
        }

        private static Section EveryoneRides() => new Section("Everyone rides", RidgeChords, new Dictionary<string, string>
        {
            [Horns] = HornTune,
            [Riders] = RidersTune,
            [Gallop] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingChords),
            [Bass] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.GallopingBass),
            [Timpani] = Accompaniment.Play(RidgeChords, AccompanimentPatterns.MarchBass),
            [SleighBells] = $"({SleighGallop})x16",
            [Snare] = $"({SnareGallop})x16",
        });

        private static Section Downhill()
        {
            const string chords = "Ab | Bb7 | Gm | Cm | Fm7 | Bb7 | Eb | Eb7 | Ab | Abm6 | Eb/G | C7 | F7 | Bb7 | Eb | Eb";
            const string tune =
                "C6/8 Eb6/8 C6/8 Ab5/8 | D6/8 F6/8 D6/8 Bb5/8 | Bb5/8 D6/8 G6/4 | Eb6/4 C6/4 | Ab5/8 C6/8 Eb6/8 C6/8 | D6/4 Ab5/4 | G5/8 Bb5/8 Eb6/8 G6/8 | Db6/4 Bb5/4 | " +
                "C6/8 Eb6/8 C6/8 Ab5/8 | B5/8 Eb6/8 F6/8 Eb6/8 | G6/4 Eb6/8 Bb5/8 | C6/8 E6/8 G6/8 E6/8 | F6/4 C6/8 A5/8 | Bb5/8 D6/8 F6/8 Ab6/8 | G6/4 Eb6/8 Bb5/8 | Eb6/4 R/4";
            return new Section("Downhill", chords, new Dictionary<string, string>
            {
                [Riders] = tune,
                [Stars] = tune,
                [HornLine] =
                    "C5/2 | Bb4/2 | Bb4/2 | C5/2 | Ab4/2 | Ab4/2 | G4/2 | Bb4/2 | C5/2 | B4/2 | Bb4/2 | C5/2 | A4/2 | Ab4/2 | G4/2 | G4/4 R/4",
                [Gallop] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingBass),
                [Timpani] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [SleighBells] = $"({SleighGallop})x16",
            });
        }

        private static Section Coda()
        {
            const string chords = "Cm | Cm | Ab | Abm6 | Eb/Bb | F7 | Bb7 | Bb7";
            return new Section("Coda", chords, new Dictionary<string, string>
            {
                [Horns] =
                    "Eb5/4. C5/8 | G4/8 C5/8 Eb5/4 | Eb5/8 C5/8 Ab4/4 | B4/4 Eb5/4 | " +
                    "Bb4/8 Eb5/8 Bb4/8 G4/8 | A4/4 C5/4 | D5/8 Bb4/8 D5/8 F5/8 | Bb4/4 R/4",
                [Gallop] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.GallopingBass),
                [SleighBells] = $"({SleighTrot})x8",
            });
        }
    }
}
