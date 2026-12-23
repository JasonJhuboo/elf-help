using ElfHelp.Application.Saving;
using ElfHelp.Domain.Story;

namespace ElfHelp.UnitTests.Application
{
    public sealed class SaveGameServiceTests
    {
        private readonly ISaveStore store = A.Fake<ISaveStore>();
        private readonly SaveGameService service;

        public SaveGameServiceTests() => service = new SaveGameService(store);

        [Fact]
        public async Task LoadAsync_AfterSaving_GivesTheSameStory()
        {
            string written = string.Empty;
            A.CallTo(() => store.SaveAsync(A<string>._)).Invokes((string data) => written = data);
            StoryState state = StoryState.NewGame("Holly").Apply(
            [
                new SetFlag("f"),
                new FindClue("c"),
                new GainAbility(Ability.SnowGlobe),
                new CompanionJoins("bramble"),
                new AddKindness(2),
                new SolvePuzzle("p"),
                new StartChapter(3),
            ]);

            await service.SaveAsync(state);
            A.CallTo(() => store.LoadAsync()).Returns(written);
            StoryState loaded = (await service.LoadAsync())!;

            Assert.Equal(("Holly", 3, 2), (loaded.ElfName, loaded.Chapter, loaded.KindnessPoints));
            Assert.Equal(state.Flags, loaded.Flags);
            Assert.Equal(state.Clues, loaded.Clues);
            Assert.Equal(state.Abilities, loaded.Abilities);
            Assert.Equal(state.Companions, loaded.Companions);
            Assert.Equal(state.SolvedPuzzles, loaded.SolvedPuzzles);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("not json")]
        [InlineData("null")]
        [InlineData("[]")]
        [InlineData("{}")]
        [InlineData("""{"Version":99,"ElfName":"a","Chapter":1,"KindnessPoints":0,"Flags":[],"Clues":[],"Abilities":[],"Companions":[],"SolvedPuzzles":[]}""")]
        [InlineData("""{"Version":1,"ElfName":"a","Chapter":1,"KindnessPoints":0,"Flags":null,"Clues":[],"Abilities":[],"Companions":[],"SolvedPuzzles":[]}""")]
        [InlineData("""{"Version":1,"ElfName":"a","Chapter":1,"KindnessPoints":0,"Flags":[null],"Clues":[],"Abilities":[],"Companions":[],"SolvedPuzzles":[]}""")]
        [InlineData("""{"Version":1,"ElfName":"a","Chapter":1,"KindnessPoints":0,"Flags":[],"Clues":[],"Abilities":["Jetpack"],"Companions":[],"SolvedPuzzles":[]}""")]
        public async Task LoadAsync_MissingDamagedOrUnknownData_IsNoSave(string? data)
        {
            A.CallTo(() => store.LoadAsync()).Returns(data);

            Assert.Null(await service.LoadAsync());
        }

        [Theory]
        [InlineData(Outfit.Green)]
        [InlineData(Outfit.Purple)]
        public async Task LoadAsync_AfterSaving_KeepsTheOutfit(Outfit outfit)
        {
            string written = string.Empty;
            A.CallTo(() => store.SaveAsync(A<string>._)).Invokes((string data) => written = data);

            await service.SaveAsync(StoryState.NewGame("Holly", outfit));
            A.CallTo(() => store.LoadAsync()).Returns(written);

            Assert.Equal(outfit, (await service.LoadAsync())?.Outfit);
        }

        [Fact]
        public async Task LoadAsync_SaveFromBeforeOutfits_WearsGreen()
        {
            A.CallTo(() => store.LoadAsync()).Returns(
                """{"Version":1,"ElfName":"a","Chapter":1,"KindnessPoints":0,"Flags":[],"Clues":[],"Abilities":[],"Companions":[],"SolvedPuzzles":[]}""");

            Assert.Equal(Outfit.Green, (await service.LoadAsync())?.Outfit);
        }

        [Fact]
        public async Task DeleteAsync_Always_EmptiesTheStore()
        {
            await service.DeleteAsync();

            A.CallTo(() => store.DeleteAsync()).MustHaveHappenedOnceExactly();
        }
    }
}
