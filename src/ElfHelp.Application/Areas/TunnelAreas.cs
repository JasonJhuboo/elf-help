using ElfHelp.Application.Puzzles;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class TunnelAreas
    {
        private static readonly StoryCondition DoorIsOpen = new HasSolved(PuzzleIds.Riddles);
        private static readonly StoryCondition TrackIsMended = new HasSolved(PuzzleIds.Track);

        public static Area Tunnels() => new Area(AreaIds.Tunnels, new RoomBoundary(11, 7.4), new GroundVector(0, 2.2), [.. TunnelProps()])
        {
            Exits =
            [
                new Exit(AreaIds.Ridge, new GroundVector(0, 3.3), 0.75, new GroundVector(4.6, -3.4), "Go back outside"),
                new Exit(AreaIds.TrollHall, new GroundVector(2.6, -2.7), 0.95, new GroundVector(-2.8, 1.8), "Go through the troll door")
                {
                    OpenWhen = DoorIsOpen,
                },
            ],
        };

        public static Area Hall() => new Area(AreaIds.TrollHall, new RoomBoundary(12, 8), new GroundVector(-2.8, 1.8), [.. HallProps()])
        {
            Exits =
            [
                new Exit(AreaIds.Tunnels, new GroundVector(-3.4, 3.5), 0.8, new GroundVector(2.4, -1.2), "Go back to the tunnel"),
                new Exit(AreaIds.Globes, new GroundVector(3.6, -1.0), 1.4, new GroundVector(-5.0, 3.0), "Ride the minecart")
                {
                    OpenWhen = new ReachedChapter(7),
                },
            ],
        };

        private static IEnumerable<Prop> TunnelProps() =>
        [
            new Prop(PropKind.TrollDoor, new GroundVector(2.6, -3.5), 0.9) { ShownWhen = new Not(DoorIsOpen) },
            new Prop(PropKind.TrollDoorOpen, new GroundVector(2.6, -3.5), 0.4) { ShownWhen = DoorIsOpen },
            new Prop(PropKind.Nub, new GroundVector(0.9, -2.0), 0.45, 15) { ShownWhen = new Not(new ReachedChapter(9)) },
            new Prop(PropKind.GlowCrystals, new GroundVector(-4.6, -2.4), 0.7, 20, 1.2),
            new Prop(PropKind.GlowCrystals, new GroundVector(4.9, -0.6), 0.5, 100, 0.8),
            new Prop(PropKind.WallTorch, new GroundVector(-1.2, -3.55), 0),
            new Prop(PropKind.Stalagmites, new GroundVector(-4.4, 1.6), 0.7, 30),
            new Prop(PropKind.Stalagmites, new GroundVector(4.5, 2.2), 0.6, 200, 0.8),
            new Prop(PropKind.TurnipPile, new GroundVector(-2.6, -2.7), 0.6, -15),
            new Prop(PropKind.SledgeGrooves, new GroundVector(1.2, 0.4), 0, -14),
        ];

        private static IEnumerable<Prop> HallProps() =>
        [
            new Prop(PropKind.Bathtub, new GroundVector(-2.3, -1.6), 1.15, 14),
            new Prop(PropKind.Grub, new GroundVector(-0.5, -1.3), 0.6, 20) { ShownWhen = new Not(new ReachedChapter(9)) },
            new Prop(PropKind.Nub, new GroundVector(1.0, -2.5), 0.45, -10) { ShownWhen = new Not(new ReachedChapter(9)) },
            new Prop(PropKind.BrokenLine, new GroundVector(3.7, -1.9), 0) { ShownWhen = new Not(TrackIsMended) },
            new Prop(PropKind.MendedLine, new GroundVector(3.7, -1.9), 0) { ShownWhen = TrackIsMended },
            new Prop(PropKind.Minecart, new GroundVector(3.7, -2.2), 0.9),
            new Prop(PropKind.SockLine, new GroundVector(-1.4, -3.75), 0),
            new Prop(PropKind.WallTorch, new GroundVector(1.4, -3.85), 0),
            new Prop(PropKind.TurnipPile, new GroundVector(-4.9, -0.4), 0.6, 70),
            new Prop(PropKind.TrollTable, new GroundVector(0.9, 1.7), 0.85, -8),
            new Prop(PropKind.GlowCrystals, new GroundVector(-5.0, -3.1), 0.6, 40),
            new Prop(PropKind.Stalagmites, new GroundVector(5.1, 2.6), 0.7, 120),
        ];
    }
}
