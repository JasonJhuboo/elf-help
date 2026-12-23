namespace ElfHelp.MusicBaker
{
    // Reads the written notes for two mistakes: a semitone rub between two voices that lasts longer than an eighth note and
    // is not part of the chord, and a tune note of a beat or more that belongs to neither the chord nor its ninth. It
    // judges written lengths only; bells and harp naturally ring on a little into the next chord.
    public static class HarmonyCheck
    {
        private const double LongestPassingRub = 0.5;
        private const double LongNote = 1;

        public static HarmonyFindings Inspect(ScoreTrack score)
        {
            List<ScoreNote> notes = score.Voices.Where(voice => voice.IsTuned).SelectMany(voice => voice.Notes).OrderBy(note => note.StartBeat).ToList();
            List<string> problems = new List<string>();
            int pairs = 0;
            for (int first = 0; first < notes.Count; first++)
            {
                for (int second = first + 1; second < notes.Count && notes[second].StartBeat < notes[first].EndBeat - Metre.Tolerance; second++)
                {
                    pairs++;
                    if (Clashes(score, notes[first], notes[second]))
                    {
                        problems.Add($"{score.Id}: keys {notes[first].Key} and {notes[second].Key} rub on {Place(score, notes[second].StartBeat)}.");
                    }
                }
            }

            problems.AddRange(score.Voices.Where(voice => voice.IsTuned).SelectMany(voice => ForeignLongNotes(score, voice)));
            return new HarmonyFindings(notes.Count, pairs, problems);
        }

        private static bool Clashes(ScoreTrack score, ScoreNote first, ScoreNote second)
        {
            int interval = Math.Abs(first.Key - second.Key) % 12;
            double shared = Math.Min(first.EndBeat, second.EndBeat) - second.StartBeat;
            return interval is 1 or 11
                && shared > LongestPassingRub + Metre.Tolerance
                && !BothBelong(score, first, second);
        }

        private static bool BothBelong(ScoreTrack score, ScoreNote first, ScoreNote second)
        {
            ChordTones chord = ChordAt(score, second.StartBeat);
            return chord.Contains(first.Key) && chord.Contains(second.Key);
        }

        private static IEnumerable<string> ForeignLongNotes(ScoreTrack score, ScoreVoice voice) =>
            voice.Notes
                .Where(note => note.Beats >= LongNote - Metre.Tolerance && !ChordAt(score, note.StartBeat).ContainsOrColours(note.Key))
                .Select(note => $"{score.Id}: key {note.Key} in {voice.Part.Name} is foreign to its chord on {Place(score, note.StartBeat)}.");

        private static ChordTones ChordAt(ScoreTrack score, double beat) =>
            ChordTones.Parse(score.Chords.Last(slot => slot.StartBeat <= beat + Metre.Tolerance).Symbol);

        private static string Place(ScoreTrack score, double beat)
        {
            PlacedSection section = score.Sections.Last(candidate => candidate.StartBeat <= beat + Metre.Tolerance);
            double inSection = beat - section.StartBeat;
            return $"bar {(int)(inSection / score.Song.Metre.BeatsPerBar) + 1} beat {inSection % score.Song.Metre.BeatsPerBar + 1} of '{section.Name}'";
        }
    }
}
