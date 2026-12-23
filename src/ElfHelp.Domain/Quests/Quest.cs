using ElfHelp.Domain.Story;

namespace ElfHelp.Domain.Quests
{
    public enum ObjectiveKind
    {
        Conversation,
        Puzzle,
    }

    // TargetId names the conversation or puzzle that moves this objective on.
    public sealed record QuestObjective(string Id, string Text, ObjectiveKind Kind, string TargetId, StoryCondition CompletedWhen);

    public sealed record Quest(string Title, IReadOnlyList<QuestObjective> Objectives)
    {
        public QuestObjective? CurrentObjective(StoryState state) =>
            Objectives.FirstOrDefault(objective => !objective.CompletedWhen.IsMetBy(state));

        public string CurrentObjectiveText(StoryState state) => CurrentObjective(state)?.Text ?? string.Empty;

        public bool IsComplete(StoryState state) => CurrentObjective(state) is null;
    }
}
