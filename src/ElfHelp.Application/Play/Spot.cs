using ElfHelp.Domain;

namespace ElfHelp.Application.Play
{
    // Somewhere the elf can do something. MarkerHeight is how high a star floats above it.
    public sealed record Spot(string AreaId, GroundVector Position, double Reach, double MarkerHeight, string Prompt);
}
