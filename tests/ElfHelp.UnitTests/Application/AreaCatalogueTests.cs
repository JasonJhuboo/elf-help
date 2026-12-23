using ElfHelp.Application.Areas;
using ElfHelp.Application.Movement;
using ElfHelp.Domain;

namespace ElfHelp.UnitTests.Application
{
    public sealed class AreaCatalogueTests
    {
        private readonly AreaCatalogue areas = new AreaCatalogue();

        public static TheoryData<string> AreaNames =>
        [
            AreaIds.Square,
            AreaIds.Workshop,
            AreaIds.Garden,
            AreaIds.Cottage,
            AreaIds.Harbour,
            AreaIds.Bay,
            AreaIds.Forest,
            AreaIds.Grove,
            AreaIds.Ridge,
            AreaIds.Stables,
            AreaIds.Tunnels,
            AreaIds.TrollHall,
            AreaIds.Globes,
            AreaIds.GlobeVillage,
            AreaIds.Peak,
            AreaIds.Council,
            AreaIds.Bakery,
        ];

        [Theory]
        [MemberData(nameof(AreaNames))]
        public void Start_IsNotInsideAnything(string id)
        {
            Area area = areas.Find(id);

            Assert.Equal(area.Start, area.KeepClear(area.Start, WalkSession.ElfRadius));
        }

        [Theory]
        [MemberData(nameof(AreaNames))]
        public void EveryExit_ArrivesInTheOpenAndOutOfReachOfTheWayBack(string id)
        {
            Assert.All(areas.Find(id).Exits, exit =>
            {
                Area next = areas.Find(exit.ToAreaId);
                Assert.True(next.KeepClear(exit.Arrival, WalkSession.ElfRadius).DistanceTo(exit.Arrival) < 0.01, "blocked");
                Assert.Contains(next.Exits, back => back.ToAreaId == id && back.Position.DistanceTo(exit.Arrival) > back.Reach);
            });
        }

        [Theory]
        [MemberData(nameof(AreaNames))]
        public void EveryExit_CanBeReached(string id)
        {
            Area area = areas.Find(id);

            Assert.All(area.Exits, exit =>
                Assert.True(area.KeepClear(exit.Position, WalkSession.ElfRadius).DistanceTo(exit.Position) < exit.Reach, exit.ToAreaId));
        }

        [Fact]
        public void ForestTrees_LeaveThePathsOpen()
        {
            Area square = areas.Find(AreaIds.Square);
            GroundVector path = square.Exits.Single(exit => exit.ToAreaId == AreaIds.Garden).Position;

            Assert.DoesNotContain(square.Props, prop => prop.Kind == PropKind.Pine && prop.Position.DistanceTo(path * 1.4) < 1.2);
            Assert.True(square.Props.Count(prop => prop.Kind == PropKind.Pine) > 50);
        }
    }
}
