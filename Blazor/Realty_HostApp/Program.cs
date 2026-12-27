/*
КОНСПЕКТ: Хостинг Blazor WebAssembly на ASP.NET Core
- UseBlazorFrameworkFiles() — отдает файлы _framework клиента; UseStaticFiles() — статические файлы wwwroot.
- MapFallbackToFile("index.html") — любой неизвестный путь возвращает index.html, а маршрутизацию дальше выполняет клиентский Router (SPA).
- Нужен пакет Microsoft.AspNetCore.Components.WebAssembly.Server и ссылка на проект клиента.
*/
// Realty_HostApp: ASP.NET Core-приложение, которое размещает (хостит) клиент Blazor WebAssembly (гл. 16,
// разд. «Размещение приложения Blazor WebAssembly»). Статические файлы клиента отдаются из сборки RealtyWeb_Client.
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.MapFallbackToFile("index.html");

app.Run();
