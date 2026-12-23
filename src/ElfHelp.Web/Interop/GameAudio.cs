using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Settings;
using Microsoft.JSInterop;

namespace ElfHelp.Web.Interop
{
    public sealed class GameAudio : IGameAudio
    {
        private readonly IJSRuntime javaScript;
        private IJSObjectReference? module;

        public GameAudio(IJSRuntime javaScript)
        {
            this.javaScript = javaScript;
        }

        public Task StartAsync(GameSettings settings) => CallAsync("start", settings);

        public Task SetVolumesAsync(GameSettings settings) => CallAsync("setVolumes", settings);

        public Task PlayMusicAsync(string tune) => CallAsync("playMusic", tune);

        public Task DuckMusicAsync(bool isQuiet) => CallAsync("duck", isQuiet);

        public Task MumbleAsync(DialogueView line) => CallAsync("mumble", line.SpeakerId, line.Text, line.Mood.ToString());

        public Task PlayAsync(SoundEffect effect) => CallAsync("effect", effect.ToString().ToLowerInvariant());

        public Task RingAsync(int bell) => CallAsync("ring", bell);

        private async Task CallAsync(string function, params object?[] arguments)
        {
            module ??= await javaScript.InvokeAsync<IJSObjectReference>("import", "./js/audio.js");
            await module.InvokeVoidAsync(function, arguments);
        }
    }
}
