using ElfHelp.Application.Movement;
using ElfHelp.Domain;

namespace ElfHelp.UnitTests.Application
{
    public sealed class WalkSessionTests
    {
        private static readonly GroundVector East = new GroundVector(1, 0);
        private static readonly FrameInput Frame = new FrameInput(0.05, GroundVector.Zero, GroundVector.Zero, GroundVector.Zero, null);

        private readonly IWalkableArea area = A.Fake<IWalkableArea>();
        private readonly IDirectionReader reader = A.Fake<IDirectionReader>();
        private readonly IFooting footing = A.Fake<IFooting>();
        private readonly WalkSession session;

        public WalkSessionTests()
        {
            A.CallTo(() => area.KeepClear(A<GroundVector>._, A<double>._)).ReturnsLazily((GroundVector position, double _) => position);
            A.CallTo(() => reader.Read(A<FrameInput>._)).Returns(GroundVector.Zero);
            A.CallTo(() => footing.ArrivalDistance).Returns(0.08);
            A.CallTo(() => footing.Move(A<GroundVector>._, A<double>._)).ReturnsLazily((GroundVector wanted, double _) => wanted);
            session = new WalkSession(area, reader, footing, GroundVector.Zero);
        }

        [Fact]
        public void Advance_NoInput_StandsStillAtStart()
        {
            Assert.Equal(new ElfPose(0, 0, 0, 0), session.Advance(Frame));
        }

        [Fact]
        public void Advance_Steering_WalksAndFacesThatWay()
        {
            Steer(East);

            ElfPose pose = session.Advance(Frame);

            Assert.Equal(WalkSession.WalkSpeed * 0.05, pose.X, 6);
            Assert.Equal(Math.PI / 2, pose.Heading, 6);
            Assert.Equal(1, pose.Pace, 6);
        }

        [Fact]
        public void Advance_AfterALongPause_DoesNotLeapAcrossTheMap()
        {
            Steer(East);

            ElfPose pose = session.Advance(Frame with { ElapsedSeconds = 30 });

            Assert.Equal(WalkSession.WalkSpeed * WalkSession.LongestFrameSeconds, pose.X, 6);
        }

        [Fact]
        public void Advance_TappedGround_WalksThereAndStops()
        {
            FrameInput tapped = Frame with { WalkTarget = new GroundVector(1, -1) };

            ElfPose pose = AdvanceFrames(tapped, 60);

            Assert.InRange(pose.X, 0.9, 1.1);
            Assert.InRange(pose.Z, -1.1, -0.9);
            Assert.Equal(0, pose.Pace);
        }

        [Fact]
        public void Advance_SteeringDuringTappedWalk_CancelsTheTap()
        {
            FrameInput tapped = Frame with { WalkTarget = new GroundVector(5, 0) };
            session.Advance(tapped);
            Steer(new GroundVector(0, 1));
            session.Advance(tapped);
            Steer(GroundVector.Zero);

            Assert.Equal(0, session.Advance(tapped).Pace);
        }

        [Fact]
        public void Advance_TappedBehindAnObstacle_GivesUpInsteadOfWalkingOnTheSpot()
        {
            A.CallTo(() => area.KeepClear(A<GroundVector>._, A<double>._)).Returns(GroundVector.Zero);
            FrameInput tapped = Frame with { WalkTarget = new GroundVector(5, 0) };

            session.Advance(tapped);

            Assert.Equal(0, session.Advance(tapped).Pace);
            A.CallTo(() => area.KeepClear(A<GroundVector>._, WalkSession.ElfRadius)).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public void Advance_StillSlidingWithNothingPushed_KeepsMoving()
        {
            A.CallTo(() => footing.Move(GroundVector.Zero, A<double>._)).Returns(East * 0.5);

            ElfPose pose = session.Advance(Frame);

            Assert.Equal(0.5, pose.Pace, 6);
            Assert.True(pose.X > 0);
        }

        private void Steer(GroundVector direction) => A.CallTo(() => reader.Read(A<FrameInput>._)).Returns(direction);

        private ElfPose AdvanceFrames(FrameInput input, int frames) =>
            Enumerable.Range(0, frames).Select(_ => session.Advance(input)).ToArray()[^1];
    }
}
