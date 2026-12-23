using ElfHelp.Domain.Story;

namespace ElfHelp.Domain
{
    // A way from one area to another. A null OpenWhen is always open.
    public sealed record Exit(string ToAreaId, GroundVector Position, double Reach, GroundVector Arrival, string Prompt)
    {
        public StoryCondition? OpenWhen { get; init; }

        public bool IsOpen(StoryState state) => OpenWhen?.IsMetBy(state) ?? true;
    }
}
