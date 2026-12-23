namespace ElfHelp.MusicBaker
{
    // The shape of the playing: bar accents, a swell over each phrase and a swell on each long note.
    public sealed class Dynamics
    {
        private const int SoftestVelocity = 24;
        private const int HardestVelocity = 124;
        private const double SwellPeak = 0.55;

        private readonly Metre metre;

        public Dynamics(Metre metre)
        {
            this.metre = metre;
        }

        public static double SwellExpression(double position)
        {
            double shape = position < SwellPeak
                ? Math.Sin(Math.PI / 2 * position / SwellPeak)
                : 1 - 0.35 * (position - SwellPeak) / (1 - SwellPeak);
            return 20 * shape - 8;
        }

        public int Velocity(double baseVelocity, double beat, double jitter)
        {
            double phrase = 7 * Math.Sin(Math.PI * metre.PositionInPhrase(beat)) - 3;
            return Math.Clamp((int)Math.Round(baseVelocity + Accent(beat) + phrase + jitter), SoftestVelocity, HardestVelocity);
        }

        public double PhraseExpression(double beat) => 82 + 22 * Math.Sin(Math.PI * metre.PositionInPhrase(beat));

        private double Accent(double beat)
        {
            if (metre.IsBarStart(beat))
            {
                return 9;
            }

            if (metre.IsStrongBeat(beat))
            {
                return 5;
            }

            return metre.IsOffPulse(beat) ? -4 : 0;
        }
    }
}
