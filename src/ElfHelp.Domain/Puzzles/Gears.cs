namespace ElfHelp.Domain.Puzzles
{
    // The number is the gear's radius in board units.
    public enum GearSize
    {
        Small = 1,
        Medium = 2,
        Large = 3,
    }

    public enum Spin
    {
        Still,
        Clockwise,
        Anticlockwise,
    }

    public sealed record Peg(string Id, int X, int Y);

    public sealed record PlacedGear(Peg Peg, GearSize Size)
    {
        // Gears touch, and so turn each other, when their centres are exactly both radii apart.
        public bool Meshes(PlacedGear other) => SquaredDistanceTo(other.Peg) == Reach(other.Size);

        public bool Overlaps(PlacedGear other) => SquaredDistanceTo(other.Peg) < Reach(other.Size);

        private int SquaredDistanceTo(Peg other) => Square(Peg.X - other.X) + Square(Peg.Y - other.Y);

        private int Reach(GearSize other) => Square((int)Size + (int)other);

        private static int Square(int number) => number * number;
    }
}
