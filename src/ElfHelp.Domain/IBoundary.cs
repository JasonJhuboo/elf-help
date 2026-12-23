namespace ElfHelp.Domain
{
    // The edge of an area.
    public interface IBoundary
    {
        GroundVector KeepInside(GroundVector position, double margin);
    }

    public sealed record RoundBoundary(double Radius) : IBoundary
    {
        public GroundVector KeepInside(GroundVector position, double margin) => position.LimitedTo(Radius - margin);
    }

    // A room centred on the origin.
    public sealed record RoomBoundary(double Width, double Depth) : IBoundary
    {
        public GroundVector KeepInside(GroundVector position, double margin)
        {
            double across = (Width / 2) - margin;
            double deep = (Depth / 2) - margin;
            return new GroundVector(Math.Clamp(position.X, -across, across), Math.Clamp(position.Z, -deep, deep));
        }
    }
}
