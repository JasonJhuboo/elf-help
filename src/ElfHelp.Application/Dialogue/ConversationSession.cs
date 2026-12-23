using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Dialogue
{
    public sealed class ConversationSession : IConversationSession
    {
        private const string NamePlaceholder = "{name}";

        private readonly IReadOnlyDictionary<string, DialogueNode> nodes;
        private DialogueNode? node;
        private IReadOnlyList<DialogueChoice> offered = [];

        public ConversationSession(Conversation conversation, StoryState state)
        {
            nodes = conversation.Nodes.ToDictionary(each => each.Id);
            State = state;
            MoveTo(conversation.StartId);
        }

        public DialogueView? Current { get; private set; }

        public StoryState State { get; private set; }

        public void Advance()
        {
            if (node is not null && offered.Count == 0)
            {
                MoveTo(node.NextId);
            }
        }

        public void Choose(int index)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, offered.Count);

            DialogueChoice choice = offered[index];
            State = State.Apply(choice.Effects);
            MoveTo(choice.NextId);
        }

        private void MoveTo(string? id)
        {
            node = id is null ? null : nodes[id];
            State = State.Apply(node?.Effects ?? []);
            offered = [.. (node?.Choices ?? []).Where(IsOnOffer)];
            Current = node is null ? null : View(node.Line);
        }

        private bool IsOnOffer(DialogueChoice choice) => choice.Condition?.IsMetBy(State) ?? true;

        private DialogueView View(DialogueLine line) =>
            new DialogueView(line.Speaker.Replace(NamePlaceholder, StoryState.DefaultElfName, StringComparison.Ordinal), Named(line.Speaker), line.Mood, Named(line.Text), [.. offered.Select(choice => Named(choice.Text))]);

        private string Named(string text) => text.Replace(NamePlaceholder, State.ElfName, StringComparison.Ordinal);
    }
}
