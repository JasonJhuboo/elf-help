namespace ElfHelp.MusicBaker
{
    public sealed record ScoreVoice(VoicePart Part, IReadOnlyList<ScoreNote> Notes)
    {
        public bool IsTuned => Part.Role != VoiceRole.Percussion;
    }
}
