using ElfHelp.Application.Puzzles;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class HarbourAreas
    {
        private const double ShoreRadius = 9.5;
        private const double WaterEdge = -1.7;
        private const double BayRadius = 9.2;

        private static readonly GroundVector PathToCottage = new GroundVector(-7.9, 4.0);
        private static readonly GroundVector PathToForest = new GroundVector(-6.2, -6.2);
        private static readonly GroundVector WayBack = new GroundVector(0, 8.3);
        private static readonly Jetty Pier = new Jetty(1.0, 1.9, -5.0);

        public static Area Shore() => new Area(
            AreaIds.Harbour,
            new ShoreBoundary(ShoreRadius, WaterEdge, Pier),
            new GroundVector(-3.6, 3.4),
            [.. ShoreProps(), .. Forest.Around(ShoreRadius, PathToCottage).Where(tree => tree.Position.Z > WaterEdge + 1)])
        {
            Exits =
            [
                new Exit(AreaIds.Garden, PathToCottage, 1.3, new GroundVector(6.6, 2.4), "Walk back to the cottage"),
                new Exit(AreaIds.Bay, new GroundVector(1.0, -4.6), 0.9, new GroundVector(0, 5.9), "Skate across the bay")
                {
                    OpenWhen = new HasAbility(Ability.IceSkates),
                },
            ],
        };

        public static Area Bay() => new Area(
            AreaIds.Bay,
            new RoundBoundary(BayRadius),
            new GroundVector(0, 5.9),
            [.. BayProps(), .. Forest.Around(BayRadius + 1.4, PathToForest, WayBack)])
        {
            IsIcy = true,
            Exits =
            [
                new Exit(AreaIds.Harbour, WayBack, 1.3, new GroundVector(1.0, -2.4), "Go back to the harbour"),
                new Exit(AreaIds.Forest, PathToForest, 1.2, new GroundVector(3.8, 4.6), "Go into the Fairy Forest")
                {
                    OpenWhen = new ReachedChapter(4),
                },
            ],
        };

        private static IEnumerable<Prop> ShoreProps() =>
        [
            new Prop(PropKind.SeaIce, new GroundVector(0, -10.2)),
            new Prop(PropKind.Jetty, new GroundVector(Pier.X, WaterEdge)),
            new Prop(PropKind.HarbourHut, new GroundVector(-4.6, -0.1), 1.5, 12),
            new Prop(PropKind.FlagMast, new GroundVector(3.6, -0.5), 0.3),
            new Prop(PropKind.FishCrates, new GroundVector(-1.5, -0.6), 0.65, 8),
            new Prop(PropKind.SecretParcel, new GroundVector(-0.75, -0.45), 0, -15),
            new Prop(PropKind.RowingBoat, new GroundVector(6.0, 1.6), 1.05, -24),
            new Prop(PropKind.Lamp, new GroundVector(-2.75, -0.95), 0.25),
            new Prop(PropKind.Lamp, new GroundVector(5.6, -0.9), 0.25),
            new Prop(PropKind.SpinningWaddles, new GroundVector(-0.9, -6.2)) { ShownWhen = new Not(new HasSolved(PuzzleIds.Slide)) },
            new Prop(PropKind.Waddles, new GroundVector(2.5, 0.2), 0.4, 10) { ShownWhen = new HasSolved(PuzzleIds.Slide) },
            new Prop(PropKind.Lighthouse, new GroundVector(5.6, -7.6), 0, 0, 0.72),
            new Prop(PropKind.Iceberg, new GroundVector(-5.6, -8.2), 0, 20, 1.3),
            new Prop(PropKind.Iceberg, new GroundVector(2.6, -9.6), 0, 130, 0.9),
            new Prop(PropKind.Iceberg, new GroundVector(-2.6, -12.6), 0, 250, 1.6),
            new Prop(PropKind.Iceberg, new GroundVector(-8.2, -4.6), 0, 70, 0.8),
            new Prop(PropKind.SnowMound, new GroundVector(3.6, 4.8), 0.6, 60, 1.1),
            new Prop(PropKind.SnowMound, new GroundVector(-2.2, 5.6), 0.5, 10),
            new Prop(PropKind.Pine, new GroundVector(7.3, 4.2), 0.55, 80, 1.1),
            new Prop(PropKind.Pine, new GroundVector(-7.9, 0.9), 0.55, 30, 1.2),
        ];

        private static IEnumerable<Prop> BayProps() =>
        [
            new Prop(PropKind.FrozenBay, GroundVector.Zero),
            new Prop(PropKind.Lighthouse, new GroundVector(3.8, -5.0), 1.2, 0, 0.8),
            new Prop(PropKind.Igloo, new GroundVector(-5.9, 1.0), 1.35, 50),
            new Prop(PropKind.Iceberg, new GroundVector(-1.8, -0.4), 0.85, 20),
            new Prop(PropKind.Iceberg, new GroundVector(2.7, 1.6), 0.7, 140, 0.8),
            new Prop(PropKind.Iceberg, new GroundVector(7.3, -1.2), 1.0, 250, 1.2),
            new Prop(PropKind.Iceberg, new GroundVector(-1.0, -7.4), 0.85, 80),
            new Prop(PropKind.FishingHole, new GroundVector(-3.4, 4.4), 0.7, 15),
            new Prop(PropKind.Receipt, new GroundVector(5.4, 3.0), 0, 20),
            new Prop(PropKind.SledgeTracks, new GroundVector(-4.4, -4.4), 0, 45),
        ];
    }
}
