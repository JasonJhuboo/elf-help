using ElfHelp.Application.Puzzles;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class FairyAreas
    {
        private const double GladeRadius = 9.5;
        private const double GroveRadius = 7.2;

        private static readonly StoryCondition IsGlowing = new HasSolved(PuzzleIds.Light);
        private static readonly StoryCondition TreeIsLifted = new HasFlag("tree-lifted");
        private static readonly GroundVector PathToBay = new GroundVector(5.6, 6.4);
        private static readonly GroundVector PathToGrove = new GroundVector(1.6, -8.4);
        private static readonly GroundVector PathToRidge = new GroundVector(-8.4, -0.6);
        private static readonly GroundVector GroveWayBack = new GroundVector(0, 6.4);

        public static Area Glade() => new Area(
            AreaIds.Forest,
            new RoundBoundary(GladeRadius),
            new GroundVector(3.4, 4.2),
            [.. GladeProps(), .. Forest.Around(GladeRadius, PathToBay, PathToGrove, PathToRidge)])
        {
            Exits =
            [
                new Exit(AreaIds.Bay, PathToBay, 1.2, new GroundVector(-4.8, -4.6), "Skate back across the bay"),
                new Exit(AreaIds.Grove, PathToGrove, 1.3, new GroundVector(0, 4.4), "Follow the lights to the grove")
                {
                    OpenWhen = new HasFlag("ch4-path"),
                },
                new Exit(AreaIds.Ridge, PathToRidge, 1.2, new GroundVector(6.2, 3.8), "Climb up to the ridge")
                {
                    OpenWhen = new ReachedChapter(5),
                },
            ],
        };

        public static Area Grove() => new Area(
            AreaIds.Grove,
            new RoundBoundary(GroveRadius),
            new GroundVector(0, 4.4),
            [.. GroveProps(), .. Forest.Around(GroveRadius, GroveWayBack)])
        {
            Exits = [new Exit(AreaIds.Forest, GroveWayBack, 1.1, new GroundVector(1.4, -6.2), "Go back to the glade")],
        };

        private static IEnumerable<Prop> GladeProps() =>
        [
            new Prop(PropKind.DarkCrystal, new GroundVector(-0.6, -3.4), 0.95) { ShownWhen = new Not(IsGlowing) },
            new Prop(PropKind.LightCrystal, new GroundVector(-0.6, -3.4), 0.95) { ShownWhen = IsGlowing },
            new Prop(PropKind.FairyLights, new GroundVector(0, 0)) { ShownWhen = IsGlowing },
            new Prop(PropKind.Tansy, new GroundVector(0.9, -1.4), 0.3, 20),
            new Prop(PropKind.MirrorStone, new GroundVector(-3.6, -2.0), 0.45, 40),
            new Prop(PropKind.MirrorStone, new GroundVector(3.4, -2.4), 0.45, -35),
            new Prop(PropKind.MirrorStone, new GroundVector(-2.8, 2.6), 0.45, 110),
            new Prop(PropKind.ToadstoolHouse, new GroundVector(5.6, -4.4), 1.35, -20),
            new Prop(PropKind.ToadstoolHouse, new GroundVector(-5.2, -5.2), 1.0, 25, 0.75),
            new Prop(PropKind.GlowMushrooms, new GroundVector(3.4, 1.2), 0.5, 10),
            new Prop(PropKind.GlowMushrooms, new GroundVector(-5.8, 3.4), 0.55, 160, 1.2),
            new Prop(PropKind.GlowMushrooms, new GroundVector(-2.6, -6.6), 0.5, 70),
            new Prop(PropKind.OwlStump, new GroundVector(6.6, 1.4), 0.6),
            new Prop(PropKind.Hoot, new GroundVector(6.6, 1.4), 0, -40) { ShownWhen = new Not(new ReachedChapter(8)) },
            new Prop(PropKind.FallenTree, new GroundVector(-7.1, -0.7), 1.25, 80) { ShownWhen = new Not(TreeIsLifted) },
            new Prop(PropKind.FloatingTree, new GroundVector(-7.1, -2.4), 0, 60) { ShownWhen = TreeIsLifted },
            new Prop(PropKind.SnowTracks, new GroundVector(-4.0, 0.9), 0, 72),
            new Prop(PropKind.SnowMound, new GroundVector(1.0, 6.4), 0.6, 30),
        ];

        private static IEnumerable<Prop> GroveProps() =>
        [
            new Prop(PropKind.Moonbells, new GroundVector(0, -2.2), 1.3),
            new Prop(PropKind.FairyLights, new GroundVector(0, -0.5), 0, 40, 0.8),
            new Prop(PropKind.GlowMushrooms, new GroundVector(-3.6, -0.6), 0.6, 30, 1.3),
            new Prop(PropKind.GlowMushrooms, new GroundVector(3.7, 0.6), 0.55, 200, 1.1),
            new Prop(PropKind.StandingStone, new GroundVector(-4.6, -3.4), 0.55, 20),
            new Prop(PropKind.StandingStone, new GroundVector(-2.4, -5.2), 0.55, 80, 1.15),
            new Prop(PropKind.StandingStone, new GroundVector(2.4, -5.2), 0.55, 140),
            new Prop(PropKind.StandingStone, new GroundVector(4.7, -3.2), 0.55, 230, 1.1),
            new Prop(PropKind.ToadstoolHouse, new GroundVector(-4.8, 2.6), 0.85, 50, 0.62),
            new Prop(PropKind.SnowMound, new GroundVector(3.4, 3.8), 0.5, 70),
        ];
    }
}
