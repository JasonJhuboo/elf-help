using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Content
{
    public interface IDiscoveryCatalogue
    {
        // The finds the elf can make now and has not made yet.
        IReadOnlyList<Discovery> Available(StoryState state);
    }
}
