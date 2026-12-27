/*
КОНСПЕКТ: JS interop: изолированный модуль
- IJSRuntime.InvokeAsync<IJSObjectReference>("import", "./js/jsinterop.js") загружает ES-модуль; его функции вызываются через IJSObjectReference.
- InvokeVoidAsync — вызов без результата; InvokeAsync<T> — с результатом.
- JsonSerializer.Serialize/Deserialize — преобразование объекта в строку и обратно.
- JS можно вызывать только после первой отрисовки (OnAfterRenderAsync); при предварительном рендеринге JS недоступен.
*/
using System.Text.Json;
using RealtyWeb_Server.Utils.IService;
using Microsoft.JSInterop;

namespace RealtyWeb_Server.Utils;

/// <summary>Реализация через изолированный JS-модуль wwwroot/js/jsinterop.js (гл. 9, листинг 9.5).</summary>
public class LocalStorageService : ILocalStorageService
{
    private readonly IJSRuntime _jsRuntime;

    public LocalStorageService(IJSRuntime jsRuntime) => _jsRuntime = jsRuntime;

    private ValueTask<IJSObjectReference> Module() =>
        _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/jsinterop.js");

    public async Task<T> GetAsync<T>(string key) where T : class
    {
        var module = await Module();
        var data = await module.InvokeAsync<string>("get", key);
        return string.IsNullOrEmpty(data) ? null! : JsonSerializer.Deserialize<T>(data)!;
    }

    public async Task<string> GetStringAsync(string key)
    {
        var module = await Module();
        return await module.InvokeAsync<string>("get", key);
    }

    public async Task RemoveAsync(string key)
    {
        var module = await Module();
        await module.InvokeVoidAsync("remove", key);
    }

    public async Task SetAsync<T>(string key, T item) where T : class
    {
        var module = await Module();
        await module.InvokeVoidAsync("set", key, JsonSerializer.Serialize(item));
    }

    public async Task SetStringAsync(string key, string value)
    {
        var module = await Module();
        await module.InvokeVoidAsync("set", key, value);
    }
}
