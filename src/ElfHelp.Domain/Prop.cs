using ElfHelp.Domain.Story;

namespace ElfHelp.Domain
{
    // Something standing in an area. A blocking radius of zero can be walked over.
    public sealed record Prop(PropKind Kind, GroundVector Position, double BlockingRadius = 0, double TurnDegrees = 0, double Scale = 1)
    {
        private static readonly IReadOnlySet<PropKind> Characters = new HashSet<PropKind>
        {
            PropKind.Bramble, PropKind.Waddles, PropKind.SpinningWaddles, PropKind.Tansy, PropKind.Hoot, PropKind.Thistle,
            PropKind.Juniper, PropKind.Grub, PropKind.Nub, PropKind.Flurry, PropKind.Santa, PropKind.MrsClaus,
        };

        // Null shows it from the start.
        public StoryCondition? ShownWhen { get; init; }

        public bool IsSomebody => Characters.Contains(Kind);

        public bool Blocks => BlockingRadius > 0;

        public bool IsShown(StoryState state) => ShownWhen is null || ShownWhen.IsMetBy(state);
    }
}
