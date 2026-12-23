using ElfHelp.Domain;

namespace ElfHelp.Application.Play
{
    // Notices which of the things around the elf is in reach. The story comes first, then whatever is closest.
    public sealed class InteractionWatcher
    {
        private IReadOnlyList<Interaction> interactions = [];

        public Interaction? Current { get; private set; }

        public IReadOnlyList<GroundVector> Places { get; private set; } = [];

        public void Watch(IReadOnlyList<Interaction> around)
        {
            interactions = around;
            Places = [.. around.Select(interaction => interaction.Spot.Position)];
            Current = null;
        }

        // True when what is in reach has changed.
        public bool Update(GroundVector elf)
        {
            Interaction? nearest = interactions
                .Where(interaction => elf.DistanceTo(interaction.Spot.Position) <= interaction.Spot.Reach)
                .OrderByDescending(interaction => interaction.Kind == InteractionKind.Story)
                .ThenBy(interaction => elf.DistanceTo(interaction.Spot.Position))
                .FirstOrDefault();
            bool hasChanged = nearest != Current;
            Current = nearest;
            return hasChanged;
        }
    }
}
