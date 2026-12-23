using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    // How the ground answers to being walked on. Everything is a share of full walking speed.
    public interface IFooting
    {
        // How close to a tapped place counts as being there.
        double ArrivalDistance { get; }

        // The way the walker really moves, given the way they want to.
        GroundVector Move(GroundVector wanted, double seconds);
    }

    public sealed class FirmFooting : IFooting
    {
        public double ArrivalDistance => 0.08;

        public GroundVector Move(GroundVector wanted, double seconds) => wanted;
    }

    // Skates are slow to get going and slow to stop.
    public sealed class IcyFooting : IFooting
    {
        private const double SecondsToAnswer = 0.28;
        private const double SkatingPace = 1.15;
        private const double Stopped = 0.04;

        private GroundVector glide;

        public double ArrivalDistance => 0.4;

        public GroundVector Move(GroundVector wanted, double seconds)
        {
            double share = 1 - Math.Exp(-seconds / SecondsToAnswer);
            glide += ((wanted * SkatingPace) - glide) * share;
            return wanted.Length > 0 || glide.Length > Stopped ? glide : glide = GroundVector.Zero;
        }
    }
}
