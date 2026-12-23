using ElfHelp.Application.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ElfHelp.Web.Interop
{
    public sealed class CastView : ICastView
    {
        private readonly IJSRuntime javaScript;
        private readonly IRenderQualityPolicy qualityPolicy;
        private IJSObjectReference? module;

        public CastView(IJSRuntime javaScript, IRenderQualityPolicy qualityPolicy)
        {
            this.javaScript = javaScript;
            this.qualityPolicy = qualityPolicy;
        }

        public async Task StartAsync(ElementReference canvas)
        {
            module = await javaScript.InvokeAsync<IJSObjectReference>("import", "./js/cast-view.js");
            DeviceProfile device = await module.InvokeAsync<DeviceProfile>("deviceProfile");
            await module.InvokeVoidAsync("start", canvas, qualityPolicy.Choose(device));
        }

        public async Task ShowAsync(CastChoice choice)
        {
            if (module is not null)
            {
                await module.InvokeVoidAsync("show", choice);
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (module is not null)
            {
                await module.InvokeVoidAsync("stop");
                await module.DisposeAsync();
            }
        }
    }
}
