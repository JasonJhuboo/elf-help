using ElfHelp.Application.Areas;
using ElfHelp.Application.Content;
using ElfHelp.Application.Play;
using ElfHelp.Domain;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using FakeItEasy;

namespace ElfHelp.UnitTests.Application.Play
{
    public sealed class WorldGuideTests
    {
        private static readonly StoryState Story = new StoryState();
        private static readonly QuestObjective Goal = new QuestObjective("goal", "Go", ObjectiveKind.Conversation, "goal", new HasFlag("done"));

        private readonly IAreaCatalogue areas = A.Fake<IAreaCatalogue>();
        private readonly IPlaceCatalogue places = A.Fake<IPlaceCatalogue>();
        private readonly IDiscoveryCatalogue discoveries = A.Fake<IDiscoveryCatalogue>();
        private readonly WorldGuide guide;

        public WorldGuideTests()
        {
            Connect("one", "two");
            Connect("two", "one", "three");
            Connect("three", "two");
            A.CallTo(() => discoveries.Available(A<StoryState>._)).Returns([]);
            guide = new WorldGuide(areas, places, discoveries);
        }

        [Fact]
        public void LookAround_WhereTheStoryIs_PointsAtIt()
        {
            Spot spot = GoalIn("one");

            Surroundings around = guide.LookAround("one", Story, Goal);

            Assert.Equal(spot, around.Guide);
            Assert.Contains(around.Interactions, interaction => interaction.Kind == InteractionKind.Story);
        }

        [Fact]
        public void LookAround_TwoAreasAway_PointsAtTheFirstDoor()
        {
            GoalIn("three");

            Surroundings around = guide.LookAround("one", Story, Goal);

            Assert.Equal("to two", around.Guide?.Prompt);
            Assert.DoesNotContain(around.Interactions, interaction => interaction.Kind == InteractionKind.Story);
        }

        [Fact]
        public void LookAround_BehindAClosedDoor_PointsNowhere()
        {
            GoalIn("two");
            Exit locked = new Exit("two", GroundVector.Zero, 1, GroundVector.Zero, "locked") { OpenWhen = new HasFlag("key") };
            A.CallTo(() => areas.Find("one")).Returns(Area("one") with { Exits = [locked] });

            Surroundings around = guide.LookAround("one", Story, Goal);

            Assert.Null(around.Guide);
            Assert.Empty(around.Interactions);
        }

        [Fact]
        public void EveryObjective_CanBeReachedFromTheOneBefore()
        {
            WorldGuide real = new WorldGuide(new AreaCatalogue(), new PlaceCatalogue(), discoveries);
            string areaId = AreaIds.Square;
            StoryState state = Story;
            foreach (Chapter chapter in new[] { 1, 2, 3 }.Select(number => new ChapterCatalogue().Find(number)!))
            {
                state = state with { Chapter = chapter.Number };
                foreach (QuestObjective objective in chapter.Quest.Objectives)
                {
                    Assert.True(real.LookAround(areaId, state, objective).Guide is not null, objective.Id);
                    areaId = new PlaceCatalogue().Find(objective.TargetId).AreaId;
                    state = state with { Flags = state.Flags.Add(objective.TargetId), Abilities = objective.Id == "ch3-skates" ? [Ability.IceSkates] : [] };
                }
            }
        }

        private static Area Area(string id) => new Area(id, new RoundBoundary(5), GroundVector.Zero, []);

        private void Connect(string id, params string[] neighbours) => A.CallTo(() => areas.Find(id)).Returns(Area(id) with
        {
            Exits = [.. neighbours.Select(to => new Exit(to, GroundVector.Zero, 1, GroundVector.Zero, $"to {to}"))],
        });

        private Spot GoalIn(string areaId)
        {
            Spot spot = new Spot(areaId, GroundVector.Zero, 1, 2, "goal");
            A.CallTo(() => places.Find("goal")).Returns(spot);
            return spot;
        }
    }
}
