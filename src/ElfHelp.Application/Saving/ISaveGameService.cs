using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Saving
{
    public interface ISaveGameService
    {
        // Null when there is no save that can be read.
        Task<StoryState?> LoadAsync();

        Task SaveAsync(StoryState state);

        Task DeleteAsync();
    }
}
