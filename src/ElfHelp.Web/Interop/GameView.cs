using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Play;
using ElfHelp.Application.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ElfHelp.Web.Interop
{
    public sealed class GameView : IGameView
    {
        private readonly IJSRuntime javaScript;
        private readonly IRenderQualityPolicy qualityPolicy;
        private IJSObjectReference? module;
        private DotNetObjectReference<GameLoop>? loopReference;

        public GameView(IJSRuntime javaScript, IRenderQualityPolicy qualityPolicy)
        {
            this.javaScript = javaScript;
            this.qualityPolicy = qualityPolicy;
        }

        public async Task StartAsync(ElementReference canvas, ElementReference touchStick, GameLoop loop)
        {
            module = await javaScript.InvokeAsync<IJSObjectReference>("import", "./js/game-view.js");
            loopReference = DotNetObjectReference.Create(loop);
            DeviceProfile device = await module.InvokeAsync<DeviceProfile>("deviceProfile");
            RenderQuality quality = qualityPolicy.Choose(device);
            await module.InvokeVoidAsync("start", canvas, touchStick, loopReference, quality);
        }

        public Task SetModeAsync(ViewMode mode) => CallAsync("setMode", mode.ToString().ToLowerInvariant());

        public Task LeaveAreaAsync() => CallAsync("leaveArea");

        public Task EnterAreaAsync(AreaView area, ElfView elf) => CallAsync("enterArea", area, elf);

        public Task ChangeSceneryAsync(AreaView area) => CallAsync("changeScenery", area);

        public Task DressAsync(ElfView elf) => CallAsync("dress", elf);

        public Task MarkAsync(Surroundings surroundings) => CallAsync(
            "mark",
            surroundings.Guide is null ? null : MarkerView.From(surroundings.Guide),
            surroundings.Interactions.Where(interaction => interaction.Kind == InteractionKind.Discovery).Select(interaction => MarkerView.From(interaction.Spot)));

        public Task LookAtAsync(Spot spot) => CallAsync("lookAt", MarkerView.From(spot));

        public Task SpeakAsync(DialogueView line) => CallAsync("speak", line.SpeakerId, line.Mood.ToString(), line.Text);

        public async ValueTask DisposeAsync()
        {
            if (module is not null)
            {
                await module.InvokeVoidAsync("stop");
                await module.DisposeAsync();
            }

            loopReference?.Dispose();
        }

        private async Task CallAsync(string function, params object?[] arguments)
        {
            if (module is not null)
            {
                await module.InvokeVoidAsync(function, arguments);
            }
        }
    }
}
