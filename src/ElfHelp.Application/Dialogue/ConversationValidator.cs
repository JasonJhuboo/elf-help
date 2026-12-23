using ElfHelp.Domain.Dialogue;

namespace ElfHelp.Application.Dialogue
{
    public sealed class ConversationValidator : IConversationValidator
    {
        public IReadOnlyList<string> Validate(Conversation conversation)
        {
            ILookup<string, DialogueNode> nodes = conversation.Nodes.ToLookup(node => node.Id);
            return
            [
                .. DuplicateIds(nodes),
                .. MissingStart(conversation, nodes),
                .. BrokenLinks(conversation, nodes),
                .. UnreachableNodes(conversation, nodes),
                .. PossibleDeadEnds(conversation),
            ];
        }

        private static IEnumerable<string> DuplicateIds(ILookup<string, DialogueNode> nodes) =>
            nodes.Where(group => group.Count() > 1).Select(group => $"Duplicate node '{group.Key}'.");

        private static IEnumerable<string> MissingStart(Conversation conversation, ILookup<string, DialogueNode> nodes) =>
            nodes.Contains(conversation.StartId) ? [] : [$"Missing start node '{conversation.StartId}'."];

        private static IEnumerable<string> BrokenLinks(Conversation conversation, ILookup<string, DialogueNode> nodes) =>
            conversation.Nodes.SelectMany(node => Links(node)
                .Where(link => !nodes.Contains(link))
                .Select(link => $"Node '{node.Id}' links to missing node '{link}'."));

        private static IEnumerable<string> UnreachableNodes(Conversation conversation, ILookup<string, DialogueNode> nodes)
        {
            HashSet<string> reached = [conversation.StartId];
            Queue<string> waiting = new Queue<string>(reached);
            while (waiting.TryDequeue(out string? id))
            {
                foreach (string link in nodes[id].SelectMany(Links).Where(reached.Add))
                {
                    waiting.Enqueue(link);
                }
            }

            return conversation.Nodes.Where(node => !reached.Contains(node.Id)).Select(node => $"Node '{node.Id}' cannot be reached.");
        }

        // Every choice hidden and nowhere else to go would end the talk by surprise.
        private static IEnumerable<string> PossibleDeadEnds(Conversation conversation) =>
            conversation.Nodes
                .Where(node => node.NextId is null && node.Choices.Count > 0 && node.Choices.All(choice => choice.Condition is not null))
                .Select(node => $"Node '{node.Id}' may offer no choices and has no next node.");

        private static IEnumerable<string> Links(DialogueNode node) =>
            node.Choices.Select(choice => choice.NextId).Append(node.NextId).OfType<string>();
    }
}
