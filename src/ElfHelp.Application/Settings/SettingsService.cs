using System.Text.Json;

namespace ElfHelp.Application.Settings
{
    public sealed class SettingsService : ISettingsService
    {
        private readonly ISettingsStore store;

        public SettingsService(ISettingsStore store) => this.store = store;

        public async Task<GameSettings> LoadAsync() => Read(await store.LoadAsync());

        public Task SaveAsync(GameSettings settings) => store.SaveAsync(JsonSerializer.Serialize(settings));

        public Task DeleteAsync() => store.DeleteAsync();

        private static GameSettings Read(string? data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                return new GameSettings();
            }

            try
            {
                return JsonSerializer.Deserialize<GameSettings>(data) ?? new GameSettings();
            }
            catch (JsonException)
            {
                return new GameSettings();
            }
        }
    }
}
