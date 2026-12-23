namespace ElfHelp.Domain
{
    // A point or direction on the ground: X runs east (screen right), Z runs south (towards the camera).
    public readonly record struct GroundVector(double X, double Z)
    {
        public static GroundVector Zero => new GroundVector(0, 0);

        public double Length => Math.Sqrt((X * X) + (Z * Z));

        public static GroundVector operator +(GroundVector left, GroundVector right) => new GroundVector(left.X + right.X, left.Z + right.Z);

        public static GroundVector operator -(GroundVector left, GroundVector right) => new GroundVector(left.X - right.X, left.Z - right.Z);

        public static GroundVector operator *(GroundVector vector, double scale) => new GroundVector(vector.X * scale, vector.Z * scale);

        public double DistanceTo(GroundVector other) => (other - this).Length;

        public GroundVector LimitedTo(double maximumLength) => Length > maximumLength ? this * (maximumLength / Length) : this;

        public GroundVector DirectionOr(GroundVector fallback) => Length > 0 ? this * (1 / Length) : fallback;
    }
}
