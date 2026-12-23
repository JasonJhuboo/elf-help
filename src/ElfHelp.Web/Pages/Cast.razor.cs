using ElfHelp.Web.Interop;
using Microsoft.AspNetCore.Components;

namespace ElfHelp.Web.Pages
{
    // The character viewer for graphics round 2. The address can set the first view: /cast?who=Pip&mood=Happy&angle=0.8
    public sealed partial class Cast : ComponentBase, IAsyncDisposable
    {
        private ElementReference canvas;
        private CastChoice choice = new CastChoice(CastChoice.Everyone, "Neutral", false, false, 0);

        [Inject]
        private ICastView View { get; set; } = null!;

        [SupplyParameterFromQuery]
        private string? Who { get; set; }

        [SupplyParameterFromQuery]
        private string? Mood { get; set; }

        [SupplyParameterFromQuery]
        private bool Walking { get; set; }

        [SupplyParameterFromQuery]
        private double Angle { get; set; }

        public ValueTask DisposeAsync() => View.DisposeAsync();

        protected override void OnInitialized() =>
            choice = new CastChoice(Who ?? CastChoice.Everyone, Mood ?? "Neutral", Walking, false, Angle);

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await View.StartAsync(canvas);
                await View.ShowAsync(choice);
            }
        }

        private static string TextOf(ChangeEventArgs change) => change.Value?.ToString() ?? string.Empty;

        private Task ShowAsync(CastChoice next)
        {
            choice = next;
            return View.ShowAsync(next);
        }
    }
}
