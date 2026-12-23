using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    // A friend who keeps up with the elf without getting in the way of the elf, or of whoever is playing.
    public sealed class Follower
    {
        public const double Radius = 0.45;
        public const double PoliteDistance = 1.15;

        private const double SetOffDistance = 0.8;
        private const double SettleDistance = 0.12;
        private const double LostBeyondTrail = 2.6;
        private const double Speed = 3.6;
        private const double LeastProgress = 0.3;
        private const double LongestStuckSeconds = 0.5;
        private const double LeastElfStep = 0.001;
        private const double SecondsBetweenChoices = 0.2;

        private readonly IWalkableArea area;
        private readonly StandingPlaces places;
        private readonly double trailDistance;
        private GroundVector? lastElf;
        private GroundVector chosen;
        private double secondsToNextChoice;
        private bool isWalking;
        private double stuckSeconds;

        public Follower(IWalkableArea area, GroundVector start, double trailDistance)
        {
            this.area = area;
            this.trailDistance = trailDistance;
            places = new StandingPlaces(area, trailDistance);
            Position = start;
        }

        public GroundVector Position { get; private set; }

        // Starts off already standing in the best place.
        public void Settle(View view)
        {
            chosen = places.Choose(view, Position, GroundVector.Zero, chosen);
            Position = area.KeepClear(view.Elf + chosen, Radius);
        }

        public ElfPose Advance(View view, double elapsedSeconds)
        {
            double seconds = Math.Clamp(elapsedSeconds, 0, WalkSession.LongestFrameSeconds);
            ChoosePlace(view, seconds);
            GroundVector way = area.KeepClear(view.Elf + chosen, Radius) - Position;
            isWalking = way.Length > (isWalking || view.IsSpoiltBy(Position) ? SettleDistance : SetOffDistance);
            bool isMoving = isWalking && Walk(way, seconds);
            stuckSeconds = isWalking ? stuckSeconds : 0;
            Position = StepAside(view.Elf);
            GroundVector facing = isMoving ? way : view.Elf - Position;
            return new ElfPose(Position.X, Position.Z, Math.Atan2(facing.X, facing.Z), isMoving ? 1 : 0);
        }

        // Thinking again a few times a second is plenty.
        private void ChoosePlace(View view, double seconds)
        {
            GroundVector step = view.Elf - (lastElf ?? view.Elf);
            lastElf = view.Elf;
            secondsToNextChoice -= seconds;
            if (secondsToNextChoice <= 0)
            {
                GroundVector heading = step.Length > LeastElfStep ? step.DirectionOr(GroundVector.Zero) : GroundVector.Zero;
                chosen = places.Choose(view, Position, heading, chosen);
                secondsToNextChoice = SecondsBetweenChoices;
            }
        }

        // False when something is in the way.
        private bool Walk(GroundVector way, double seconds)
        {
            double step = Math.Min(Speed * seconds, way.Length);
            GroundVector before = Position;
            Position = Clear(Position + (way.DirectionOr(GroundVector.Zero) * step), way.Length);
            bool isMoving = before.DistanceTo(Position) >= step * LeastProgress;
            stuckSeconds += isMoving ? 0 : seconds;
            return isMoving;
        }

        // Left behind a table, a friend walks straight through rather than getting stuck.
        private GroundVector Clear(GroundVector next, double distance) =>
            stuckSeconds > LongestStuckSeconds || distance > trailDistance + LostBeyondTrail ? next : area.KeepClear(next, Radius);

        private GroundVector StepAside(GroundVector elf)
        {
            GroundVector offset = Position - elf;
            return offset.Length >= PoliteDistance
                ? Position
                : area.KeepClear(elf + (offset.DirectionOr(new GroundVector(1, 0)) * PoliteDistance), Radius);
        }
    }
}
