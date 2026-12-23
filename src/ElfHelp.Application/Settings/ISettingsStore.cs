namespace ElfHelp.Application.Settings
{
    public interface ISettingsStore
    {
        // Null when nothing has been saved.
        Task<string?> LoadAsync();

        Task SaveAsync(string data);

        Task DeleteAsync();
    }
}
