using ElfHelp.Application.Puzzles;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class RidgeAreas
    {
        private const double RidgeRadius = 10;

        private static readonly StoryCondition StallsAreSorted = new HasSolved(PuzzleIds.Stalls);
        private static readonly StoryCondition HayIsLifted = new HasFlag("hay-lifted");
        private static readonly GroundVector PathToForest = new GroundVector(8.2, 4.4);
        private static readonly GroundVector TunnelMouth = new GroundVector(5.0, -6.6);

        public static Area Ridge() => new Area(
            AreaIds.Ridge,
            new RoundBoundary(RidgeRadius),
            new GroundVector(4.2, 3.0),
            [.. RidgeProps(), .. Forest.Around(RidgeRadius, PathToForest, TunnelMouth)])
        {
            Exits =
            [
                new Exit(AreaIds.Forest, PathToForest, 1.2, new GroundVector(-5.6, 0.9), "Go back down to the forest"),
                new Exit(AreaIds.Stables, new GroundVector(-2.4, -2.4), 1.1, new GroundVector(0, 2.2), "Go into the stables"),
                new Exit(AreaIds.Tunnels, new GroundVector(4.8, -4.7), 1.1, new GroundVector(0, 2.2), "Go into the troll tunnel")
                {
                    OpenWhen = new ReachedChapter(6),
                },
            ],
        };

        public static Area Stables() => new Area(AreaIds.Stables, new RoomBoundary(10.4, 7), new GroundVector(0, 2.2), [.. StableProps()])
        {
            Exits = [new Exit(AreaIds.Ridge, new GroundVector(0, 3.05), 0.7, new GroundVector(-2.4, -0.9), "Go outside")],
        };

        private static IEnumerable<Prop> RidgeProps() =>
        [
            new Prop(PropKind.StableBlock, new GroundVector(-2.4, -5.2), 2.5),
            new Prop(PropKind.TunnelMouth, TunnelMouth, 1.9, -8),
            new Prop(PropKind.SnowPeak, new GroundVector(-9.5, -15), 0, 0, 1.5),
            new Prop(PropKind.SnowPeak, new GroundVector(1.5, -17), 0, 70, 1.9),
            new Prop(PropKind.SnowPeak, new GroundVector(12, -14.5), 0, 160, 1.6),
            new Prop(PropKind.Haystack, new GroundVector(-6.2, 1.6), 1.0),
            new Prop(PropKind.Juniper, new GroundVector(-7.2, 3.1), 0.55, 60) { ShownWhen = new AllOf(new HasSolved(PuzzleIds.Trails), new Not(new ReachedChapter(9))) },
            new Prop(PropKind.Hoofprints, new GroundVector(1.4, 1.4)),
            new Prop(PropKind.SnowTracks, new GroundVector(5.4, -1.2), 0, 6),
            new Prop(PropKind.Trough, new GroundVector(1.7, -3.2), 0.75, 15),
            new Prop(PropKind.Fence, new GroundVector(-5.8, -2.2), 0.7, 20),
            new Prop(PropKind.Fence, new GroundVector(-0.4, 5.2), 0.7, -8),
            new Prop(PropKind.Fence, new GroundVector(1.7, 5.1), 0.7, 6),
            new Prop(PropKind.Lamp, new GroundVector(-0.2, -2.4), 0.25),
            new Prop(PropKind.Lamp, new GroundVector(3.0, -4.3), 0.25),
            new Prop(PropKind.SnowMound, new GroundVector(7.8, 0.2), 0.7, 40, 1.3),
            new Prop(PropKind.Pine, new GroundVector(8.3, -2.8), 0.55, 40, 1.2),
        ];

        private static IEnumerable<Prop> StableProps() =>
        [
            new Prop(PropKind.MuddledStalls, new GroundVector(0, -2.7), 0) { ShownWhen = new Not(StallsAreSorted) },
            new Prop(PropKind.Stalls, new GroundVector(0, -2.7), 0) { ShownWhen = StallsAreSorted },
            new Prop(PropKind.StallFront, new GroundVector(-3.6, -2.4), 1.0),
            new Prop(PropKind.StallFront, new GroundVector(-1.2, -2.4), 1.0),
            new Prop(PropKind.StallFront, new GroundVector(1.2, -2.4), 1.0),
            new Prop(PropKind.StallFront, new GroundVector(3.6, -2.4), 1.0),
            new Prop(PropKind.Thistle, new GroundVector(0.5, -0.3), 0.6, 25) { ShownWhen = new Not(new ReachedChapter(9)) },
            new Prop(PropKind.HayBale, new GroundVector(-4.1, 0.9), 0.65, 12) { ShownWhen = new Not(HayIsLifted) },
            new Prop(PropKind.FloatingHay, new GroundVector(-4.1, 0.9), 0, 12) { ShownWhen = HayIsLifted },
            new Prop(PropKind.HarnessRack, new GroundVector(4.3, 0.6), 0.6, -90),
            new Prop(PropKind.Doormat, new GroundVector(0, 3.0)),
        ];
    }
}
