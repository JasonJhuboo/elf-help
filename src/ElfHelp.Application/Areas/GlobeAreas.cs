using ElfHelp.Application.Puzzles;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class GlobeAreas
    {
        private const double PlazaRadius = 9;
        private const double VillageRadius = 6.6;

        private static readonly StoryCondition MemoryIsShowing = new HasFlag("memory-showing");
        private static readonly GroundVector CartStop = new GroundVector(-6.4, 3.6);
        private static readonly GroundVector PathToPeak = new GroundVector(6.6, -5.2);

        public static Area Plaza() => new Area(
            AreaIds.Globes,
            new RoundBoundary(PlazaRadius),
            new GroundVector(-5.0, 3.0),
            [.. PlazaProps(), .. Forest.Around(PlazaRadius, CartStop, PathToPeak)])
        {
            Exits =
            [
                new Exit(AreaIds.TrollHall, CartStop, 1.1, new GroundVector(3.0, 0.4), "Ride back to the trolls"),
                new Exit(AreaIds.Square, new GroundVector(-3.0, 6.4), 1.2, new GroundVector(-6.2, -1.2), "Ride home to the workshop")
                {
                    OpenWhen = new HasAbility(Ability.SnowGlobe),
                },
                new Exit(AreaIds.GlobeVillage, new GroundVector(0, -2.0), 1.3, new GroundVector(0, 4.2), "Step into the globe")
                {
                    OpenWhen = new HasSolved(PuzzleIds.Shrink),
                },
                new Exit(AreaIds.Peak, PathToPeak, 1.3, new GroundVector(-3.6, 5.0), "Climb Aurora Peak")
                {
                    OpenWhen = new ReachedChapter(8),
                },
            ],
        };

        public static Area Village() => new Area(AreaIds.GlobeVillage, new RoundBoundary(VillageRadius), new GroundVector(0, 4.2), [.. VillageProps()])
        {
            Exits = [new Exit(AreaIds.Globes, new GroundVector(0, 5.9), 0.9, new GroundVector(0, -0.4), "Step out of the globe")],
        };

        private static IEnumerable<Prop> PlazaProps() =>
        [
            new Prop(PropKind.GreatGlobe, new GroundVector(0, -4.6), 2.4),
            new Prop(PropKind.Flurry, new GroundVector(2.9, -1.3), 0.55, -20) { ShownWhen = new Not(new ReachedChapter(9)) },
            new Prop(PropKind.GlobeStand, new GroundVector(-4.0, -2.2), 0.75, 0),
            new Prop(PropKind.GlobeStand, new GroundVector(5.6, 1.0), 0.75, 120, 0.9),
            new Prop(PropKind.GlobeStand, new GroundVector(-1.0, 4.4), 0.7, 240, 0.8),
            new Prop(PropKind.PolishingCart, new GroundVector(4.6, -2.7), 0.8, -25),
            new Prop(PropKind.MushroomRing, new GroundVector(-2.3, -0.6), 0.45),
            new Prop(PropKind.CartStop, CartStop, 0, 60),
            new Prop(PropKind.CartStop, new GroundVector(-3.0, 7.0), 0, 0) { ShownWhen = new HasAbility(Ability.SnowGlobe) },
            new Prop(PropKind.Lamp, new GroundVector(3.4, 4.0), 0.25),
            new Prop(PropKind.SnowMound, new GroundVector(6.4, 4.4), 0.6, 40, 1.1),
        ];

        private static IEnumerable<Prop> VillageProps() =>
        [
            new Prop(PropKind.GlassDome, GroundVector.Zero),
            new Prop(PropKind.ClockTower, new GroundVector(0, -3.6), 1.0) { ShownWhen = new Not(MemoryIsShowing) },
            new Prop(PropKind.MemoryTower, new GroundVector(0, -3.6), 1.0) { ShownWhen = MemoryIsShowing },
            new Prop(PropKind.TinyHouse, new GroundVector(-3.4, -2.2), 1.0, 25),
            new Prop(PropKind.TinyHouse, new GroundVector(3.5, -2.0), 1.0, -28, 0.95),
            new Prop(PropKind.TinyHouse, new GroundVector(-4.7, 1.3), 0.95, 65, 0.85),
            new Prop(PropKind.TinyHouse, new GroundVector(4.8, 1.5), 0.95, -70, 0.9),
            new Prop(PropKind.GiantFlake, new GroundVector(-2.0, 2.4), 0.5, 30),
            new Prop(PropKind.GiantFlake, new GroundVector(2.6, 3.2), 0.5, 80, 0.8),
            new Prop(PropKind.CandyCane, new GroundVector(-1.5, -2.6), 0.2, 180),
            new Prop(PropKind.CandyCane, new GroundVector(1.5, -2.6), 0.2),
        ];
    }
}
