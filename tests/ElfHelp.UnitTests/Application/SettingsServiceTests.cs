using ElfHelp.Application.Settings;

namespace ElfHelp.UnitTests.Application
{
    public sealed class SettingsServiceTests
    {
        private readonly ISettingsStore store = A.Fake<ISettingsStore>();
        private readonly SettingsService service;

        public SettingsServiceTests() => service = new SettingsService(store);

        [Theory]
        [InlineData(null)]
        [InlineData("not json")]
        [InlineData("null")]
        public async Task LoadAsync_NothingReadable_GivesDefaults(string? data)
        {
            A.CallTo(() => store.LoadAsync()).Returns(data);

            Assert.Equal(new GameSettings(), await service.LoadAsync());
        }

        [Fact]
        public async Task LoadAsync_VolumesOutOfRange_AreClamped()
        {
            A.CallTo(() => store.LoadAsync()).Returns("""{"MusicVolume":7,"EffectsVolume":-1,"Muted":true}""");

            Assert.Equal(new GameSettings { MusicVolume = 1, EffectsVolume = 0, Muted = true }, await service.LoadAsync());
        }

        [Fact]
        public void MusicVolume_NotANumber_FallsBackToDefault()
        {
            Assert.Equal(GameSettings.DefaultMusicVolume, new GameSettings { MusicVolume = double.NaN }.MusicVolume);
        }

        [Fact]
        public async Task SaveAsync_Settings_CanBeLoadedAgain()
        {
            string written = string.Empty;
            A.CallTo(() => store.SaveAsync(A<string>._)).Invokes((string data) => written = data);
            GameSettings settings = new GameSettings { MusicVolume = 0.25, Muted = true };

            await service.SaveAsync(settings);
            A.CallTo(() => store.LoadAsync()).Returns(written);

            Assert.Equal(settings, await service.LoadAsync());
        }
    }
}
