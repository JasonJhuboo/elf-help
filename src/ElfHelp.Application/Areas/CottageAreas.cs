using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class CottageAreas
    {
        private const double GardenRadius = 9.5;

        private static readonly GroundVector PathToSquare = new GroundVector(-1.6, 8.2);
        private static readonly GroundVector PathToHarbour = new GroundVector(8.6, 2.6);

        public static Area Garden() => new Area(
            AreaIds.Garden,
            new RoundBoundary(GardenRadius),
            new GroundVector(-1.4, 6.2),
            [.. GardenProps(), .. Forest.Around(GardenRadius, PathToSquare, PathToHarbour)])
        {
            Exits =
            [
                new Exit(AreaIds.Square, PathToSquare, 1.1, new GroundVector(1.6, 7.2), "Walk back to the workshop"),
                new Exit(AreaIds.Harbour, PathToHarbour, 1.2, new GroundVector(-6.4, 3.4), "Walk down to the harbour")
                {
                    OpenWhen = new ReachedChapter(3),
                },
                new Exit(AreaIds.Cottage, new GroundVector(0.4, -1.9), 1.1, new GroundVector(0, 2.1), "Go into the cottage")
                {
                    OpenWhen = new HasFlag("ch2-knock"),
                },
            ],
        };

        public static Area Inside() => new Area(AreaIds.Cottage, new RoomBoundary(9.4, 6.6), new GroundVector(0, 2.1), [.. InsideProps()])
        {
            Exits = [new Exit(AreaIds.Garden, new GroundVector(0, 2.85), 0.7, new GroundVector(0.4, -0.7), "Go outside")],
        };

        private static IEnumerable<Prop> GardenProps() =>
        [
            new Prop(PropKind.Cottage, new GroundVector(0.4, -4.6), 2.45),
            new Prop(PropKind.Lamp, new GroundVector(-2.3, -0.9), 0.25),
            new Prop(PropKind.Fence, new GroundVector(-2.4, 2.9), 0.7),
            new Prop(PropKind.Fence, new GroundVector(1.9, 2.9), 0.7),
            new Prop(PropKind.Well, new GroundVector(5.0, -2.2), 0.8, -15),
            new Prop(PropKind.BirdTable, new GroundVector(-3.4, 0.9), 0.3, 20),
            new Prop(PropKind.Bridge, new GroundVector(-6.1, 2.9), 1.0, 90),
            new Prop(PropKind.BootPrints, new GroundVector(-4.2, 3.2), 0, 80),
            new Prop(PropKind.FlourTrail, new GroundVector(4.6, 0.6), 0, -22),
            new Prop(PropKind.SnowMound, new GroundVector(3.4, 4.9), 0.6, 60, 1.1),
            new Prop(PropKind.Pine, new GroundVector(-5.3, -3.4), 0.55, 30, 1.2),
            new Prop(PropKind.Pine, new GroundVector(6.9, -4.0), 0.55, 160, 1.1),
            new Prop(PropKind.Pine, new GroundVector(5.9, 5.0), 0.5, 80, 0.95),
        ];

        private static IEnumerable<Prop> InsideProps() =>
        [
            new Prop(PropKind.Fireplace, new GroundVector(-2.7, -2.85), 0.95),
            new Prop(PropKind.EmptyFrame, new GroundVector(-0.95, -3.18)),
            new Prop(PropKind.GlitterWindow, new GroundVector(0.75, -3.18)),
            new Prop(PropKind.Dresser, new GroundVector(2.9, -2.85), 0.85),
            new Prop(PropKind.Rug, new GroundVector(0, 0.5), 0, 6, 1.1),
            new Prop(PropKind.TeaTable, new GroundVector(0, 0.2), 0.75),
            new Prop(PropKind.TippedChair, new GroundVector(1.5, 0.75), 0.4, 35),
            new Prop(PropKind.Armchair, new GroundVector(-3.3, -0.4), 0.85, 62, 0.85),
            new Prop(PropKind.KnittingBasket, new GroundVector(-2.9, 1.0), 0.35),
            new Prop(PropKind.ChristmasTree, new GroundVector(3.7, 0.9), 0.65, 0, 0.8),
            new Prop(PropKind.Doormat, new GroundVector(0, 2.8)),
        ];
    }
}
