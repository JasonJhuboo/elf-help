using ElfHelp.Domain;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class ShoreBoundaryTests
    {
        private readonly ShoreBoundary shore = new ShoreBoundary(9, -2, new Jetty(1, 2, -5));

        [Theory]
        [InlineData(3, 1, 3, 1)]
        [InlineData(4, -4, 4, -1.7)]
        [InlineData(1, -4, 1, -4)]
        [InlineData(1.9, -4, 1.7, -4)]
        [InlineData(1, -7, 1, -4.7)]
        [InlineData(0, 12, 0, 8.7)]
        public void KeepInside_StaysOnTheShoreOrTheJetty(double x, double z, double expectedX, double expectedZ)
        {
            GroundVector kept = shore.KeepInside(new GroundVector(x, z), 0.3);

            Assert.Equal(expectedX, kept.X, 6);
            Assert.Equal(expectedZ, kept.Z, 6);
        }
    }
}
