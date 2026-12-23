using ElfHelp.Application.Movement;
using ElfHelp.Domain;
using FakeItEasy;

namespace ElfHelp.UnitTests.Application
{
    public sealed class FollowerTests
    {
        private const double ElfStep = 0.15;

        private readonly IWalkableArea area = A.Fake<IWalkableArea>();
        private readonly Follower follower;

        public FollowerTests()
        {
            A.CallTo(() => area.KeepClear(A<GroundVector>._, A<double>._)).ReturnsLazily((GroundVector position, double _) => position);
            follower = new Follower(area, GroundVector.Zero, 1.9);
        }

        [Theory]
        [InlineData(1, 0)]
        [InlineData(-1, 0)]
        [InlineData(0, 1)]
        [InlineData(0, -1)]
        [InlineData(0.7, -0.7)]
        [InlineData(-0.7, 0.7)]
        public void Advance_ElfWalksOff_StaysCloseWithoutLeadingOrHidingTheElf(double x, double z)
        {
            GroundVector direction = new GroundVector(x, z);
            GroundVector elf = direction * (ElfStep * 60);

            GroundVector offset = Walk(GroundVector.Zero, elf, 60)[^1] - elf;

            Assert.InRange(offset.Length, 1, 2.8);
            Assert.True((offset.X * x) + (offset.Z * z) < 0.5, $"Stood at {offset}, ahead of the elf");
            Assert.False(IsHiding(offset), $"Stood at {offset}, between the elf and the player");
        }

        [Fact]
        public void Advance_ElfTurnsRoundAndWalksBack_MakesRoomThenFollowsAgain()
        {
            GroundVector far = new GroundVector(9, 0);
            Walk(GroundVector.Zero, far, 60);

            GroundVector[] path = Walk(far, GroundVector.Zero, 60);

            Assert.True(path[^1].X > -0.5, $"Stood at {path[^1]}, ahead of the elf");
            Assert.InRange(path[^1].Length, 1, 2.8);
        }

        [Fact]
        public void Advance_ElfStops_StopsToo()
        {
            GroundVector elf = new GroundVector(6, 0);

            ElfPose pose = Enumerable.Range(0, 100).Select(_ => follower.Advance(Alone(elf), 0.05)).ToArray()[^1];

            Assert.Equal(0, pose.Pace);
        }

        [Fact]
        public void Advance_StandingInFrontOfTheElf_MovesToTheSide()
        {
            GroundVector elf = new GroundVector(0, -1.9);

            ElfPose pose = Enumerable.Range(0, 100).Select(_ => follower.Advance(Alone(elf), 0.05)).ToArray()[^1];

            Assert.False(IsHiding(new GroundVector(pose.X, pose.Z) - elf));
        }

        [Theory]
        [InlineData(0.4, -0.9)]
        [InlineData(-0.4, -0.9)]
        [InlineData(0.9, -0.4)]
        [InlineData(0.3, 0.95)]
        public void Advance_ElfTurnsBackAtAnAngle_NeverSettlesInFrontOfTheElf(double x, double z)
        {
            GroundVector corner = new GroundVector(-3, 3);
            GroundVector elf = corner + (new GroundVector(x, z) * 1.5);
            Walk(GroundVector.Zero, corner, 40);
            Walk(corner, elf, 10);

            GroundVector offset = Walk(elf, elf, 60)[^1] - elf;

            Assert.False(IsHiding(offset), $"Stood at {offset}, between the elf and the player");
        }

        [Fact]
        public void Advance_NoRoomOnTheNearSide_StandsOnTheOther()
        {
            A.CallTo(() => area.KeepClear(A<GroundVector>.That.Matches(place => place.X > 0.5), A<double>._))
                .ReturnsLazily((GroundVector place, double _) => new GroundVector(0.5, place.Z));
            GroundVector elf = new GroundVector(-0.3, -1.9);

            GroundVector offset = Walk(elf, elf, 100)[^1] - elf;

            Assert.False(IsHiding(offset), $"Stood at {offset}, between the elf and the player");
        }

        [Theory]
        [InlineData(1.5, -1.2)]
        [InlineData(-1.5, -1.2)]
        [InlineData(0.2, -1.3)]
        public void Advance_ElfTalksToSomeone_HidesNeitherOfThem(double x, double z)
        {
            GroundVector elf = new GroundVector(0, -1.9);
            GroundVector subject = elf + new GroundVector(x, z);

            ElfPose pose = Enumerable.Range(0, 100).Select(_ => follower.Advance(new View(elf, subject, []), 0.05)).ToArray()[^1];

            GroundVector place = new GroundVector(pose.X, pose.Z);
            Assert.False(IsHiding(place - elf), $"Stood at {place}, in front of the elf");
            Assert.False(IsHiding(place - subject), $"Stood at {place}, in front of the other one");
        }

        [Fact]
        public void Advance_ElfNearby_StaysPut()
        {
            ElfPose pose = follower.Advance(Alone(new GroundVector(1.4, 0)), 0.05);

            Assert.Equal(0, pose.X, 6);
        }

        [Fact]
        public void Advance_ElfWalksIntoTheFriend_StepsAside()
        {
            ElfPose pose = follower.Advance(Alone(new GroundVector(0.2, 0)), 0.05);

            Assert.True(new GroundVector(pose.X, pose.Z).DistanceTo(new GroundVector(0.2, 0)) > 1.1);
        }

        [Fact]
        public void Advance_SomethingInTheWay_StandsStillInsteadOfWalkingOnTheSpot()
        {
            PutTableInTheWay();

            Assert.Equal(0, follower.Advance(Alone(new GroundVector(5, 0)), 0.05).Pace);
        }

        [Fact]
        public void Advance_StuckBehindATable_SoonWalksThroughIt()
        {
            PutTableInTheWay();

            ElfPose pose = Enumerable.Range(0, 60).Select(_ => follower.Advance(Alone(new GroundVector(5, 0)), 0.05)).ToArray()[^1];

            Assert.InRange(pose.X, 2.9, 3.2);
        }

        [Theory]
        [InlineData(1.9, 0)]
        [InlineData(-1.9, 0)]
        [InlineData(0, 1.9)]
        public void Advance_SomethingToFindNearby_NeitherHidesNorBlocksIt(double x, double z)
        {
            GroundVector interest = new GroundVector(x, z);
            View view = new View(GroundVector.Zero, null, [interest]);

            ElfPose pose = Enumerable.Range(0, 100).Select(_ => follower.Advance(view, 0.05)).ToArray()[^1];

            GroundVector place = new GroundVector(pose.X, pose.Z);
            Assert.False(IsHiding(place - interest), $"Stood at {place}, in front of it");
            Assert.True(place.DistanceTo(interest) > 1, $"Stood at {place}, on top of it");
        }

        [Fact]
        public void Advance_ElfWalksAwayFromThePlayer_IsNotLeftLoomingInFront()
        {
            GroundVector elf = new GroundVector(0, -9);

            GroundVector offset = Walk(GroundVector.Zero, elf, 60)[^1] - elf;
            GroundVector settled = Walk(elf, elf, 60)[^1] - elf;

            Assert.True(offset.Z < 1.5, $"Trailed at {offset}");
            Assert.True(settled.Z < 0.8, $"Stood at {settled}, between the scene and the player");
        }

        [Fact]
        public void Advance_SomebodyStandsNearby_GivesThemRoomAndDoesNotHideThem()
        {
            GroundVector person = new GroundVector(1.5, -0.9);
            View view = Alone(GroundVector.Zero) with { People = [person] };

            ElfPose pose = Enumerable.Range(0, 100).Select(_ => follower.Advance(view, 0.05)).ToArray()[^1];

            GroundVector place = new GroundVector(pose.X, pose.Z);
            Assert.True(place.DistanceTo(person) > 0.9, $"Stood at {place}, on top of them");
            Assert.False(IsHiding(place - person), $"Stood at {place}, in front of them");
        }

        private static View Alone(GroundVector elf) => new View(elf, null, []);

        private static bool IsHiding(GroundVector offset) => offset.Z > 0.2 && Math.Abs(offset.X) < 0.9;

        private void PutTableInTheWay() =>
            A.CallTo(() => area.KeepClear(A<GroundVector>.That.Matches(place => place.X > 0 && place.X < 1), A<double>._)).Returns(GroundVector.Zero);

        private GroundVector[] Walk(GroundVector from, GroundVector to, int frames) =>
            [.. Enumerable.Range(1, frames)
                .Select(frame => follower.Advance(Alone(from + ((to - from) * ((double)frame / frames))), 0.05))
                .Select(pose => new GroundVector(pose.X, pose.Z))];
    }
}
