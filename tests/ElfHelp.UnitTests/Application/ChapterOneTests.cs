using ElfHelp.Application.Clues;
using ElfHelp.Application.Content;
using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.UnitTests.Application
{
    public sealed class ChapterOneTests
    {
        private readonly Chapter chapter = new ChapterCatalogue().Find(1)!;

        [Fact]
        public void Find_UnwrittenChapter_IsNull() => Assert.Null(new ChapterCatalogue().Find(99));

        [Fact]
        public void Conversations_All_AreSound()
        {
            ConversationValidator validator = new ConversationValidator();

            Assert.Empty(chapter.Conversations.SelectMany(validator.Validate));
        }

        [Fact]
        public void Conversations_LineCount_SuitsAShortChapter()
        {
            Assert.InRange(chapter.Conversations.Sum(conversation => conversation.Nodes.Count), 25, 45);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void Quest_PlayedThroughEitherWay_EndsWithTheLantern(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(choice);

            Assert.True(chapter.Quest.IsComplete(state));
            Assert.Contains(Ability.Lantern, state.Abilities);
            Assert.Contains("bramble", state.Companions);
            Assert.Contains(ClueIds.CinnamonCrumbs, state.Clues);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Fact]
        public void Objectives_Puzzles_CanAllBeCreated()
        {
            PuzzleCatalogue puzzles = new PuzzleCatalogue();
            string[] ids = [.. chapter.Quest.Objectives.Where(objective => objective.Kind == ObjectiveKind.Puzzle).Select(objective => objective.TargetId)];

            Assert.Equal(ids, ids.Select(id => puzzles.Create(id).Id));
            Assert.Throws<ArgumentException>(() => puzzles.Create("unknown"));
        }

        private StoryState PlayThrough(int choice)
        {
            StoryState state = StoryState.NewGame("Holly");
            foreach (QuestObjective objective in chapter.Quest.Objectives)
            {
                Assert.Equal(objective, chapter.Quest.CurrentObjective(state));
                state = objective.Kind == ObjectiveKind.Puzzle
                    ? state.Apply([new SolvePuzzle(objective.TargetId)])
                    : Listen(objective.TargetId, state, choice);
            }

            return state;
        }

        private StoryState Listen(string conversationId, StoryState state, int choice)
        {
            ConversationSession session = new ConversationSession(chapter.Conversation(conversationId), state);
            while (session.Current is DialogueView view)
            {
                if (view.Choices.Count > 0)
                {
                    session.Choose(choice);
                }
                else
                {
                    session.Advance();
                }
            }

            return session.State;
        }
    }
}
