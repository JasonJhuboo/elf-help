namespace ElfHelp.Domain
{
    // A pier running out from the shore, from ShoreZ to EndZ (further from the camera).
    public sealed record Jetty(double X, double Width, double EndZ);

    // Round, but cut off at the water's edge, with a jetty to walk out along.
    public sealed record ShoreBoundary(double Radius, double ShoreZ, Jetty Jetty) : IBoundary
    {
        public GroundVector KeepInside(GroundVector position, double margin)
        {
            GroundVector inside = position.LimitedTo(Radius - margin);
            double shore = ShoreZ + margin;
            if (inside.Z >= shore)
            {
                return inside;
            }

            double aside = inside.X - Jetty.X;
            double room = (Jetty.Width / 2) - margin;
            return Math.Abs(aside) > Jetty.Width / 2
                ? inside with { Z = shore }
                : new GroundVector(Jetty.X + Math.Clamp(aside, -room, room), Math.Max(inside.Z, Jetty.EndZ + margin));
        }
    }
}
