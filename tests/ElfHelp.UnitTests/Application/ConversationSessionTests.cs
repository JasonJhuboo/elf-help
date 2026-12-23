using ElfHelp.Application.Dialogue;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Story;

namespace ElfHelp.UnitTests.Application
{
    public sealed class ConversationSessionTests
    {
        private static readonly Conversation Talk = new Conversation("talk", "a",
        [
            new DialogueNode("a", new DialogueLine("{name}", Mood.Happy, "I am {name}."), "b") { Effects = [new SetFlag("met")] },
            new DialogueNode("b", new DialogueLine("Bramble", Mood.Neutral, "Well?"))
            {
                Choices =
                [
                    new DialogueChoice("Secret") { Condition = new HasFlag("secret") },
                    new DialogueChoice("Kind", "c") { Effects = [new AddKindness()] },
                ],
            },
            new DialogueNode("c", new DialogueLine("Bramble", Mood.Happy, "Thanks.")),
        ]);

        private readonly ConversationSession session = new ConversationSession(Talk, StoryState.NewGame("Holly"));

        [Fact]
        public void Current_AtTheStart_FillsInTheNameAndAppliesEffects()
        {
            Assert.Equal("Holly", session.Current?.Speaker);
            Assert.Equal("I am Holly.", session.Current?.Text);
            Assert.Contains("met", session.State.Flags);
        }

        [Fact]
        public void Advance_AtAQuestion_WaitsForAChoice()
        {
            session.Advance();
            session.Advance();

            Assert.Equal("Well?", session.Current?.Text);
            Assert.Equal(["Kind"], session.Current?.Choices);
        }

        [Fact]
        public void Choose_AnOfferedChoice_AppliesItAndFollowsIt()
        {
            session.Advance();

            session.Choose(0);

            Assert.Equal("Thanks.", session.Current?.Text);
            Assert.Equal(1, session.State.KindnessPoints);
        }

        [Fact]
        public void Advance_PastTheLastLine_EndsTheConversation()
        {
            session.Advance();
            session.Choose(0);

            session.Advance();
            session.Advance();

            Assert.Null(session.Current);
        }

        [Fact]
        public void Choose_WhenThereIsNoSuchChoice_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => session.Choose(0));
        }

        [Fact]
        public void Validate_SoundConversation_HasNoProblems()
        {
            Assert.Empty(new ConversationValidator().Validate(Talk));
        }

        [Fact]
        public void Validate_BrokenAndStrandedNodes_AreReported()
        {
            DialogueLine line = new DialogueLine("x", Mood.Neutral, "x");
            Conversation broken = new Conversation("broken", "a", [new DialogueNode("a", line, "nowhere"), new DialogueNode("lost", line)]);

            IReadOnlyList<string> problems = new ConversationValidator().Validate(broken);

            Assert.Equal(["Node 'a' links to missing node 'nowhere'.", "Node 'lost' cannot be reached."], problems);
        }

        [Fact]
        public void Validate_MissingStartDuplicatesAndDeadEnds_AreReported()
        {
            DialogueNode gated = new DialogueNode("a", new DialogueLine("x", Mood.Neutral, "x"))
            {
                Choices = [new DialogueChoice("x") { Condition = new HasFlag("x") }],
            };

            IReadOnlyList<string> problems = new ConversationValidator().Validate(new Conversation("bad", "z", [gated, gated]));

            Assert.Contains("Duplicate node 'a'.", problems);
            Assert.Contains("Missing start node 'z'.", problems);
            Assert.Contains("Node 'a' may offer no choices and has no next node.", problems);
        }
    }
}
