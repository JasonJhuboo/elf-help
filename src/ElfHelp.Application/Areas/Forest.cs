using ElfHelp.Domain;

namespace ElfHelp.Application.Areas
{
    // Rings of pines round an outdoor clearing, leaving a gap wherever a path leads out.
    internal static class Forest
    {
        private const int Rings = 3;
        private const int TreesPerRing = 26;
        private const double PathWidth = 1.5;

        public static IEnumerable<Prop> Around(double clearingRadius, params GroundVector[] pathsOut) =>
            Enumerable.Range(0, Rings)
                .SelectMany(ring => Enumerable.Range(0, TreesPerRing).Select(index => Tree(clearingRadius, ring, index)))
                .Where(tree => !pathsOut.Any(path => IsOnPath(tree.Position, path)));

        private static bool IsOnPath(GroundVector tree, GroundVector path)
        {
            GroundVector onPath = path.DirectionOr(GroundVector.Zero) * tree.Length;
            return tree.DistanceTo(onPath) < PathWidth;
        }

        private static Prop Tree(double clearingRadius, int ring, int index)
        {
            int seed = (ring * TreesPerRing) + index;
            double angle = (index + (ring * 0.5) + (Wobble(seed) * 0.35)) * Math.Tau / TreesPerRing;
            double distance = clearingRadius + 1.2 + (ring * 2.3) + (Wobble(seed + 101) * 0.8);
            GroundVector position = new GroundVector(Math.Sin(angle) * distance, Math.Cos(angle) * distance);
            return new Prop(PropKind.Pine, position, 0.5, seed * 47 % 360, 1.15 + (Wobble(seed + 202) * 0.35));
        }

        // A repeatable number from -1 to 1, so the forest is the same on every visit.
        private static double Wobble(int seed) => Math.Sin(seed * 12.9898);
    }
}
