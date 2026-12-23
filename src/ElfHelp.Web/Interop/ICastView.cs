using Microsoft.AspNetCore.Components;

namespace ElfHelp.Web.Interop
{
    public interface ICastView : IAsyncDisposable
    {
        Task StartAsync(ElementReference canvas);

        Task ShowAsync(CastChoice choice);
    }
}
