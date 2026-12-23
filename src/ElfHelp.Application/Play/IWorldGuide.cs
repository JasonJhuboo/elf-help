using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Play
{
    public interface IWorldGuide
    {
        Surroundings LookAround(string areaId, StoryState state, QuestObjective? objective);
    }
}
