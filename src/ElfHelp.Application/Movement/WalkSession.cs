using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    public sealed class WalkSession : IWalkSession
    {
        public const double WalkSpeed = 3.2;
        public const double ElfRadius = 0.3;
        public const double LongestFrameSeconds = 0.1;

        private const double SlowingDistance = 0.5;
        private const double BlockedShareOfStep = 0.15;

        private readonly IWalkableArea area;
        private readonly IDirectionReader directionReader;
        private readonly IFooting footing;
        private GroundVector position;
        private GroundVector? target;
        private GroundVector? lastTapped;
        private double heading;

        public WalkSession(IWalkableArea area, IDirectionReader directionReader, IFooting footing, GroundVector start, double heading = 0)
        {
            this.area = area;
            this.directionReader = directionReader;
            this.footing = footing;
            position = start;
            this.heading = heading;
        }

        public ElfPose Advance(FrameInput input)
        {
            GroundVector steering = directionReader.Read(input);
            UpdateTarget(input.WalkTarget, steering);
            GroundVector direction = target is null ? steering : DirectionTo(target.Value);
            double seconds = Math.Clamp(input.ElapsedSeconds, 0, LongestFrameSeconds);
            double pace = Walk(footing.Move(direction, seconds), seconds);
            return new ElfPose(position.X, position.Z, heading, pace);
        }

        private void UpdateTarget(GroundVector? tapped, GroundVector steering)
        {
            if (tapped != lastTapped)
            {
                lastTapped = tapped;
                target = tapped;
            }

            if (steering.Length > 0 || HasArrived())
            {
                target = null;
            }
        }

        private bool HasArrived() => target is not null && position.DistanceTo(target.Value) <= footing.ArrivalDistance;

        private GroundVector DirectionTo(GroundVector destination)
        {
            GroundVector offset = destination - position;
            double pace = Math.Clamp(offset.Length / SlowingDistance, 0.3, 1);
            return offset.DirectionOr(GroundVector.Zero) * pace;
        }

        private double Walk(GroundVector direction, double seconds)
        {
            GroundVector step = direction * (WalkSpeed * seconds);
            if (step.Length <= 0)
            {
                return 0;
            }

            GroundVector before = position;
            position = area.KeepClear(before + step, ElfRadius);
            heading = Math.Atan2(direction.X, direction.Z);
            double shareWalked = Math.Min(1, before.DistanceTo(position) / step.Length);
            if (shareWalked < BlockedShareOfStep)
            {
                target = null;
            }

            return direction.Length * shareWalked;
        }
    }
}
