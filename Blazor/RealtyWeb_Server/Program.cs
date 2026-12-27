/*
КОНСПЕКТ: Точка входа Blazor Server и конвейер запросов
- WebApplication.CreateBuilder → builder.Services (регистрация сервисов) → Build() → методы app.UseXxx и app.MapXxx (конвейер middleware) → Run().
- AddRazorComponents().AddInteractiveServerComponents() — компоненты и интерактивность на сервере (SignalR); MapRazorComponents<App>().AddInteractiveServerRenderMode().
- AddDbContextFactory<AppDbContext>(UseSqlServer) — фабрика контекстов EF Core; репозитории регистрируются AddScoped<Интерфейс, Реализация>.
- Repository:Mode (Mock/Database) переключает реализации; Database:MigrateOnStartup применяет миграции при старте.
- Аутентификация: AddAuthentication(схема).AddCookie(...), AddCascadingAuthenticationState(); middleware: UseAuthentication → UseAuthorization → UseAntiforgery (порядок важен).
- UseStatusCodePagesWithRedirects("~/StatusCode/{0}") — страница для кодов ошибок; AddControllers/MapControllers — Web API.
- AddRadzenComponents() — сервисы Radzen (диалоги, уведомления, тултипы).
*/
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RealtyWeb_Server.Components;
using RealtyWeb_Server.Controllers;
using RealtyWeb_Server.Utils;
using RealtyWeb_Server.Utils.IService;
using Realty_Biz.Repository;
using Realty_Biz.Repository.IRepository;
using Realty_Db.Data;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// ---------- Blazor, интерактивный рендеринг на сервере (гл. 1) ----------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ---------- Собственные сервисы (гл. 9, 12) ----------
builder.Services.AddScoped<StateContainerService>();
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();
builder.Services.AddScoped<IFileWork, FileWork>();

// ---------- Radzen (гл. 13) ----------
builder.Services.AddRadzenComponents();

// ---------- Хранилища данных ----------
// Repository:Mode = Mock      -> фиктивные хранилища в памяти (гл. 11-13);
// Repository:Mode = Database  -> EF Core + MS SQL Server (гл. 14).
// Для Blazor используется IDbContextFactory, а не обычный AddDbContext (гл. 14, «Использование DbContextFactory»).
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
if (builder.Configuration["Repository:Mode"] == "Mock")
{
    builder.Services.AddScoped<IRegionRepository, MockRegionRepository>();
    builder.Services.AddScoped<IHouseRepository, MockHouseRepository>();
    builder.Services.AddScoped<IOwnerRepository, MockOwnerRepository>();
}
else
{
    builder.Services.AddScoped<IRegionRepository, RegionRepository>();
    builder.Services.AddScoped<IHouseRepository, HouseRepository>();
    builder.Services.AddScoped<IOwnerRepository, OwnerRepository>();
}

// ---------- Аутентификация на cookie + Web API (гл. 15) ----------
builder.Services.AddControllers();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.Cookie.Name = "realty_auth";
        options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;
        options.EventsType = typeof(RealtyWeb_Server.Controllers.CookieAuthenticationEvents);
    });
builder.Services.AddScoped<RealtyWeb_Server.Controllers.CookieAuthenticationEvents>();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Применение миграций при старте (удобно для учебного проекта; в продуктивной среде — скрипты, гл. 14 «Применение миграций»)
if (builder.Configuration.GetValue<bool>("Database:MigrateOnStartup") && builder.Configuration["Repository:Mode"] != "Mock")
{
    using var scope = app.Services.CreateScope();
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    using var db = factory.CreateDbContext();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
// Обработка отсутствующих маршрутов (гл. 6, листинг 6.1 — компонент StatusCode.razor)
app.UseStatusCodePagesWithRedirects("~/StatusCode/{0}");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
