using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Settings;

namespace ElfHelp.Web.Interop
{
    // Tune ids match wwwroot/audio/music/music-manifest.json.
    public static class Tunes
    {
        public const string Menu = "menu";
        private static readonly IReadOnlyList<string> Chapters = ["workshop", "cottage", "harbour", "forest", "ridge", "tunnels", "globe", "aurora", "council", "bakery"];

        // Later chapters borrow the last tune until they have their own.
        public static string ForChapter(int number) => Chapters[Math.Clamp(number, 1, Chapters.Count) - 1];
    }

    // The names match EFFECTS in wwwroot/js/sounds.js.
    public enum SoundEffect
    {
        Tap,
        Place,
        Bonk,
        Clue,
        Solved,
        Fanfare,
        ChapterEnd,
        Page,
        Travel,
    }

    // Silent until the player's first tap or key press, which the browser insists on.
    public interface IGameAudio
    {
        Task StartAsync(GameSettings settings);

        Task SetVolumesAsync(GameSettings settings);

        Task PlayMusicAsync(string tune);

        Task DuckMusicAsync(bool isQuiet);

        Task MumbleAsync(DialogueView line);

        Task PlayAsync(SoundEffect effect);

        // Rings one of the moonbells, counting from 0, the lowest.
        Task RingAsync(int bell);
    }
}
