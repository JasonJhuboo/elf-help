namespace ElfHelp.Application.Settings
{
    public interface ISettingsService
    {
        // Defaults when there are no settings that can be read.
        Task<GameSettings> LoadAsync();

        Task SaveAsync(GameSettings settings);

        Task DeleteAsync();
    }
}
