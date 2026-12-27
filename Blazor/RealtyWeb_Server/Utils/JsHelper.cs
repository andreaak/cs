/*
КОНСПЕКТ: Методы расширения (extension methods)
- static class + this IJSRuntime js первым параметром — новые методы «добавляются» к IJSRuntime: _JS.NotyfSuccess("...").
- Скрывают имена JS-функций и порядок аргументов в одном месте.
- Доступны во всех компонентах после @using пространства имен в _Imports.razor.
*/
using Microsoft.JSInterop;

namespace RealtyWeb_Server.Utils;

/// <summary>Методы расширения для IJSRuntime — обертки над функциями из wwwroot/js/operation.js (гл. 7).</summary>
public static class JsHelper
{
    public static async ValueTask NotyfSuccess(this IJSRuntime js, string alertText)
        => await js.InvokeVoidAsync("DisplayNotyf", "success", alertText);

    public static async ValueTask NotyfError(this IJSRuntime js, string alertText)
        => await js.InvokeVoidAsync("DisplayNotyf", "error", alertText);

    public static async ValueTask SweetAlertSuccess(this IJSRuntime js, string text)
        => await js.InvokeVoidAsync("ShowSweetAlert", "success", text);

    public static async ValueTask SweetAlertError(this IJSRuntime js, string text)
        => await js.InvokeVoidAsync("ShowSweetAlert", "error", text);
}
