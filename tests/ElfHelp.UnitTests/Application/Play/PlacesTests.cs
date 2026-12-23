using ElfHelp.Application.Areas;
using ElfHelp.Application.Content;
using ElfHelp.Application.Movement;
using ElfHelp.Application.Play;
using ElfHelp.Domain;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.UnitTests.Application.Play
{
    public sealed class PlacesTests
    {
        private readonly AreaCatalogue areas = new AreaCatalogue();
        private readonly PlaceCatalogue places = new PlaceCatalogue();

        public static TheoryData<string> Targets =>
        [
            .. new[] { 1, 2, 3 }.SelectMany(number => new ChapterCatalogue().Find(number)!.Quest.Objectives).Select(objective => objective.TargetId),
            .. new DiscoveryCatalogue().Available(new StoryState { Chapter = 99, Abilities = [.. Enum.GetValues<Ability>()], Companions = ["waddles"] }).Select(discovery => discovery.Id),
        ];

        [Theory]
        [MemberData(nameof(Targets))]
        public void EveryTarget_HasASpotTheElfCanWalkTo(string targetId)
        {
            Spot spot = places.Find(targetId);

            GroundVector closest = areas.Find(spot.AreaId).KeepClear(spot.Position, WalkSession.ElfRadius);

            Assert.True(closest.DistanceTo(spot.Position) < spot.Reach);
        }
    }
}
