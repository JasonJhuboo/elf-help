using ElfHelp.Application.Saving;
using ElfHelp.Application.Settings;
using Microsoft.JSInterop;

namespace ElfHelp.Web.Interop
{
    // Keeps one piece of text in the browser's local storage, on this device only.
    public sealed class BrowserStore : ISaveStore, ISettingsStore
    {
        private readonly IJSRuntime javaScript;
        private readonly string key;

        public BrowserStore(IJSRuntime javaScript, string key)
        {
            this.javaScript = javaScript;
            this.key = key;
        }

        public async Task<string?> LoadAsync() => await javaScript.InvokeAsync<string?>("localStorage.getItem", key);

        public async Task SaveAsync(string data) => await javaScript.InvokeVoidAsync("localStorage.setItem", key, data);

        public async Task DeleteAsync() => await javaScript.InvokeVoidAsync("localStorage.removeItem", key);
    }
}
