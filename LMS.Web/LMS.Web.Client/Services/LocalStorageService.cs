using Microsoft.JSInterop;

namespace LMS.Web.Client.Services
{
    // A simple interface so we can swap this out later if we want
    public interface ILocalStorageService
    {
        Task SetItemAsync(string key, string value);
        Task<string?> GetItemAsync(string key);
        Task RemoveItemAsync(string key);
    }

    public class LocalStorageService : ILocalStorageService
    {
        private readonly IJSRuntime _jsRuntime;

        public LocalStorageService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task SetItemAsync(string key, string value)
        {
            // Call the browser's built-in localStorage.setItem
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, value);
        }

        public async Task<string?> GetItemAsync(string key)
        {
            // Call the browser's built-in localStorage.getItem
            return await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", key);
        }

        public async Task RemoveItemAsync(string key)
        {
            // Call the browser's built-in localStorage.removeItem
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", key);
        }
    }
}
