namespace ElfHelp.MusicBaker
{
    public sealed record ScoreNote(int Key, double StartBeat, double Beats)
    {
        public const int UntunedKey = 0;

        public double EndBeat => StartBeat + Beats;
    }
}
