namespace ElfHelp.Application.Saving
{
    // Keeps one piece of save text, for example in the browser's local storage.
    public interface ISaveStore
    {
        // Null when nothing has been saved.
        Task<string?> LoadAsync();

        Task SaveAsync(string data);

        Task DeleteAsync();
    }
}
