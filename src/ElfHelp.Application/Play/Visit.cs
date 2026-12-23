using ElfHelp.Application.Movement;
using ElfHelp.Domain;

namespace ElfHelp.Application.Play
{
    // Friends is empty while the elf walks alone.
    public sealed record FramePose(ElfPose Elf, IReadOnlyList<FriendPose> Friends);

    // The elf's time in one area, moved on once a frame.
    public sealed class Visit
    {
        private readonly IWalkSession walk;
        private readonly Party party;
        private readonly IReadOnlyList<GroundVector> people;
        private readonly InteractionWatcher watcher = new InteractionWatcher();
        private bool hasStarted;

        public Visit(Area area, IWalkSession walk, Party party)
        {
            Area = area;
            this.walk = walk;
            this.party = party;
            people = [.. area.Props.Where(prop => prop.IsSomebody).Select(prop => prop.Position)];
        }

        public Area Area { get; }

        public GroundVector ElfPosition { get; private set; }

        // What is in reach now.
        public Interaction? Current => watcher.Current;

        public void Watch(IReadOnlyList<Interaction> interactions) => watcher.Watch(interactions);

        // True when what is in reach has changed.
        public bool Advance(FrameInput input, out FramePose pose)
        {
            ElfPose elf = walk.Advance(input);
            ElfPosition = new GroundVector(elf.X, elf.Z);
            View view = new View(ElfPosition, Current?.Spot.Position, watcher.Places) { People = people };
            SettleFriends(view);
            pose = new FramePose(elf, party.Advance(view, input.ElapsedSeconds));
            return watcher.Update(ElfPosition);
        }

        private void SettleFriends(View view)
        {
            if (!hasStarted)
            {
                party.Settle(view);
                hasStarted = true;
            }
        }
    }
}
