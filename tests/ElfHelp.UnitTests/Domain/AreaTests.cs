using ElfHelp.Domain;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class AreaTests
    {
        private static readonly Prop Snowman = new Prop(PropKind.Snowman, new GroundVector(2, 0), 0.5);

        [Fact]
        public void KeepClear_OpenGround_LeavesPositionAlone()
        {
            Area area = new Area("test", new RoundBoundary(10), GroundVector.Zero, [Snowman]);

            Assert.Equal(new GroundVector(-3, 1), area.KeepClear(new GroundVector(-3, 1), 0.3));
        }

        [Fact]
        public void KeepClear_InsideBlockingProp_PushesOutToItsEdge()
        {
            Area area = new Area("test", new RoundBoundary(10), GroundVector.Zero, [Snowman]);

            GroundVector result = area.KeepClear(new GroundVector(1.8, 0.1), 0.3);

            Assert.Equal(0.8, result.DistanceTo(Snowman.Position), 6);
        }

        [Fact]
        public void KeepClear_ExactlyOnPropCentre_StillPushesOut()
        {
            Area area = new Area("test", new RoundBoundary(10), GroundVector.Zero, [Snowman]);

            GroundVector result = area.KeepClear(Snowman.Position, 0.3);

            Assert.Equal(0.8, result.DistanceTo(Snowman.Position), 6);
        }

        [Fact]
        public void KeepClear_WalkOverProp_DoesNotBlock()
        {
            Prop pond = new Prop(PropKind.Pond, new GroundVector(1, 1));
            Area area = new Area("test", new RoundBoundary(10), GroundVector.Zero, [pond]);

            Assert.Equal(pond.Position, area.KeepClear(pond.Position, 0.3));
        }

        [Fact]
        public void KeepClear_BeyondTheClearing_StopsAtItsEdge()
        {
            Area area = new Area("test", new RoundBoundary(10), GroundVector.Zero, []);

            Assert.Equal(9.7, area.KeepClear(new GroundVector(0, 25), 0.3).Length, 6);
        }

        [Fact]
        public void KeepClear_InARoom_StopsAtTheWalls()
        {
            Area room = new Area("test", new RoomBoundary(8, 6), GroundVector.Zero, []);

            Assert.Equal(new GroundVector(3.7, -2.7), room.KeepClear(new GroundVector(9, -9), 0.3));
        }
    }
}
