/*
КОНСПЕКТ: Точка входа Blazor WebAssembly
- WebAssemblyHostBuilder.CreateDefault(args); RootComponents.Add<App>("#app") — корневой компонент монтируется в элемент #app из wwwroot/index.html; HeadOutlet — в head::after.
- Конфигурация клиента: wwwroot/appsettings.json (builder.Configuration), ключ BaseAPIUrl — адрес Web API. Секреты в клиенте хранить нельзя: файл скачивает браузер.
- HttpClient с BaseAddress; IHttpClientFactory: AddHttpClient<TClient>("имя", ...) — именованный типизированный клиент, фабрика управляет временем жизни соединений (нет утечек сокетов и устаревания DNS). Нужен пакет Microsoft.Extensions.Http.
- Авторизация: AddOptions, AddAuthorizationCore, AddCascadingAuthenticationState, AuthenticationStateProvider → свой SpecialAuthenticationStateProvider.
- Код клиента скачивается и выполняется в браузере; может быть декомпилирован.
*/
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RealtyWeb_Client;
using RealtyWeb_Client.Utils;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Адрес Web API хранится в wwwroot/appsettings.json (ключ BaseAPIUrl)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration.GetValue<string>("BaseAPIUrl") ?? builder.HostEnvironment.BaseAddress)
});

// IHttpClientFactory: типизированные клиенты с именами (гл. 16)
builder.Services.AddHttpClient<YandexService>("yandex", client =>
{
    client.BaseAddress = new Uri("https://ya.ru/");
});
builder.Services.AddHttpClient<WebApiService>("webapi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("BaseAPIUrl") ?? builder.HostEnvironment.BaseAddress);
});

builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();

// Аутентификация и авторизация на стороне клиента (гл. 16, «Создание защищенных страниц»)
builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, SpecialAuthenticationStateProvider>();

await builder.Build().RunAsync();
