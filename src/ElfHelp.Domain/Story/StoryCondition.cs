namespace ElfHelp.Domain.Story
{
    public abstract record StoryCondition
    {
        public abstract bool IsMetBy(StoryState state);
    }

    public sealed record HasFlag(string Flag) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => state.Flags.Contains(Flag);
    }

    public sealed record HasClue(string ClueId) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => state.Clues.Contains(ClueId);
    }

    public sealed record HasAbility(Ability Ability) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => state.Abilities.Contains(Ability);
    }

    public sealed record HasCompanion(string CompanionId) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => state.Companions.Contains(CompanionId);
    }

    public sealed record HasSolved(string PuzzleId) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => state.SolvedPuzzles.Contains(PuzzleId);
    }

    public sealed record KindnessAtLeast(int Points) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => state.KindnessPoints >= Points;
    }

    public sealed record ReachedChapter(int Chapter) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => state.Chapter >= Chapter;
    }

    public sealed record Not(StoryCondition Condition) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => !Condition.IsMetBy(state);
    }

    public sealed record AllOf(params StoryCondition[] Conditions) : StoryCondition
    {
        public override bool IsMetBy(StoryState state) => Conditions.All(condition => condition.IsMetBy(state));
    }
}
