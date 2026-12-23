namespace ElfHelp.MusicBaker
{
    // Turns the written score into performed layers. The first layer of a part plays every written note; the others play the
    // same notes, moved by whole octaves, and leave out any that fall outside their instrument.
    public static class Arranger
    {
        // Loosened timing can start a note just before the loop does; the renderer starts this early.
        public const double PreRollSeconds = 0.25;

        private const double ExpressionStepSeconds = 0.04;
        private const double ShortestSwellSeconds = 0.6;
        private const double RestrikeGapSeconds = 0.004;
        private const double VelocityLooseness = 4;
        private const int VolumeControl = 7;
        private const int PanControl = 10;
        private const int ExpressionControl = 11;

        public static IReadOnlyList<PerformanceLayer> Arrange(ScoreTrack score)
        {
            Dynamics dynamics = new Dynamics(score.Song.Metre);
            List<PerformanceLayer> layers = new List<PerformanceLayer>();
            foreach (ScoreVoice voice in score.Voices)
            {
                for (int index = 0; index < voice.Part.Layers.Length; index++)
                {
                    Random random = new Random(unchecked(score.Song.Seed * 7919 + layers.Count * 131));
                    layers.Add(Perform(score, voice, voice.Part.Layers[index], index == 0, dynamics, random));
                }
            }

            return layers;
        }

        private static PerformanceLayer Perform(ScoreTrack score, ScoreVoice voice, LayerSpec spec, bool isPrimary, Dynamics dynamics, Random random)
        {
            Instrument instrument = InstrumentCatalog.Get(spec.Instrument);
            Swing swing = new Swing(score.Song.SwingRatio);
            string name = $"{voice.Part.Name}: {instrument.Name}{(spec.Octave == 0 ? string.Empty : $" {spec.Octave:+0;-0} octave")}";
            List<PlayedNote> played = new List<PlayedNote>();
            foreach (IGrouping<double, ScoreNote> chord in voice.Notes.GroupBy(note => note.StartBeat))
            {
                double offset = Jitter(random, PerformanceStyle.TimingSpreadMilliseconds(voice.Part.Role) / 1000);
                foreach (ScoreNote note in chord)
                {
                    int key = instrument.KitKey ?? note.Key + 12 * spec.Octave;
                    if (instrument.InRange(key))
                    {
                        played.Add(Play(note, swing.Apply(note), key, offset, score.SecondsPerBeat, voice.Part.Role, spec, instrument, dynamics, random));
                    }
                    else if (isPrimary)
                    {
                        throw new InvalidOperationException($"{score.Id}: key {key} on beat {note.StartBeat} is outside the range of {name}.");
                    }
                }
            }

            return new PerformanceLayer(name, instrument, spec.LevelDb, played.Count, Events(ReleaseBeforeRestrike(played), instrument, dynamics));
        }

        private static PlayedNote Play(ScoreNote written, ScoreNote timed, int key, double offset, double secondsPerBeat, VoiceRole role, LayerSpec spec, Instrument instrument, Dynamics dynamics, Random random)
        {
            double seconds = timed.Beats * secondsPerBeat;
            Articulation articulation = PerformanceStyle.Resolve(spec.Articulation, instrument, role, seconds);
            double start = timed.StartBeat * secondsPerBeat + offset;
            double end = start + PerformanceStyle.HeldSeconds(articulation, instrument, seconds);
            int velocity = dynamics.Velocity(PerformanceStyle.Velocity(role) * spec.Velocity, written.StartBeat, Jitter(random, VelocityLooseness));
            return new PlayedNote(key, start, end, velocity, written.StartBeat);
        }

        // A key still ringing when it is struck again must be let go first, or its release would cut the new note.
        private static IReadOnlyList<PlayedNote> ReleaseBeforeRestrike(List<PlayedNote> played)
        {
            List<PlayedNote> released = new List<PlayedNote>();
            foreach (IGrouping<int, PlayedNote> key in played.GroupBy(note => note.Key))
            {
                List<PlayedNote> strikes = key.OrderBy(note => note.Start).ToList();
                for (int index = 0; index < strikes.Count; index++)
                {
                    double limit = index + 1 < strikes.Count ? strikes[index + 1].Start - RestrikeGapSeconds : double.MaxValue;
                    released.Add(strikes[index] with { End = Math.Min(strikes[index].End, limit) });
                }
            }

            return released;
        }

        private static IReadOnlyList<PerformanceEvent> Events(IReadOnlyList<PlayedNote> notes, Instrument instrument, Dynamics dynamics)
        {
            List<PerformanceEvent> events = InitialControls(instrument.Pan);
            foreach (PlayedNote note in notes)
            {
                events.Add(new PerformanceEvent(note.Start, PerformanceEventKind.NoteOn, note.Key, note.Velocity));
                events.Add(new PerformanceEvent(note.End, PerformanceEventKind.NoteOff, note.Key, 0));
            }

            if (instrument.Sustains)
            {
                events.AddRange(notes.GroupBy(note => note.Beat).SelectMany(chord => Expression(chord.First(), dynamics)));
            }

            return events.OrderBy(item => item.Seconds).ThenBy(item => OrderAtSameMoment(item.Kind)).ToList();
        }

        private static IEnumerable<PerformanceEvent> Expression(PlayedNote note, Dynamics dynamics)
        {
            double phrase = dynamics.PhraseExpression(note.Beat);
            double length = note.End - note.Start;
            if (length < ShortestSwellSeconds)
            {
                yield return ExpressionEvent(note.Start, phrase);
                yield break;
            }

            for (double elapsed = 0; elapsed < length; elapsed += ExpressionStepSeconds)
            {
                yield return ExpressionEvent(note.Start + elapsed, phrase + Dynamics.SwellExpression(elapsed / length));
            }
        }

        private static PerformanceEvent ExpressionEvent(double seconds, double level) =>
            new PerformanceEvent(seconds - 0.001, PerformanceEventKind.Control, ExpressionControl, Math.Clamp((int)Math.Round(level), 40, 127));

        private static List<PerformanceEvent> InitialControls(double pan) => new List<PerformanceEvent>
        {
            new PerformanceEvent(-PreRollSeconds, PerformanceEventKind.Control, VolumeControl, 100),
            new PerformanceEvent(-PreRollSeconds, PerformanceEventKind.Control, PanControl, Math.Clamp((int)Math.Round(64 + pan * 63), 0, 127)),
            new PerformanceEvent(-PreRollSeconds, PerformanceEventKind.Control, ExpressionControl, 92),
        };

        private static int OrderAtSameMoment(PerformanceEventKind kind) => kind switch
        {
            PerformanceEventKind.NoteOff => 0,
            PerformanceEventKind.Control => 1,
            _ => 2,
        };

        private static double Jitter(Random random, double spread) => (random.NextDouble() + random.NextDouble() - 1) * spread;
    }
}
