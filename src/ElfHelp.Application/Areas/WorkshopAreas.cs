using ElfHelp.Application.Puzzles;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class WorkshopAreas
    {
        private const double ClearingRadius = 10.5;

        private static readonly GroundVector PathToCottage = new GroundVector(1.7, 8.9);
        private static readonly GroundVector PathToCouncil = new GroundVector(-4.1, 8.0);
        private static readonly GroundVector FlourLift = new GroundVector(3.2, 0.1);
        private static readonly StoryCondition SantaIsAwake = new HasFlag("santa-awake");
        private static readonly GroundVector CartStop = new GroundVector(-7.7, -1.5);

        public static Area Square() => new Area(
            AreaIds.Square,
            new RoundBoundary(ClearingRadius),
            new GroundVector(-0.7, 0.9),
            [.. SquareProps(), .. Forest.Around(ClearingRadius, PathToCottage, PathToCouncil)])
        {
            Exits =
            [
                new Exit(AreaIds.Workshop, new GroundVector(-1.2, -2.5), 1.1, new GroundVector(0, 2.5), "Go into the workshop"),
                new Exit(AreaIds.Garden, PathToCottage, 1.5, new GroundVector(-1.6, 7.0), "Walk to Mrs Claus's cottage")
                {
                    OpenWhen = new ReachedChapter(2),
                },
                new Exit(AreaIds.Council, PathToCouncil, 1.4, new GroundVector(0, 5.0), "Walk to the council fire")
                {
                    OpenWhen = new ReachedChapter(9),
                },
                new Exit(AreaIds.Bakery, FlourLift, 1.0, new GroundVector(-2.6, 1.8), "Ride down to the secret bakery")
                {
                    OpenWhen = new HasSolved(PuzzleIds.Lift),
                },
                new Exit(AreaIds.Globes, CartStop, 1.1, new GroundVector(-3.0, 4.6), "Ride to Snow Globe Village")
                {
                    OpenWhen = new HasAbility(Ability.SnowGlobe),
                },
            ],
        };

        public static Area Inside() => new Area(AreaIds.Workshop, new RoomBoundary(11, 7.6), new GroundVector(0, 2.5), [.. InsideProps()])
        {
            Exits = [new Exit(AreaIds.Square, new GroundVector(0, 3.3), 0.75, new GroundVector(-1.1, -1.2), "Go outside")],
        };

        private static IEnumerable<Prop> SquareProps() =>
        [
            new Prop(PropKind.Workshop, new GroundVector(-1.2, -5.4), 2.5),
            new Prop(PropKind.BakeryStall, new GroundVector(3.9, -2.6), 1.15, -18),
            new Prop(PropKind.Bramble, new GroundVector(2.0, -0.7), 0.75, -28),
            new Prop(PropKind.FlourSacks, new GroundVector(6.1, -2.7), 0.6, -10) { ShownWhen = new Not(new HasFlag("sacks-lifted")) },
            new Prop(PropKind.FloatingSacks, new GroundVector(6.1, -2.7), 0, -10) { ShownWhen = new HasFlag("sacks-lifted") },
            new Prop(PropKind.Pawprint, new GroundVector(5.0, -0.9), 0, 25) { ShownWhen = new HasAbility(Ability.Lantern) },
            new Prop(PropKind.FlourLift, FlourLift) { ShownWhen = new HasFlag("lift-showing") },
            new Prop(PropKind.CandyCane, new GroundVector(-2.35, -2.2), 0.2, 180),
            new Prop(PropKind.CandyCane, new GroundVector(-0.05, -2.2), 0.2),
            new Prop(PropKind.Lamp, new GroundVector(-6.0, 0.9), 0.25),
            new Prop(PropKind.Lamp, new GroundVector(4.9, 1.3), 0.25),
            new Prop(PropKind.Snowman, new GroundVector(-4.4, -1.4), 0.6, 25),
            new Prop(PropKind.Presents, new GroundVector(1.75, -3.7), 0.65, 12),
            new Prop(PropKind.Pond, new GroundVector(-5.2, 3.6)),
            new Prop(PropKind.Ribbon, new GroundVector(-5.3, 3.8), 0, 20) { ShownWhen = new HasAbility(Ability.IceSkates) },
            new Prop(PropKind.CartStop, CartStop, 0, 70) { ShownWhen = new HasAbility(Ability.SnowGlobe) },
            new Prop(PropKind.Signpost, new GroundVector(2.6, 3.2), 0.2, -12),
            new Prop(PropKind.SnowMound, new GroundVector(-2.3, 3.3), 0.5),
            new Prop(PropKind.SnowMound, new GroundVector(6.9, -0.4), 0.7, 40, 1.3),
            new Prop(PropKind.Pine, new GroundVector(-6.4, -3.6), 0.55, 10, 1.15),
            new Prop(PropKind.Pine, new GroundVector(6.6, -4.4), 0.55, 70, 1.25),
            new Prop(PropKind.Pine, new GroundVector(7.2, 3.0), 0.5, 130, 0.95),
            new Prop(PropKind.Pine, new GroundVector(-8.0, 0.6), 0.5, 200, 1.0),
        ];

        private static IEnumerable<Prop> InsideProps() =>
        [
            new Prop(PropKind.ToyMachine, new GroundVector(-3.6, -1.1), 0.95, 22, 1.15),
            new Prop(PropKind.ToyShelf, new GroundVector(-2.1, -3.45), 0.7),
            new Prop(PropKind.Fireplace, new GroundVector(0.3, -3.35), 0.95),
            new Prop(PropKind.RockingChair, new GroundVector(1.75, -2.35), 0.5, -20),
            new Prop(PropKind.Rug, new GroundVector(1.7, -0.7), 0, -8, 1.15),
            new Prop(PropKind.Armchair, new GroundVector(3.1, -1.5), 0.95, -24),
            new Prop(PropKind.SleepingSanta, new GroundVector(3.1, -1.5), 0, -24) { ShownWhen = new Not(SantaIsAwake) },
            new Prop(PropKind.Santa, new GroundVector(4.25, -0.1), 0, -40) { ShownWhen = new AllOf(SantaIsAwake, new Not(new HasFlag("sleigh-flying"))) },
            new Prop(PropKind.MrsClaus, new GroundVector(0.95, -1.2), 0.45, 15) { ShownWhen = new HasSolved(PuzzleIds.Milk) },
            new Prop(PropKind.CookiePlate, new GroundVector(1.9, -0.1), 0, 30),
            new Prop(PropKind.Crumbs, new GroundVector(2.45, 0.05)),
            new Prop(PropKind.ChristmasTree, new GroundVector(4.55, -2.8), 0.75),
            new Prop(PropKind.Workbench, new GroundVector(-4.2, 1.7), 0.9, 90),
            new Prop(PropKind.Presents, new GroundVector(4.4, 1.5), 0.7, -20),
            new Prop(PropKind.Doormat, new GroundVector(0, 3.25)),
        ];
    }
}
