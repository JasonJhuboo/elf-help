namespace ElfHelp.MusicBaker
{
    // A whole song as placed notes and chords; it loops from beat 0 to TotalBeats.
    public sealed record ScoreTrack(
        Song Song,
        IReadOnlyList<PlacedSection> Sections,
        IReadOnlyList<ChordSlot> Chords,
        IReadOnlyList<ScoreVoice> Voices)
    {
        public string Id => Song.Id;

        public string Title => Song.Title;

        public double TotalBeats => Sections[^1].EndBeat;

        public double SecondsPerBeat => 60.0 / Song.BeatsPerMinute;

        public double DurationSeconds => TotalBeats * SecondsPerBeat;

        public int NoteCount => Voices.Sum(voice => voice.Notes.Count);
    }
}
