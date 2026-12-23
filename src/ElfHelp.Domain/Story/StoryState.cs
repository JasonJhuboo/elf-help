using System.Collections.Immutable;

namespace ElfHelp.Domain.Story
{
    // Everything that has happened so far. It never changes; effects make a new one.
    public sealed record StoryState
    {
        public const string DefaultElfName = "Pip";
        public const int LongestElfName = 16;

        public string ElfName { get; init; } = DefaultElfName;

        public Outfit Outfit { get; init; } = Outfit.Green;

        public int Chapter { get; init; } = 1;

        public int KindnessPoints { get; init; }

        public ImmutableHashSet<string> Flags { get; init; } = [];

        public ImmutableHashSet<string> Clues { get; init; } = [];

        public ImmutableHashSet<Ability> Abilities { get; init; } = [];

        public ImmutableHashSet<string> Companions { get; init; } = [];

        public ImmutableHashSet<string> SolvedPuzzles { get; init; } = [];

        public static StoryState NewGame(string? elfName, Outfit outfit = Outfit.Green) =>
            new StoryState { ElfName = TidyName(elfName), Outfit = outfit };

        private static string TidyName(string? elfName)
        {
            string name = (elfName ?? string.Empty).Trim();
            if (name.Length == 0)
            {
                return DefaultElfName;
            }

            return name.Length > LongestElfName ? name[..LongestElfName].TrimEnd() : name;
        }
    }
}
