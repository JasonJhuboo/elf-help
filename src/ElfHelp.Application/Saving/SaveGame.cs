using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Saving
{
    // The stored shape of a story. Raise CurrentVersion when it changes in a way old saves cannot fill.
    public sealed record SaveGame(
        int Version,
        string ElfName,
        int Chapter,
        int KindnessPoints,
        string[] Flags,
        string[] Clues,
        Ability[] Abilities,
        string[] Companions,
        string[] SolvedPuzzles,
        Outfit Outfit = Outfit.Green)
    {
        public const int CurrentVersion = 1;
    }
}
