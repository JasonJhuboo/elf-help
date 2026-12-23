namespace ElfHelp.Domain
{
    // Somewhere to walk with things standing in it. Walkers slide round whatever blocks them.
    public sealed record Area(string Id, IBoundary Boundary, GroundVector Start, IReadOnlyList<Prop> Props) : IWalkableArea
    {
        public IReadOnlyList<Exit> Exits { get; init; } = [];

        // Crossed on skates, sliding a little.
        public bool IsIcy { get; init; }

        public GroundVector KeepClear(GroundVector position, double walkerRadius)
        {
            GroundVector clear = Props.Where(prop => prop.Blocks)
                .Aggregate(position, (current, prop) => PushAwayFrom(prop, current, walkerRadius));
            return Boundary.KeepInside(clear, walkerRadius);
        }

        private static GroundVector PushAwayFrom(Prop prop, GroundVector position, double walkerRadius)
        {
            double closest = prop.BlockingRadius + walkerRadius;
            GroundVector offset = position - prop.Position;
            return offset.Length >= closest
                ? position
                : prop.Position + (offset.DirectionOr(new GroundVector(0, 1)) * closest);
        }
    }
}
