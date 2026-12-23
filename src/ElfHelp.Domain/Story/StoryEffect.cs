namespace ElfHelp.Domain.Story
{
    public abstract record StoryEffect
    {
        public abstract StoryState Apply(StoryState state);
    }

    public sealed record SetFlag(string Flag) : StoryEffect
    {
        public override StoryState Apply(StoryState state) => state with { Flags = state.Flags.Add(Flag) };
    }

    public sealed record FindClue(string ClueId) : StoryEffect
    {
        public override StoryState Apply(StoryState state) => state with { Clues = state.Clues.Add(ClueId) };
    }

    public sealed record GainAbility(Ability Ability) : StoryEffect
    {
        public override StoryState Apply(StoryState state) => state with { Abilities = state.Abilities.Add(Ability) };
    }

    public sealed record CompanionJoins(string CompanionId) : StoryEffect
    {
        public override StoryState Apply(StoryState state) => state with { Companions = state.Companions.Add(CompanionId) };
    }

    public sealed record AddKindness(int Points = 1) : StoryEffect
    {
        public override StoryState Apply(StoryState state) => state with { KindnessPoints = state.KindnessPoints + Points };
    }

    public sealed record SolvePuzzle(string PuzzleId) : StoryEffect
    {
        public override StoryState Apply(StoryState state) => state with { SolvedPuzzles = state.SolvedPuzzles.Add(PuzzleId) };
    }

    public sealed record StartChapter(int Chapter) : StoryEffect
    {
        public override StoryState Apply(StoryState state) => state with { Chapter = Chapter };
    }

    public static class StoryEffects
    {
        public static StoryState Apply(this StoryState state, IEnumerable<StoryEffect> effects) =>
            effects.Aggregate(state, (current, effect) => effect.Apply(current));
    }
}
