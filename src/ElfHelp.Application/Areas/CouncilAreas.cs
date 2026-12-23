using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    // The council fire in the woods, and the bakery under Bramble's stall.
    internal static class CouncilAreas
    {
        private const double ClearingRadius = 8.5;

        private static readonly GroundVector PathToSquare = new GroundVector(0, 7.2);
        private static readonly GroundVector BakeryLift = new GroundVector(-4.5, 1.5);
        private static readonly StoryCondition SantaIsUp = new HasFlag("ch10-wake");
        private static readonly StoryCondition SleighHasGone = new HasFlag("sleigh-flying");

        public static Area Council() => new Area(
            AreaIds.Council,
            new RoundBoundary(ClearingRadius),
            new GroundVector(0, 4.6),
            [.. CouncilProps(), .. Forest.Around(ClearingRadius, PathToSquare)])
        {
            Exits = [new Exit(AreaIds.Square, PathToSquare, 1.3, new GroundVector(-2.9, 5.7), "Walk back to the workshop")],
        };

        public static Area Bakery() => new Area(AreaIds.Bakery, new RoomBoundary(11.4, 7.6), new GroundVector(-2.4, 1.9), [.. BakeryProps()])
        {
            Exits = [new Exit(AreaIds.Square, BakeryLift, 1.2, new GroundVector(1.2, 1.2), "Ride up in the flour lift")],
        };

        private static IEnumerable<Prop> CouncilProps() =>
        [
            new Prop(PropKind.CouncilFire, new GroundVector(0, -0.6), 0.9) { ShownWhen = new Not(SantaIsUp) },
            new Prop(PropKind.ClueBoard, new GroundVector(-1.9, -3.9), 0.8, 12),
            new Prop(PropKind.HootsPost, new GroundVector(0.3, -3.6), 0.4),
            new Prop(PropKind.Hoot, new GroundVector(0.3, -3.6)),
            new Prop(PropKind.LogSeat, new GroundVector(-3.2, -1.2), 0, 62),
            new Prop(PropKind.LogSeat, new GroundVector(3.2, -1.2), 0, -62),
            new Prop(PropKind.Grub, new GroundVector(-4.1, -1.7), 0.6, 55),
            new Prop(PropKind.Nub, new GroundVector(-4.3, 0.4), 0.45, 75),
            new Prop(PropKind.Flurry, new GroundVector(2.6, -3.5), 0.55, -30),
            new Prop(PropKind.Thistle, new GroundVector(4.4, -1.8), 0.6, -50) { ShownWhen = new Not(SantaIsUp) },
            new Prop(PropKind.Juniper, new GroundVector(4.5, 0.7), 0.55, -75) { ShownWhen = new Not(SantaIsUp) },
            new Prop(PropKind.Sleigh, new GroundVector(-1.2, -1.1), 1.2) { ShownWhen = new AllOf(SantaIsUp, new Not(SleighHasGone)) },
            new Prop(PropKind.ReindeerTeam, new GroundVector(1.9, -1.1), 1.2) { ShownWhen = new AllOf(SantaIsUp, new Not(SleighHasGone)) },
            new Prop(PropKind.FlyingSleigh, new GroundVector(0, -3.2)) { ShownWhen = SleighHasGone },
            new Prop(PropKind.MrsClaus, new GroundVector(-2.6, 1.3), 0.45, 40) { ShownWhen = SantaIsUp },
            new Prop(PropKind.Lamp, new GroundVector(-3.0, 3.2), 0.25),
            new Prop(PropKind.Lamp, new GroundVector(3.4, 3.0), 0.25),
            new Prop(PropKind.TurnipPile, new GroundVector(-5.6, -1.0), 0.6),
            new Prop(PropKind.Presents, new GroundVector(5.6, -0.6), 0.65, -30) { ShownWhen = SantaIsUp },
            new Prop(PropKind.SnowMound, new GroundVector(5.6, 3.2), 0.6, 30),
        ];

        private static IEnumerable<Prop> BakeryProps() =>
        [
            new Prop(PropKind.GreatOven, new GroundVector(0, -3.0), 1.35),
            new Prop(PropKind.BakingShelf, new GroundVector(-3.4, -3.35), 0.8),
            new Prop(PropKind.MixingTable, new GroundVector(-1.7, -0.5), 1.0),
            new Prop(PropKind.Rug, new GroundVector(3.0, 0.3), 0, -10),
            new Prop(PropKind.Armchair, new GroundVector(3.9, -1.5), 0.9, -24),
            new Prop(PropKind.MrsClaus, new GroundVector(2.4, -0.7), 0.45, 5) { ShownWhen = new Not(new HasSolved(Puzzles.PuzzleIds.Milk)) },
            new Prop(PropKind.FlourSacks, new GroundVector(4.8, 1.6), 0.6, -60),
            new Prop(PropKind.BakingShelf, new GroundVector(3.1, -3.35), 0.8),
            new Prop(PropKind.FlourLift, BakeryLift, 0, 90),
        ];
    }
}
