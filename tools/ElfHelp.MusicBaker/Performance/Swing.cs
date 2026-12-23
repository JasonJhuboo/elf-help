namespace ElfHelp.MusicBaker
{
    // Plays evenly written eighths long-short. The ratio is the share of the beat given to the first eighth: a half is
    // straight, two thirds is a full shuffle.
    public sealed class Swing
    {
        public const double Straight = 0.5;

        private readonly double ratio;

        public Swing(double ratio)
        {
            this.ratio = ratio;
        }

        public ScoreNote Apply(ScoreNote note)
        {
            if (ratio == Straight)
            {
                return note;
            }

            double start = Moved(note.StartBeat);
            return note with { StartBeat = start, Beats = Moved(note.EndBeat) - start };
        }

        private double Moved(double beat)
        {
            double whole = Math.Floor(beat);
            double part = beat - whole;
            return part < Straight
                ? whole + part / Straight * ratio
                : whole + ratio + (part - Straight) / Straight * (1 - ratio);
        }
    }
}
