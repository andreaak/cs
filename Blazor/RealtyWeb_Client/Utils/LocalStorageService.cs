/*
КОНСПЕКТ: Реализация localStorage (JS-модуль jsinterop.js)
- Файл копируется из серверного проекта вместе с wwwroot/js/jsinterop.js.
- Регистрируется в Program.cs как AddScoped<ILocalStorageService, LocalStorageService>.
*/
using System.Text.Json;
using Microsoft.JSInterop;

namespace RealtyWeb_Client.Utils
{
    /// <summary>Тот же класс, что и в RealtyWeb_Server (гл. 16: файл копируется в клиентский проект вместе с wwwroot/js/jsinterop.js).</summary>
    public class LocalStorageService : ILocalStorageService
    {
        private readonly IJSRuntime _jsRuntime;

        public LocalStorageService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task<T> GetAsync<T>(string key) where T : class
        {
            var jsModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/jsinterop.js");
            var data = await jsModule.InvokeAsync<string>("get", key);
            if (string.IsNullOrEmpty(data))
            {
                return null!;
            }
            return JsonSerializer.Deserialize<T>(data)!;
        }

        public async Task<string> GetStringAsync(string key)
        {
            var jsModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/jsinterop.js");
            return await jsModule.InvokeAsync<string>("get", key);
        }

        public async Task RemoveAsync(string key)
        {
            var jsModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/jsinterop.js");
            await jsModule.InvokeVoidAsync("remove", key);
        }

        public async Task SetAsync<T>(string key, T item) where T : class
        {
            var jsModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/jsinterop.js");
            var data = JsonSerializer.Serialize(item);
            await jsModule.InvokeVoidAsync("set", key, data);
        }

        public async Task SetStringAsync(string key, string value)
        {
            var jsModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/jsinterop.js");
            await jsModule.InvokeVoidAsync("set", key, value);
        }
    }
}
