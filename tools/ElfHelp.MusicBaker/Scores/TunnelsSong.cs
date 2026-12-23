namespace ElfHelp.MusicBaker
{
    // "It Wasn't Us": B flat major, 56 bars at 112 beats a minute, exactly two minutes.
    // A bassoon tiptoes between rests while the xylophone giggles. In the middle the trolls are caught looking guilty in
    // G minor, then dance in E flat because they did nothing. The coda ends on the dominant for the loop.
    public static class TunnelsSong
    {
        // Xylophone attacks overshoot a little when they are encoded, so this tune is mastered with extra headroom.
        private const double SharpAttackCeilingDbtp = -1.5;

        private const string Bassoon = "bassoon";
        private const string Giggles = "giggles";
        private const string Shadow = "shadow";
        private const string Guilty = "guilty";
        private const string Dance = "dance";
        private const string Plucked = "plucked";
        private const string Strings = "strings";
        private const string Bass = "bass";
        private const string Knock = "knock";
        private const string SleighBells = "sleigh-bells";
        private const string Triangle = "triangle";

        private const string TiptoeChords =
            "Bb | Bb | Eb | Edim | Bb/F | G7 | C7 | F7 | Bb | Bb | Eb | Ebm6 | Bb/F | C7 F7 | Bb | Bb";

        private const string TiptoeTune =
            "F3/8 R/8 Bb3/8 R/8 A3/8 Bb3/8 D4/4 | F3/8 R/8 D4/8 R/8 C4/8 Bb3/8 F3/4 | " +
            "G3/8 R/8 Eb4/8 R/8 D4/8 Eb4/8 G4/4 | E3/8 R/8 Db4/8 R/8 Bb3/4 G3/4 | " +
            "F3/8 R/8 Bb3/8 D4/8 F4/4 R/4 | G4/8 F4/8 D4/8 B3/8 G3/4 R/4 | " +
            "C4/8 R/8 E4/8 R/8 G4/8 E4/8 Bb3/4 | A3/8 C4/8 Eb4/8 C4/8 F3/4 R/4 | " +
            "F3/8 R/8 Bb3/8 R/8 A3/8 Bb3/8 D4/4 | F3/8 R/8 D4/8 R/8 C4/8 Bb3/8 F3/4 | " +
            "G3/8 R/8 Eb4/8 R/8 D4/8 Eb4/8 G4/4 | Gb4/8 R/8 Eb4/8 R/8 C4/4 Bb3/4 | " +
            "F3/8 R/8 Bb3/8 D4/8 F4/8 D4/8 Bb3/4 | E4/8 C4/8 Bb3/8 G3/8 A3/8 C4/8 Eb4/4 | " +
            "D4/8 Bb3/8 F3/8 D3/8 Bb2/4 R/4 | R/4 Bb2/8 R/8 Bb3/4 R/4";

        private const string GigglesTune =
            "(R/1)x4 | R/2 R/4 F5/8 Bb5/8 | R/2 R/4 B5/8 D6/8 | R/1 | R/2 R/4 A5/8 C6/8 | " +
            "(R/1)x6 | R/2 R/4 F5/8 D5/8 | Bb5/8 R/8 R/4 R/4 Bb5/8 Bb5/8";

        private const string KnockKnock = "R/2 R/4 X/8 X/8";
        private const string SleighTap = "R/2 R/4 X/4";
        private const string SleighBackbeat = "(R/4 X/4)x2";
        private const string SleighTrot = "(X/4 X/8 X/8)x2";

        private static readonly Accompaniment Accompaniment = new Accompaniment(Metre.March, new Dictionary<string, Voicing>
        {
            ["Bb"] = Voicing.Of("Bb2", "F2", "D4 F4 Bb4"),
            ["Bb/D"] = Voicing.Of("D3", "F2", "D4 F4 Bb4"),
            ["Bb/F"] = Voicing.Of("F2", "Bb2", "D4 F4 Bb4"),
            ["Eb"] = Voicing.Of("Eb3", "Bb2", "Eb4 G4 Bb4"),
            ["Eb/G"] = Voicing.Of("G2", "Bb2", "Eb4 G4 Bb4"),
            ["Ebm6"] = Voicing.Of("Eb3", "Bb2", "Eb4 Gb4 C5"),
            ["Edim"] = Voicing.Of("E3", "Bb2", "E4 G4 Db5"),
            ["F7"] = Voicing.Of("F2", "C3", "Eb4 F4 A4"),
            ["Gm"] = Voicing.Of("G2", "D3", "D4 G4 Bb4"),
            ["G7"] = Voicing.Of("G2", "D3", "D4 F4 B4"),
            ["Ab"] = Voicing.Of("Ab2", "Eb3", "C4 Eb4 Ab4"),
            ["A7"] = Voicing.Of("A2", "E3", "C#4 E4 G4"),
            ["Cm"] = Voicing.Of("C3", "G2", "Eb4 G4 C5"),
            ["C7"] = Voicing.Of("C3", "G2", "E4 G4 Bb4"),
            ["D7"] = Voicing.Of("D3", "A2", "C4 F#4 A4"),
        });

        public static Song Create() => new Song(
            "tunnels",
            "It Wasn't Us",
            "B flat major",
            112,
            Metre.March,
            HallPreset.Chamber,
            3012,
            Parts(),
            new[] { RoundTheCorner(), Tiptoe(), CaughtInTheLamplight(), InnocentDance(), TiptoeTogether(), Coda() },
            PeakCeilingDbtp: SharpAttackCeilingDbtp);

        private static IReadOnlyList<VoicePart> Parts() => new[]
        {
            new VoicePart(Bassoon, VoiceRole.Lead,
                new LayerSpec("bassoon", 0, Articulation: Articulation.Detached),
                new LayerSpec("pizzicato", -6, Octave: 1)),
            new VoicePart(Giggles, VoiceRole.Arpeggio,
                new LayerSpec("xylophone", -3),
                new LayerSpec("glockenspiel", -8, Velocity: 0.7)),
            new VoicePart(Shadow, VoiceRole.Lead,
                new LayerSpec("xylophone", -2),
                new LayerSpec("glockenspiel", -11),
                new LayerSpec("clarinet", -9, Octave: -1, Articulation: Articulation.Detached)),
            new VoicePart(Guilty, VoiceRole.Lead,
                new LayerSpec("clarinet", -1, Articulation: Articulation.Detached),
                new LayerSpec("xylophone", -5, Octave: 1)),
            new VoicePart(Dance, VoiceRole.Lead,
                new LayerSpec("xylophone", -2),
                new LayerSpec("flute", -3),
                new LayerSpec("bassoon", -7, Octave: -2),
                new LayerSpec("glockenspiel", -7)),
            new VoicePart(Plucked, VoiceRole.Harmony, new LayerSpec("pizzicato", -7)),
            new VoicePart(Strings, VoiceRole.Pad, new LayerSpec("strings-pad", -15)),
            new VoicePart(Bass, VoiceRole.Bass, new LayerSpec("pizzicato-basses", -4)),
            new VoicePart(Knock, VoiceRole.Percussion, new LayerSpec("woodblock-low", -18)),
            new VoicePart(SleighBells, VoiceRole.Percussion, new LayerSpec("sleigh-bells", -15, Velocity: 0.7)),
            new VoicePart(Triangle, VoiceRole.Percussion, new LayerSpec("triangle", -20, Velocity: 0.7)),
        };

        private static Section RoundTheCorner()
        {
            const string chords = "Bb | Bb | Eb | F7";
            return new Section("Round the corner", chords, new Dictionary<string, string>
            {
                [Giggles] =
                    "R/1 | R/4 D5/8 R/8 F5/8 R/8 R/4 | R/4 G5/8 R/8 Bb5/8 R/8 R/4 | A5/8 R/8 C6/8 R/8 F5/4 R/4",
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [Knock] = $"R/1 | {KnockKnock} | R/1 | R/1",
            });
        }

        private static Section Tiptoe() => new Section("Tiptoe", TiptoeChords, new Dictionary<string, string>
        {
            [Bassoon] = TiptoeTune,
            [Giggles] = GigglesTune,
            [Plucked] = Accompaniment.Play(TiptoeChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(TiptoeChords, AccompanimentPatterns.MarchBass),
            [SleighBells] = $"({SleighTap})x16",
            [Triangle] = "(R/1)x7 | X/1 | (R/1)x7 | X/1",
        });

        private static Section CaughtInTheLamplight()
        {
            const string chords = "Gm | D7 | Gm | Eb | Cm | Gm | A7 | D7 F7";
            return new Section("Caught in the lamplight", chords, new Dictionary<string, string>
            {
                [Guilty] =
                    "G4/8 A4/8 Bb4/8 R/8 D5/4 R/4 | C5/8 Bb4/8 A4/8 R/8 F#4/4 R/4 | G4/8 Bb4/8 D5/8 R/8 G5/4 R/4 | G5/2. R/4 | " +
                    "Eb5/8 D5/8 C5/8 R/8 G4/4 R/4 | D5/8 C5/8 Bb4/8 R/8 G4/4 R/4 | C#5/8 E5/8 G5/8 E5/8 C#5/4 A4/4 | D5/4 F#5/4 F5/4 Eb5/4",
                [Plucked] = Accompaniment.Play(chords, AccompanimentPatterns.OffbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
                [Knock] = $"({KnockKnock})x3 R/1 ({KnockKnock})x2 (R/1)x2",
                [Triangle] = "(R/1)x3 | X/1 | (R/1)x4",
            });
        }

        private static Section InnocentDance()
        {
            const string chords = "Eb | Bb/D | Cm | Gm | Ab | Eb/G | C7 | F7";
            return new Section("Innocent dance", chords, new Dictionary<string, string>
            {
                [Dance] =
                    "G5/4 Eb5/8 G5/8 Bb5/4 G5/4 | F5/4 D5/8 F5/8 Bb5/2 | Eb5/4 C5/8 Eb5/8 G5/4 Eb5/4 | D5/2. R/4 | " +
                    "C5/4 Eb5/8 Ab5/8 C6/4 Ab5/4 | Bb5/4 G5/8 Eb5/8 G5/2 | E5/8 G5/8 C6/8 G5/8 Bb5/4 G5/4 | A5/4 F5/8 C5/8 F5/4 R/4",
                [Plucked] = Accompaniment.Play(chords, AccompanimentPatterns.OffbeatChords),
                [Strings] = Accompaniment.Play(chords, AccompanimentPatterns.HeldChord),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.WalkingBass),
                [SleighBells] = $"({SleighTrot})x8",
            });
        }

        private static Section TiptoeTogether() => new Section("Tiptoe together", TiptoeChords, new Dictionary<string, string>
        {
            [Bassoon] = TiptoeTune,
            [Shadow] = OctaveShift.Apply(TiptoeTune, 2),
            [Plucked] = Accompaniment.Play(TiptoeChords, AccompanimentPatterns.BackbeatChords),
            [Bass] = Accompaniment.Play(TiptoeChords, AccompanimentPatterns.WalkingBass),
            [Knock] = $"(R/1)x4 ({KnockKnock})x2 R/1 {KnockKnock} (R/1)x8",
            [SleighBells] = $"({SleighBackbeat})x16",
        });

        private static Section Coda()
        {
            const string chords = "Gm | C7 | F7 | F7";
            return new Section("Coda", chords, new Dictionary<string, string>
            {
                [Bassoon] =
                    "G3/8 R/8 Bb3/8 R/8 D4/4 R/4 | E4/8 R/8 C4/8 R/8 Bb3/4 R/4 | A3/8 C4/8 Eb4/8 A3/8 C4/4 R/4 | F3/4 R/4 F2/4 R/4",
                [Giggles] = "R/2 R/4 D6/8 Bb5/8 | R/2 R/4 E6/8 C6/8 | R/2 R/4 F5/8 A5/8 | R/4 A5/8 C6/8 R/4 F6/8 R/8",
                [Plucked] = Accompaniment.Play(chords, AccompanimentPatterns.BackbeatChords),
                [Bass] = Accompaniment.Play(chords, AccompanimentPatterns.MarchBass),
            });
        }
    }
}
