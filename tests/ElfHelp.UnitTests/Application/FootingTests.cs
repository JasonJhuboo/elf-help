using ElfHelp.Application.Movement;
using ElfHelp.Domain;

namespace ElfHelp.UnitTests.Application
{
    public sealed class FootingTests
    {
        private static readonly GroundVector East = new GroundVector(1, 0);

        [Fact]
        public void FirmFooting_GoesExactlyWhereItIsTold() => Assert.Equal(East, new FirmFooting().Move(East, 0.02));

        [Fact]
        public void IcyFooting_GetsGoingGraduallyThenSlidesToAStop()
        {
            IcyFooting ice = new IcyFooting();

            double first = ice.Move(East, 0.02).X;
            double later = Repeat(ice, East, 100).X;
            double justReleased = ice.Move(GroundVector.Zero, 0.02).X;
            GroundVector atRest = Repeat(ice, GroundVector.Zero, 100);

            Assert.InRange(first, 0.01, 0.3);
            Assert.True(later > 1);
            Assert.True(justReleased > 0.8);
            Assert.Equal(GroundVector.Zero, atRest);
        }

        private static GroundVector Repeat(IcyFooting ice, GroundVector wanted, int frames) =>
            Enumerable.Range(0, frames).Select(_ => ice.Move(wanted, 0.02)).ToArray()[^1];
    }
}
