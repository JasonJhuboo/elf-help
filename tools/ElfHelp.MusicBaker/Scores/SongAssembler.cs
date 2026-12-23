namespace ElfHelp.MusicBaker
{
    // Lays a song's sections end to end and refuses music that does not fill its bars.
    public static class SongAssembler
    {
        public static ScoreTrack Assemble(Song song)
        {
            List<PlacedSection> sections = new List<PlacedSection>();
            List<ChordSlot> chords = new List<ChordSlot>();
            double start = 0;
            foreach (Section section in song.Sections)
            {
                CheckVoicesExist(song, section);
                IReadOnlyList<ChordSlot> slots = ChordProgression.Parse(section.Chords, song.Metre);
                chords.AddRange(slots.Select(slot => slot with { StartBeat = slot.StartBeat + start }));
                sections.Add(new PlacedSection(section.Name, start, slots[^1].EndBeat));
                start = sections[^1].EndBeat;
            }

            List<ScoreVoice> voices = song.Parts.Select(part => new ScoreVoice(part, NotesOf(part, song, sections))).ToList();
            return new ScoreTrack(song, sections, chords, voices);
        }

        private static void CheckVoicesExist(Song song, Section section)
        {
            string? unknown = section.Scores.Keys.FirstOrDefault(name => song.Parts.All(part => part.Name != name));
            if (unknown != null)
            {
                throw new InvalidOperationException($"{song.Id}, {section.Name}: no part is called '{unknown}'.");
            }
        }

        private static List<ScoreNote> NotesOf(VoicePart part, Song song, IReadOnlyList<PlacedSection> placed)
        {
            List<ScoreNote> notes = new List<ScoreNote>();
            for (int index = 0; index < song.Sections.Count; index++)
            {
                if (song.Sections[index].Scores.TryGetValue(part.Name, out string? score))
                {
                    AddNotes(notes, score, placed[index], part.Name, song.Metre);
                }
            }

            return notes;
        }

        private static void AddNotes(List<ScoreNote> notes, string score, PlacedSection section, string voice, Metre metre)
        {
            double beat = section.StartBeat;
            foreach (ScoreElement element in ScoreParser.Parse(score))
            {
                if (element.IsBarLine && !metre.IsBarStart(beat))
                {
                    throw new FormatException($"{section.Name}, {voice}: a bar line falls on beat {beat - section.StartBeat} of the section.");
                }

                notes.AddRange(element.Keys.Select(key => new ScoreNote(key, beat, element.Beats)));
                beat += element.Beats;
            }

            if (Math.Abs(beat - section.EndBeat) > Metre.Tolerance)
            {
                throw new FormatException($"{section.Name}, {voice}: {beat - section.StartBeat} beats written for a section of {section.Beats}.");
            }
        }
    }
}
