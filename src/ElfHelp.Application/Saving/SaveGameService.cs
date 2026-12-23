using System.Text.Json;
using System.Text.Json.Serialization;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Saving
{
    public sealed class SaveGameService : ISaveGameService
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
        };

        private readonly ISaveStore store;

        public SaveGameService(ISaveStore store) => this.store = store;

        public async Task<StoryState?> LoadAsync() => Read(await store.LoadAsync());

        public Task SaveAsync(StoryState state) => store.SaveAsync(JsonSerializer.Serialize(ToSave(state), Options));

        public Task DeleteAsync() => store.DeleteAsync();

        private static StoryState? Read(string? data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                return null;
            }

            try
            {
                SaveGame? save = JsonSerializer.Deserialize<SaveGame>(data, Options);
                return save is { Version: SaveGame.CurrentVersion } && IsWhole(save) ? ToState(save) : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        // The serialiser stops null lists but not nulls inside them.
        private static bool IsWhole(SaveGame save)
        {
            string[][] lists = [save.Flags, save.Clues, save.Companions, save.SolvedPuzzles];
            return lists.All(list => list.All(item => item is not null));
        }

        private static SaveGame ToSave(StoryState state) => new SaveGame(
            SaveGame.CurrentVersion,
            state.ElfName,
            state.Chapter,
            state.KindnessPoints,
            [.. state.Flags],
            [.. state.Clues],
            [.. state.Abilities],
            [.. state.Companions],
            [.. state.SolvedPuzzles],
            state.Outfit);

        private static StoryState ToState(SaveGame save) => StoryState.NewGame(save.ElfName, save.Outfit) with
        {
            Chapter = save.Chapter,
            KindnessPoints = save.KindnessPoints,
            Flags = [.. save.Flags],
            Clues = [.. save.Clues],
            Abilities = [.. save.Abilities],
            Companions = [.. save.Companions],
            SolvedPuzzles = [.. save.SolvedPuzzles],
        };
    }
}
