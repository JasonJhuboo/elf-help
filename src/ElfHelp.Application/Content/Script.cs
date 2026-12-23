using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Content
{
    // Shorthand for writing chapters.
    internal static class Script
    {
        public const string Elf = "{name}";
        public const string Bramble = "Bramble";
        public const string Santa = "Santa";
        public const string Waddles = "Waddles";
        public const string Tansy = "Tansy";
        public const string Thistle = "Thistle";
        public const string Juniper = "Juniper";
        public const string Hoot = "Hoot";
        public const string Grub = "Grub";
        public const string Nub = "Nub";
        public const string Flurry = "Flurry";
        public const string MrsClaus = "Mrs Claus";
        public const string MemoryGlobe = "Snow Globe";

        public static DialogueNode Line(string id, string speaker, Mood mood, string text, string? next = null, params StoryEffect[] effects) =>
            new DialogueNode(id, new DialogueLine(speaker, mood, text), next) { Effects = effects };

        public static DialogueNode Ask(string id, string speaker, Mood mood, string text, params DialogueChoice[] choices) =>
            new DialogueNode(id, new DialogueLine(speaker, mood, text)) { Choices = choices };

        public static DialogueChoice Choice(string text, string next) => new DialogueChoice(text, next);

        public static DialogueChoice KindChoice(string text, string next) => new DialogueChoice(text, next) { Effects = [new AddKindness()] };

        // An objective met by a conversation that raises a flag of its own id.
        public static QuestObjective Talk(string conversationId, string text) =>
            new QuestObjective(conversationId, text, ObjectiveKind.Conversation, conversationId, new HasFlag(conversationId));

        public static QuestObjective Solve(string puzzleId, string text) =>
            new QuestObjective(puzzleId, text, ObjectiveKind.Puzzle, puzzleId, new HasSolved(puzzleId));
    }
}
