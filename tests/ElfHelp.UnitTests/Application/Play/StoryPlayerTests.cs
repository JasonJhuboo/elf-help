using ElfHelp.Application.Clues;
using ElfHelp.Application.Content;
using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Play;
using ElfHelp.Application.Puzzles;
using ElfHelp.Application.Saving;
using ElfHelp.Domain.Clues;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Puzzles;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using FakeItEasy;
using Xunit;

namespace ElfHelp.UnitTests.Application.Play
{
    public sealed class StoryPlayerTests
    {
        private static readonly Clue Crumbs = new Clue("crumbs", "Crumbs", "Some crumbs.", ClueCategory.Evidence);

        private readonly IChapterCatalogue chapters = A.Fake<IChapterCatalogue>();
        private readonly IDiscoveryCatalogue discoveries = A.Fake<IDiscoveryCatalogue>();
        private readonly IPuzzleCatalogue puzzles = A.Fake<IPuzzleCatalogue>();
        private readonly IClueBook clueBook = A.Fake<IClueBook>();
        private readonly ISaveGameService saves = A.Fake<ISaveGameService>();
        private readonly StoryPlayer player;

        public StoryPlayerTests()
        {
            A.CallTo(() => chapters.Find(A<int>._)).Returns(null);
            A.CallTo(() => chapters.Find(1)).Returns(TalkThenPuzzle());
            A.CallTo(() => saves.LoadAsync()).Returns(Task.FromResult<StoryState?>(null));
            A.CallTo(() => clueBook.Found(A<StoryState>._))
                .ReturnsLazily((StoryState state) => state.Clues.Contains(Crumbs.Id) ? [Crumbs] : []);
            player = new StoryPlayer(chapters, discoveries, puzzles, clueBook, saves);
        }

        [Fact]
        public async Task StartNew_SavesAFreshStoryWithTheChosenName()
        {
            await player.StartNewAsync("Holly", Outfit.Purple);

            Assert.Equal("talk", player.Objective?.Id);
            A.CallTo(() => saves.SaveAsync(A<StoryState>.That.Matches(state => state.ElfName == "Holly" && state.Outfit == Outfit.Purple))).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task Continue_WithNoSave_IsRefused()
        {
            Assert.False(await player.CanContinueAsync());
            Assert.False(await player.ContinueAsync());
        }

        [Fact]
        public async Task Continue_WithASaveFromAnUnknownChapter_IsRefused()
        {
            HasSaved(new StoryState { Chapter = 99 });

            Assert.False(await player.ContinueAsync());
        }

        [Fact]
        public async Task Continue_PicksUpWhereTheStoryWasLeft()
        {
            HasSaved(new StoryState { ElfName = "Holly", Flags = ["talked"] });

            Assert.True(await player.ContinueAsync());

            Assert.Equal("Holly", player.State.ElfName);
            Assert.Equal("puzzle", player.Objective?.Id);
        }

        [Fact]
        public async Task FinishConversation_MovesOnSavesAndAnnouncesWhatWasGained()
        {
            IConversationSession conversation = player.StartConversation();
            conversation.Advance();

            IReadOnlyList<string> gains = await player.FinishConversationAsync(conversation);

            Assert.Equal(["New clue: Crumbs", "You have a lantern!"], gains);
            Assert.Equal("puzzle", player.Objective?.Id);
            A.CallTo(() => saves.SaveAsync(player.State)).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public void Conversation_LeftPartWay_ChangesNothing()
        {
            player.StartConversation();

            Assert.Equal("talk", player.Objective?.Id);
            A.CallTo(saves).Where(call => call.Method.Name == nameof(ISaveGameService.SaveAsync)).MustNotHaveHappened();
        }

        [Fact]
        public async Task FinishPuzzle_WhenSolved_EndsTheChapter()
        {
            await ReachPuzzleAsync();

            await player.FinishPuzzleAsync(Puzzle(isSolved: true));

            Assert.Null(player.Objective);
        }

        [Fact]
        public async Task FinishPuzzle_WhenNotSolved_IsRefused()
        {
            await ReachPuzzleAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(() => player.FinishPuzzleAsync(Puzzle(isSolved: false)));
        }

        [Fact]
        public async Task StartNextChapter_MovesOnAndSaves()
        {
            A.CallTo(() => chapters.Find(2)).Returns(TalkThenPuzzle() with { Number = 2 });
            Assert.True(player.HasNextChapter);

            await player.StartNextChapterAsync();

            Assert.Equal(2, player.State.Chapter);
            Assert.Equal(2, player.Chapter.Number);
            A.CallTo(() => saves.SaveAsync(player.State)).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task StartNextChapter_AfterTheLast_IsRefused()
        {
            Assert.False(player.HasNextChapter);
            await Assert.ThrowsAsync<InvalidOperationException>(player.StartNextChapterAsync);
        }

        [Fact]
        public async Task Discovery_WhenFinished_KeepsItsClueAndLeavesTheStoryWaiting()
        {
            Conversation find = new Conversation("find", "only", [new DialogueNode("only", new DialogueLine("Pip", Mood.Happy, "Ooh")) { Effects = [new FindClue(Crumbs.Id)] }]);
            A.CallTo(() => discoveries.Available(A<StoryState>._)).Returns([new Discovery("find", new HasFlag("any"), find)]);

            IReadOnlyList<string> gains = await player.FinishConversationAsync(player.StartDiscovery("find"));

            Assert.Equal(["New clue: Crumbs"], gains);
            Assert.Equal("talk", player.Objective?.Id);
        }

        [Fact]
        public void StartPuzzle_WhileATalkIsWaiting_IsRefused()
        {
            Assert.Throws<InvalidOperationException>(() => player.StartPuzzle());
        }

        private static Chapter TalkThenPuzzle() => new Chapter(
            1,
            "Test",
            new Quest("Test",
            [
                new QuestObjective("talk", "Talk", ObjectiveKind.Conversation, "chat", new HasFlag("talked")),
                new QuestObjective("puzzle", "Solve", ObjectiveKind.Puzzle, "gears", new HasSolved("gears")),
            ]),
            [
                new Conversation("chat", "only",
                [
                    new DialogueNode("only", new DialogueLine("Bramble", Mood.Happy, "Hello"))
                    {
                        Effects = [new SetFlag("talked"), new FindClue(Crumbs.Id), new GainAbility(Ability.Lantern)],
                    },
                ]),
            ]);

        private static IPuzzle Puzzle(bool isSolved)
        {
            IPuzzle puzzle = A.Fake<IPuzzle>();
            A.CallTo(() => puzzle.Id).Returns("gears");
            A.CallTo(() => puzzle.IsSolved).Returns(isSolved);
            return puzzle;
        }

        private Task ReachPuzzleAsync() => player.FinishConversationAsync(player.StartConversation());

        private void HasSaved(StoryState state) => A.CallTo(() => saves.LoadAsync()).Returns(Task.FromResult<StoryState?>(state));
    }
}
