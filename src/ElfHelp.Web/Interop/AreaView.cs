using ElfHelp.Application.Play;
using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Web.Interop
{
    // An area as the renderer receives it. Room is null outdoors.
    public sealed record AreaView(string Id, RoomBoundary? Room, bool IsIcy, IEnumerable<PropView> Props)
    {
        public static AreaView From(Area area) => new AreaView(area.Id, area.Boundary as RoomBoundary, area.IsIcy, area.Props.Select(PropView.From));
    }

    // How the elf looks.
    public sealed record ElfView(string Outfit, bool HasLantern, bool HasSkates)
    {
        public static ElfView From(StoryState state) => new ElfView(state.Outfit.ToString(), state.Abilities.Contains(Ability.Lantern), state.Abilities.Contains(Ability.IceSkates));
    }

    // Where a star or twinkle floats.
    public sealed record MarkerView(double X, double Z, double Height)
    {
        public static MarkerView From(Spot spot) => new MarkerView(spot.Position.X, spot.Position.Z, spot.MarkerHeight);
    }
}
