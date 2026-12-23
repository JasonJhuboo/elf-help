using ElfHelp.Application.Clues;
using ElfHelp.Application.Content;
using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Puzzles;
using ElfHelp.Application.Saving;
using ElfHelp.Domain.Puzzles;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Play
{
    public sealed class StoryPlayer : IStoryPlayer
    {
        private const int FirstChapter = 1;

        private readonly IChapterCatalogue chapters;
        private readonly IDiscoveryCatalogue discoveries;
        private readonly IPuzzleCatalogue puzzles;
        private readonly IClueBook clueBook;
        private readonly ISaveGameService saves;

        public StoryPlayer(
            IChapterCatalogue chapters,
            IDiscoveryCatalogue discoveries,
            IPuzzleCatalogue puzzles,
            IClueBook clueBook,
            ISaveGameService saves)
        {
            this.chapters = chapters;
            this.discoveries = discoveries;
            this.puzzles = puzzles;
            this.clueBook = clueBook;
            this.saves = saves;
            State = StoryState.NewGame(null);
            Chapter = chapters.Find(FirstChapter) ?? throw new InvalidOperationException("The story has no first chapter.");
        }

        public StoryState State { get; private set; }

        public Chapter Chapter { get; private set; }

        public QuestObjective? Objective => Chapter.Quest.CurrentObjective(State);

        public bool HasNextChapter => chapters.Find(Chapter.Number + 1) is not null;

        public async Task<bool> CanContinueAsync() => ChapterOf(await saves.LoadAsync()) is not null;

        public async Task<bool> ContinueAsync()
        {
            StoryState? saved = await saves.LoadAsync();
            Chapter? chapter = ChapterOf(saved);
            if (saved is null || chapter is null)
            {
                return false;
            }

            (State, Chapter) = (saved, chapter);
            return true;
        }

        public Task StartNewAsync(string? elfName, Outfit outfit)
        {
            State = StoryState.NewGame(elfName, outfit);
            Chapter = ChapterOf(State)!;
            return saves.SaveAsync(State);
        }

        public Task StartNextChapterAsync()
        {
            Chapter = chapters.Find(Chapter.Number + 1) ?? throw new InvalidOperationException("There is no next chapter.");
            State = State.Apply([new StartChapter(Chapter.Number)]);
            return saves.SaveAsync(State);
        }

        public IConversationSession StartDiscovery(string discoveryId) =>
            new ConversationSession(discoveries.Available(State).Single(discovery => discovery.Id == discoveryId).Conversation, State);

        public IConversationSession StartConversation() =>
            new ConversationSession(Chapter.Conversation(CurrentTarget(ObjectiveKind.Conversation)), State);

        public IPuzzle StartPuzzle() => puzzles.Create(CurrentTarget(ObjectiveKind.Puzzle));

        public Task<IReadOnlyList<string>> FinishConversationAsync(IConversationSession conversation) => MoveOnAsync(conversation.State);

        public Task<IReadOnlyList<string>> FinishPuzzleAsync(IPuzzle puzzle) =>
            puzzle.IsSolved
                ? MoveOnAsync(State.Apply([new SolvePuzzle(puzzle.Id)]))
                : throw new InvalidOperationException($"'{puzzle.Title}' has not been solved.");

        private Chapter? ChapterOf(StoryState? state) => state is null ? null : chapters.Find(state.Chapter);

        private string CurrentTarget(ObjectiveKind kind) =>
            Objective is { } objective && objective.Kind == kind
                ? objective.TargetId
                : throw new InvalidOperationException($"The story is not waiting for a {kind}.");

        private async Task<IReadOnlyList<string>> MoveOnAsync(StoryState next)
        {
            string[] gains = [.. NewClues(next), .. NewAbilities(next)];
            State = next;
            await saves.SaveAsync(State);
            return gains;
        }

        private IEnumerable<string> NewClues(StoryState next) =>
            clueBook.Found(next).Where(clue => !State.Clues.Contains(clue.Id)).Select(clue => $"New clue: {clue.Title}");

        private IEnumerable<string> NewAbilities(StoryState next) => next.Abilities.Except(State.Abilities).Select(Describe);

        private static string Describe(Ability ability) => ability switch
        {
            Ability.Lantern => "You have a lantern!",
            Ability.IceSkates => "You have ice skates!",
            Ability.FairyDust => "You have fairy dust!",
            _ => "You have a snow globe!",
        };
    }
}
