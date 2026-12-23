using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class StoryTests
    {
        private static readonly StoryState Start = StoryState.NewGame("Holly");

        [Theory]
        [InlineData("  Holly  ", "Holly")]
        [InlineData("", "Pip")]
        [InlineData(null, "Pip")]
        [InlineData("Abcdefghijklmnopqrstuvwxyz", "Abcdefghijklmnop")]
        public void NewGame_TypedName_IsTidied(string? typed, string expected)
        {
            Assert.Equal(expected, StoryState.NewGame(typed).ElfName);
        }

        [Fact]
        public void Apply_EveryKindOfEffect_MakesANewStateAndLeavesTheOldOne()
        {
            StoryState after = Start.Apply(
            [
                new SetFlag("f"),
                new FindClue("c"),
                new GainAbility(Ability.IceSkates),
                new CompanionJoins("bramble"),
                new AddKindness(),
                new AddKindness(2),
                new SolvePuzzle("p"),
                new StartChapter(2),
            ]);

            StoryCondition everything = new AllOf(
                new HasFlag("f"),
                new HasClue("c"),
                new HasAbility(Ability.IceSkates),
                new HasCompanion("bramble"),
                new KindnessAtLeast(3),
                new HasSolved("p"),
                new Not(new HasFlag("other")));
            Assert.True(everything.IsMetBy(after));
            Assert.Equal(2, after.Chapter);
            Assert.False(everything.IsMetBy(Start));
            Assert.Empty(Start.Flags);
        }

        [Fact]
        public void CurrentObjective_AsConditionsAreMet_MovesOnThenFinishes()
        {
            Quest quest = new Quest("Test",
            [
                new QuestObjective("one", "First", ObjectiveKind.Conversation, "talk", new HasFlag("one")),
                new QuestObjective("two", "Second", ObjectiveKind.Puzzle, "gears", new HasSolved("gears")),
            ]);
            StoryState halfway = Start.Apply([new SetFlag("one")]);
            StoryState done = halfway.Apply([new SolvePuzzle("gears")]);

            Assert.Equal("First", quest.CurrentObjectiveText(Start));
            Assert.Equal("Second", quest.CurrentObjectiveText(halfway));
            Assert.True(quest.IsComplete(done));
            Assert.Equal(string.Empty, quest.CurrentObjectiveText(done));
        }
    }
}
