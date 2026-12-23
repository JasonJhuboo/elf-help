using ElfHelp.Application.Puzzles;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Areas
{
    internal static class PeakAreas
    {
        private const double PeakRadius = 7.6;

        private static readonly StoryCondition IsShining = new HasSolved(PuzzleIds.Reflections);
        private static readonly GroundVector WayDown = new GroundVector(-4.4, 5.8);

        public static Area Summit() => new Area(AreaIds.Peak, new RoundBoundary(PeakRadius), new GroundVector(-3.6, 5.0), [.. SummitProps()])
        {
            Exits = [new Exit(AreaIds.Globes, WayDown, 0.9, new GroundVector(5.4, -4.0), "Climb back down")],
        };

        private static IEnumerable<Prop> SummitProps() =>
        [
            new Prop(PropKind.Observatory, new GroundVector(-2.8, -3.6), 1.9, 14),
            new Prop(PropKind.HootsPost, new GroundVector(-0.2, -1.2), 0.4),
            new Prop(PropKind.Hoot, new GroundVector(-0.2, -1.2), 0, 15) { ShownWhen = new Not(new ReachedChapter(9)) },
            new Prop(PropKind.StarChart, new GroundVector(-1.7, 0.2), 0.6, 35),
            new Prop(PropKind.DullWindow, new GroundVector(3.1, -2.6), 1.15, -18) { ShownWhen = new Not(IsShining) },
            new Prop(PropKind.BrightWindow, new GroundVector(3.1, -2.6), 1.15, -18) { ShownWhen = IsShining },
            new Prop(PropKind.Aurora, new GroundVector(0, -8.5)) { ShownWhen = IsShining },
            new Prop(PropKind.LightTrail, new GroundVector(5.4, 1.4)) { ShownWhen = IsShining },
            new Prop(PropKind.PeakRocks, GroundVector.Zero),
            new Prop(PropKind.SnowPeak, new GroundVector(-16, -15), 0, 0, 1.7),
            new Prop(PropKind.SnowPeak, new GroundVector(14, -18), 0, 140, 1.8),
            new Prop(PropKind.Lamp, new GroundVector(-5.0, -0.8), 0.25),
            new Prop(PropKind.SnowMound, new GroundVector(1.6, 4.6), 0.6, 70),
        ];
    }
}
