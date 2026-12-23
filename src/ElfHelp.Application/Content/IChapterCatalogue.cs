using ElfHelp.Domain.Quests;

namespace ElfHelp.Application.Content
{
    public interface IChapterCatalogue
    {
        // Null when that chapter has not been written yet.
        Chapter? Find(int number);
    }
}
