namespace ElfHelp.MusicBaker
{
    // "Dancing Under the Aurora": A flat major with a sidestep to E, broad six-eight, 72 bars at 72 pulses a minute (108
    // quarters), exactly two minutes. Harp cascades under a wide-leaping tune for strings and chimes. After the sidestep the
    // cellos and horn, low down, play Pip's theme in the lilt while the violins hang above. The coda ends on the dominant.
    public static class AuroraSong
    {
        private const string Violins = "violins";
        private const string Flute = "flute";
        private const string Descant = "descant";
        private const string LowSong = "low-song";
        private const string Horn = "horn";
        private const string Chimes = "chimes";
        private const string Toll = "toll";
        private const string Harp = "harp";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string BellTree = "bell-tree";
        private const string SleighBells = "sleigh-bells";

        private const string SkyChords =
            "Ab | Fm7 | Db | Eb7 | Ab | Cm | Db | Eb7 | Ab | Fm7 | Db | Dbm6 | Ab/Eb | Eb7 | Ab | Ab";

        private const string SkyTune =
            "Eb5/4. Ab5/4 Bb5/8 | C6/4. Ab5/4. | F5/4. Db6/4 C6/8 | Bb5/4. G5/4. | " +
            "Eb5/4. C6/4 Bb5/8 | G5/4. Eb5/4. | F5/4 Ab5/8 Db6/4 F6/8 | Eb6/4. Bb5/4. | " +
            "Eb5/4. Ab5/4 Bb5/8 | C6/4. Eb6/4 C6/8 | F6/4. Db6/4 Ab5/8 | E6/4. Db6/4. | " +
            "Eb6/4. C6/4 Ab5/8 | Bb5/4 C6/8 Db6/4 G5/8 | Ab5/2. | Ab5/4. R/4.";

        private const string SleighPulse = "(X/4 X/8)x2";
        private const string GlimmerEveryFourBars = "X/2. | (R/2.)x3";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.Jig, new Dictionary<string, Voicing>
        {
            ["Ab"] = Voicing.Of("Ab2", "Eb2", "C4 Eb4 Ab4"),
            ["Ab/C"] = Voicing.Of("C3", "Ab2", "C4 Eb4 Ab4"),
            ["Ab/Eb"] = Voicing.Of("Eb2", "Ab2", "C4 Eb4 Ab4"),
            ["A"] = Voicing.Of("A2", "E2", "C#4 E4 A4"),
            ["Bbm"] = Voicing.Of("Bb2", "F2", "Bb3 Db4 F4"),
            ["Bb7"] = Voicing.Of("Bb2", "F2", "Ab3 D4 F4"),
            ["B"] = Voicing.Of("B2", "F#2", "B3 D#4 F#4"),
            ["Cm"] = Voicing.Of("C3", "G2", "C4 Eb4 G4"),
            ["C#m"] = Voicing.Of("C#3", "G#2", "C#4 E4 G#4"),
            ["Db"] = Voicing.Of("Db3", "Ab2", "Db4 F4 Ab4"),
            ["Dbm6"] = Voicing.Of("Db3", "Ab2", "Db4 E4 Ab4"),
            ["Eb"] = Voicing.Of("Eb2", "Bb2", "Bb3 Eb4 G4"),
            ["Eb7"] = Voicing.Of("Eb2", "Bb2", "Bb3 Db4 G4"),
            ["Ebsus"] = Voicing.Of("Eb2", "Bb2", "Bb3 Eb4 Bb4"),
            ["E"] = Voicing.Of("E2", "B2", "B3 E4 G#4"),
            ["Fm7"] = Voicing.Of("F2", "C3", "C4 Eb4 Ab4"),
            ["F#m"] = Voicing.Of("F#2", "C#3", "C#4 F#4 A4"),
            ["Gm"] = Voicing.Of("G2", "D3", "Bb3 D4 G4"),
        });

        public static Song Create() => new Song(
            "aurora",
            "Dancing Under the Aurora",
            "A flat major, sidestep to E major",
            108,
            Metre.Jig,
            HallPreset.Concert,
            3212,
            Parts(),
            new[] { FirstGlimmer(), RibbonsOfLight(), GreenAndGold(), PipOnTheSummit(), LightsBuild(), WholeSkyDances(), Coda() });

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Violins, VoiceRole.Lead,
                new LayerSpec("violins", 0),
                new LayerSpec("celesta", -6),
                new LayerSpec("glockenspiel", -9, Octave: 1)),
            new VoicePart(Flute, VoiceRole.Lead,
                new LayerSpec("flute", -1),
                new LayerSpec("celesta", -5),
                new LayerSpec("glockenspiel", -11)),
            new VoicePart(Descant, VoiceRole.Harmony,
                new LayerSpec("violins", -7),
                new LayerSpec("glockenspiel", -12)),
            new VoicePart(LowSong, VoiceRole.Harmony,
                new LayerSpec("cellos", -3),
                new LayerSpec("horns", -7)),
            new VoicePart(Horn, VoiceRole.Harmony, new LayerSpec("horns", -8)),
            new VoicePart(Chimes, VoiceRole.Arpeggio,
                new LayerSpec("glockenspiel", -3),
                new LayerSpec("celesta", -5)),
            new VoicePart(Toll, VoiceRole.Harmony, new LayerSpec("chimes", -11)),
            new VoicePart(Harp, VoiceRole.Arpeggio,
                new LayerSpec("harp", -6),
                new LayerSpec("celesta", -15, Octave: 1)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -12)),
            new VoicePart(Bass, VoiceRole.Bass,
                new LayerSpec("cellos", -11),
                new LayerSpec("pizzicato-basses", -9)),
            new VoicePart(BellTree, VoiceRole.Percussion, new LayerSpec("bell-tree", -17, Velocity: 0.8)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -19, Velocity: 0.7)),
        };

        private static Section FirstGlimmer()
        {
            const string chords = "Ab | Db | Ab/C | Eb7";
            return new Section("First glimmer", chords, new Dictionary<string, string>
            {
                [Chimes] = "Eb6/4. Ab6/4. | F6/4. Ab6/4. | Eb6/4. C6/4. | Bb5/4 Db6/8 G6/4.",
                [Harp] = Accompaniment.Play(chords, JigPatterns.CascadingSixteenths),
                [Bass] = Accompaniment.Play(chords, JigPatterns.HeldBass),
                [BellTree] = GlimmerEveryFourBars,
            });
        }

        private static Section RibbonsOfLight() => new Section("Ribbons of light", SkyChords, new Dictionary<string, string>
        {
            [Violins] = SkyTune,
            [Harp] = Accompaniment.Play(SkyChords, JigPatterns.CascadingSixteenths),
            [Strings] = Accompaniment.Play(SkyChords, JigPatterns.HeldChord),
            [Bass] = Accompaniment.Play(SkyChords, JigPatterns.SkippingBass),
            [BellTree] = $"({GlimmerEveryFourBars})x4",
            [SleighBells] = $"(R/2.)x8 ({SleighPulse})x8",
        });

        private static Section GreenAndGold()
        {
            const string chords = "E | B | C#m | A | E | F#m B | C#m | Eb7 | Cm | Gm | Ab | Eb | Fm7 | Bb7 | Eb7 | Eb7";
            return new Section("Green and gold", chords, new Dictionary<string, string>
            {
                [Flute] =
                    "G#5/4. B5/4 E6/8 | D#6/4. F#5/4. | G#5/4. E6/4 C#6/8 | C#6/4. A5/4. | " +
                    "B5/4. E6/4 G#6/8 | F#6/4. D#6/4. | E6/4. G#5/4. | G5/4 Bb5/8 Db6/4. | " +
                    "C6/4. G5/4 Eb5/8 | D6/4. Bb5/4. | C6/4. Eb6/4 C6/8 | Bb5/4. G5/4. | " +
                    "Ab5/4 C6/8 Eb6/4. | D6/4. F6/4 D6/8 | Db6/4. Bb5/4 G5/8 | Eb5/4 G5/8 Bb5/4.",
                [Toll] = OctaveShift.Apply(Accompaniment.Play(chords, JigPatterns.HeldBass), 2),
                [Harp] = Accompaniment.Play(chords, JigPatterns.CascadingSixteenths),
                [Strings] = Accompaniment.Play(chords, JigPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, JigPatterns.HeldBass),
                [BellTree] = $"({GlimmerEveryFourBars})x4",
            });
        }

        private static Section PipOnTheSummit()
        {
            const string chords = "Ab | Db Ab/C | Bbm Ebsus | Ab | Ab | Db Dbm6 | Ab/Eb Eb7 | Ab";
            return new Section("Pip on the summit", chords, new Dictionary<string, string>
            {
                [LowSong] =
                    "C4/4 Eb4/8 Bb4/4 Ab4/8 | F4/4. Eb4/4. | Db4/4 F4/8 Ab4/4 G4/8 | Eb4/2. | " +
                    "C4/4 Eb4/8 Bb4/4 Ab4/8 | F4/4. Ab4/4. | C5/4 Bb4/8 F4/4 G4/8 | Ab4/2.",
                [Descant] =
                    "Eb6/2. | R/2. | R/4. Eb6/4. | C6/4 Eb6/8 Ab6/4. | Eb6/2. | R/4. E6/4. | R/4. Db6/4 Bb5/8 | C6/4 Eb6/8 Ab6/4.",
                [Harp] = Accompaniment.Play(chords, JigPatterns.RollingEighths),
                [Bass] = Accompaniment.Play(chords, JigPatterns.HeldBass),
                [SleighBells] = $"({SleighPulse})x8",
            });
        }

        private static Section LightsBuild()
        {
            const string chords = "Fm7 | Db | Ab/C | Eb7 | Fm7 | Db | Bb7 | Eb7";
            return new Section("The lights build", chords, new Dictionary<string, string>
            {
                [Violins] =
                    "C6/4. Ab5/4. | F6/4. Db6/4. | Eb6/4. C6/4. | Bb5/4 Db6/8 G6/4. | " +
                    "Ab6/4. Eb6/4. | F6/4 Db6/8 Ab5/4. | D6/4 F6/8 Ab6/4. | G6/4. Eb6/4.",
                [Harp] = Accompaniment.Play(chords, JigPatterns.CascadingSixteenths),
                [Strings] = Accompaniment.Play(chords, JigPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, JigPatterns.SkippingBass),
                [BellTree] = $"({GlimmerEveryFourBars})x2",
                [SleighBells] = $"({SleighPulse})x8",
            });
        }

        private static Section WholeSkyDances() => new Section("The whole sky dances", SkyChords, new Dictionary<string, string>
        {
            [Violins] = SkyTune,
            [Flute] = SkyTune,
            [Horn] =
                "C5/2. | Ab4/4. C5/4. | Ab4/2. | G4/4. Bb4/4. | C5/4. Eb5/4. | Eb5/4. G4/4. | Db5/2. | Bb4/4. Db5/4. | " +
                "C5/2. | Ab4/4. C5/4. | Db5/2. | E5/4. Db5/4. | C5/4. Eb5/4. | Db5/4. Bb4/4. | C5/2. | C5/4. R/4.",
            [Toll] = OctaveShift.Apply(Accompaniment.Play(SkyChords, JigPatterns.HeldBass), 2),
            [Harp] = Accompaniment.Play(SkyChords, JigPatterns.CascadingSixteenths),
            [Strings] = Accompaniment.Play(SkyChords, JigPatterns.HeldChord),
            [Bass] = Accompaniment.Play(SkyChords, JigPatterns.SkippingBass),
            [BellTree] = $"({GlimmerEveryFourBars})x4",
            [SleighBells] = $"({SleighPulse})x16",
        });

        private static Section Coda()
        {
            const string chords = "Db | Dbm6 | Ab/Eb | Eb7";
            return new Section("Coda", chords, new Dictionary<string, string>
            {
                [Violins] = "F6/4. Db6/4 Ab5/8 | E6/4. Db6/4. | C6/4. Eb6/4 C6/8 | Bb5/4. G5/4.",
                [Harp] = Accompaniment.Play(chords, JigPatterns.CascadingSixteenths),
                [Strings] = Accompaniment.Play(chords, JigPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, JigPatterns.HeldBass),
                [BellTree] = GlimmerEveryFourBars,
            });
        }
    }
}
