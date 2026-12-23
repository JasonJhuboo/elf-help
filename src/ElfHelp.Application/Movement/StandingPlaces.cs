using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    // What a friend should not stand in front of. The subject is what or whom the elf is close enough to talk to, if anything.
    public sealed record View(GroundVector Elf, GroundVector? Subject, IReadOnlyList<GroundVector> Interests)
    {
        // How near a line from the player to someone a friend may stand before hiding them.
        private const double SightWidth = 1.2;

        // Further towards the player than this, a friend is too low on the screen to hide them.
        private const double SightLength = 4;

        private const double ElbowRoom = 0.95;

        // Everybody else standing about, whether or not the elf can talk to them now.
        public IReadOnlyList<GroundVector> People { get; init; } = [];

        public static bool IsHiding(GroundVector place, GroundVector seen) =>
            place.Z > seen.Z + 0.1 && place.Z < seen.Z + SightLength && Math.Abs(place.X - seen.X) < SightWidth;

        public bool IsSpoiltBy(GroundVector place) =>
            IsHiding(place, Elf) || (Subject is { } subject && IsHiding(place, subject)) || People.Any(person => IsCrowding(place, person));

        public static bool IsCrowding(GroundVector place, GroundVector person) => place.DistanceTo(person) < ElbowRoom;
    }

    // Weighs up the places in a ring round the elf, and picks the one where a friend is least in the way.
    public sealed class StandingPlaces
    {
        private const int Places = 16;
        private const double HidingTheElf = 100;
        private const double HidingTheSubject = 40;
        private const double HidingSomebody = 10;
        private const double HidingAnInterest = 6;
        private const double BlockingAnInterest = 6;
        private const double Crowding = 30;
        private const double InFront = 3;
        private const double Ahead = 4;
        private const double Walking = 1.4;
        private const double StayingPut = 1;
        private const double NearInterest = 1.1;
        private const double FarthestInterest = 6;

        private readonly IWalkableArea area;
        private readonly IReadOnlyList<GroundVector> ring;

        public StandingPlaces(IWalkableArea area, double distance)
        {
            this.area = area;
            ring = [.. Enumerable.Range(0, Places).Select(place => place * Math.Tau / Places).Select(angle => new GroundVector(Math.Sin(angle), Math.Cos(angle)) * distance)];
        }

        // The best place to stand, measured from the elf. The heading is zero while the elf stands still.
        public GroundVector Choose(View view, GroundVector friend, GroundVector heading, GroundVector chosen) =>
            ring.MinBy(offset => Cost(view, friend, heading, offset) - (offset == chosen ? StayingPut : 0));

        private double Cost(View view, GroundVector friend, GroundVector heading, GroundVector offset)
        {
            GroundVector place = area.KeepClear(view.Elf + offset, Follower.Radius);
            GroundVector fromElf = place - view.Elf;
            double cost = Walking * place.DistanceTo(friend);
            cost += InFront * Math.Max(0, fromElf.Z);
            cost += Ahead * Math.Max(0, (fromElf.X * heading.X) + (fromElf.Z * heading.Z));
            cost += View.IsHiding(place, view.Elf) ? HidingTheElf : 0;
            cost += view.Subject is { } subject && View.IsHiding(place, subject) ? HidingTheSubject : 0;
            cost += fromElf.Length < Follower.PoliteDistance ? Crowding : 0;
            cost += view.People.Sum(person => CostBeside(person, place));
            return cost + view.Interests.Where(interest => interest.DistanceTo(view.Elf) < FarthestInterest).Sum(interest => CostNear(interest, place));
        }

        private static double CostBeside(GroundVector person, GroundVector place) =>
            (View.IsHiding(place, person) ? HidingSomebody : 0) + (View.IsCrowding(place, person) ? Crowding : 0);

        private static double CostNear(GroundVector interest, GroundVector place) =>
            (View.IsHiding(place, interest) ? HidingAnInterest : 0) + (interest.DistanceTo(place) < NearInterest ? BlockingAnInterest : 0);
    }
}
