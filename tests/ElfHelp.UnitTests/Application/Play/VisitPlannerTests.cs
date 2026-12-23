using ElfHelp.Application.Areas;
using ElfHelp.Application.Movement;
using ElfHelp.Application.Play;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;
using FakeItEasy;

namespace ElfHelp.UnitTests.Application.Play
{
    public sealed class VisitPlannerTests
    {
        private static readonly Prop Bramble = new Prop(PropKind.Bramble, new GroundVector(3, 0), 0.7);
        private static readonly Prop Hidden = new Prop(PropKind.Pawprint, GroundVector.Zero) { ShownWhen = new HasFlag("found") };
        private static readonly FrameInput NoInput = new FrameInput(0.02, GroundVector.Zero, GroundVector.Zero, GroundVector.Zero, null);

        private readonly VisitPlanner planner;

        public VisitPlannerTests()
        {
            IAreaCatalogue areas = A.Fake<IAreaCatalogue>();
            A.CallTo(() => areas.Find("here")).Returns(new Area("here", new RoundBoundary(8), new GroundVector(1, 2), [Bramble, Hidden]));
            planner = new VisitPlanner(areas);
        }

        [Fact]
        public void Plan_BeforeBrambleJoins_LeavesBrambleStandingThere()
        {
            Visit visit = planner.Plan("here", null, new StoryState());
            visit.Advance(NoInput, out FramePose pose);

            Assert.Contains(Bramble, visit.Area.Props);
            Assert.Empty(pose.Friends);
            Assert.Equal(new GroundVector(1, 2), visit.ElfPosition);
        }

        [Fact]
        public void Plan_OnceBrambleHasJoined_BringsBrambleAlong()
        {
            Visit visit = planner.Plan("here", new GroundVector(-2, 0), new StoryState { Companions = ["bramble"] });
            visit.Advance(NoInput, out FramePose pose);

            Assert.DoesNotContain(Bramble, visit.Area.Props);
            Assert.Equal("Bramble", Assert.Single(pose.Friends).Name);
            Assert.Equal(-2, pose.Elf.X);
        }

        [Fact]
        public void Plan_ShowsHiddenPropsOnlyWhenTheStoryAllows()
        {
            Assert.DoesNotContain(Hidden, planner.Plan("here", null, new StoryState()).Area.Props);
            Assert.Contains(Hidden, planner.Plan("here", null, new StoryState { Flags = ["found"] }).Area.Props);
        }
    }
}
