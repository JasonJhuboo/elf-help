using ElfHelp.Application.Movement;
using ElfHelp.Domain;

namespace ElfHelp.UnitTests.Application
{
    public sealed class DirectionReaderTests
    {
        private static readonly FrameInput Idle = new FrameInput(0.016, GroundVector.Zero, GroundVector.Zero, GroundVector.Zero, null);

        private readonly DirectionReader reader = new DirectionReader();

        [Fact]
        public void Read_NothingPressed_IsStill() => Assert.Equal(GroundVector.Zero, reader.Read(Idle));

        [Fact]
        public void Read_EachControlAtFullPush_GivesFullPace()
        {
            GroundVector east = new GroundVector(1, 0);
            FrameInput[] inputs = [Idle with { Keyboard = east }, Idle with { TouchStick = east }, Idle with { Gamepad = east }];

            Assert.All(inputs, input => Assert.Equal(1, reader.Read(input).X, 6));
        }

        [Fact]
        public void Read_DiagonalKeys_IsNoFasterThanStraight()
        {
            Assert.Equal(1, reader.Read(Idle with { Keyboard = new GroundVector(1, 1) }).Length, 6);
        }

        [Fact]
        public void Read_StickDriftInsideDeadZone_IsIgnored()
        {
            Assert.Equal(GroundVector.Zero, reader.Read(Idle with { Gamepad = new GroundVector(0.1, -0.12) }));
        }

        [Fact]
        public void Read_TwoControls_StrongestWins()
        {
            FrameInput input = Idle with { Gamepad = new GroundVector(0.3, 0), Keyboard = new GroundVector(0, -1) };

            GroundVector direction = reader.Read(input);

            Assert.Equal(0, direction.X, 6);
            Assert.Equal(-1, direction.Z, 6);
        }
    }
}
