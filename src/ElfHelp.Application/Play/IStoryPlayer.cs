using ElfHelp.Application.Dialogue;
using ElfHelp.Domain.Puzzles;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Play
{
    // Plays the story through and saves it after every step. A talk or puzzle left part way counts for nothing.
    public interface IStoryPlayer
    {
        StoryState State { get; }

        Chapter Chapter { get; }

        // Null once the chapter is finished.
        QuestObjective? Objective { get; }

        bool HasNextChapter { get; }

        Task<bool> CanContinueAsync();

        // False when there is no story to go back to.
        Task<bool> ContinueAsync();

        Task StartNewAsync(string? elfName, Outfit outfit);

        Task StartNextChapterAsync();

        IConversationSession StartConversation();

        IConversationSession StartDiscovery(string discoveryId);

        IPuzzle StartPuzzle();

        // Both return what the elf gained, ready to announce.
        Task<IReadOnlyList<string>> FinishConversationAsync(IConversationSession conversation);

        Task<IReadOnlyList<string>> FinishPuzzleAsync(IPuzzle puzzle);
    }
}
