using ElfHelp.Application.Areas;
using ElfHelp.Application.Movement;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Play
{
    public sealed class VisitPlanner : IVisitPlanner
    {
        // In the order they line up behind the elf. The props are how each is shown before joining.
        private static readonly IReadOnlyList<(string Id, Companion Companion, PropKind[] Props)> Friends =
        [
            ("bramble", new Companion("Bramble", new GroundVector(1.2, 0.3), 1.9), [PropKind.Bramble]),
            ("waddles", new Companion("Waddles", new GroundVector(-1.2, 0.3), 2.8), [PropKind.Waddles, PropKind.SpinningWaddles]),
            ("tansy", new Companion("Tansy", new GroundVector(-0.7, 1.2), 3.6), [PropKind.Tansy]),
        ];

        private readonly IAreaCatalogue areas;

        public VisitPlanner(IAreaCatalogue areas)
        {
            this.areas = areas;
        }

        public Visit Plan(string areaId, GroundVector? arrival, StoryState state)
        {
            Area area = areas.Find(areaId);
            (string Id, Companion Companion, PropKind[] Props)[] together = [.. Friends.Where(friend => state.Companions.Contains(friend.Id))];
            PropKind[] walkingAlong = [.. together.SelectMany(friend => friend.Props)];
            Area shown = area with { Props = [.. area.Props.Where(prop => prop.IsShown(state) && !walkingAlong.Contains(prop.Kind))] };
            GroundVector start = arrival ?? shown.Start;
            return new Visit(shown, Walk(shown, start, arrival), new Party(shown, start, together.Select(friend => friend.Companion)));
        }

        // Someone arriving faces into the area; someone starting there faces us.
        private static WalkSession Walk(Area area, GroundVector start, GroundVector? arrival) => new WalkSession(
            area,
            new DirectionReader(),
            area.IsIcy ? new IcyFooting() : new FirmFooting(),
            start,
            arrival is null ? 0 : Math.Atan2(-start.X, -start.Z));
    }
}
