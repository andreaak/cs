# Realty — учебное решение по книге «Разработка веб-приложений с помощью Blazor»

Е. Д. Умрихин, БХВ-Петербург, 2025. Сквозной проект «агентство недвижимости» на .NET 10; проекты, имена классов, маршруты и листинги повторяют книгу. Данные хранятся в **MS SQL Server в Docker**.

## Быстрый старт

```powershell
docker compose up -d                                              # SQL Server (контейнер realty-mssql, порт 14330)
dotnet run --project RealtyWeb_Server --launch-profile https      # https://localhost:7125 — главный сайт (миграции применяются при старте)
dotnet run --project RealtyWeb_API --launch-profile https         # https://localhost:7220/swagger — Web API (гл. 16)
dotnet run --project RealtyWeb_Client --launch-profile https      # https://localhost:7200 — Blazor WebAssembly
dotnet run --project Realty_HostApp --launch-profile https        # https://localhost:7175 — тот же клиент, размещенный на ASP.NET Core
```

Вход для разделов «Регионы» и «Дома»: **admin / 123** (как в книге). В WASM-клиенте подойдет любое имя и пароль.

## SQL Server в Docker

- [docker-compose.yml](docker-compose.yml): образ `mcr.microsoft.com/mssql/server:2019-latest`, контейнер `realty-mssql`, порт **14330** (отдельный, чтобы не пересекаться с другими серверами на машине), том `realty-mssql-data` (данные сохраняются между запусками).
- Пароль SA — учебный, для локальной разработки: `Realty_Passw0rd!`. Другой пароль задайте переменной `MSSQL_SA_PASSWORD` (файл `.env`) и обновите строку подключения.
- Строка подключения (`ConnectionStrings:DefaultConnection` в `appsettings.json` сервера и API): `Server=localhost,14330;Database=Realty;User Id=sa;Password=...;TrustServerCertificate=True;`
- Остановка: `docker compose down` (данные остаются), `docker compose down -v` (с удалением данных).
- Консоль SQL: `docker exec -it realty-mssql /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "Realty_Passw0rd!" -d Realty`

### Миграции EF Core (гл. 14)

Инструмент `dotnet-ef` подключен локально (`dotnet-tools.json`):

```powershell
dotnet tool restore
dotnet tool run dotnet-ef migrations add ИмяМиграции --project Realty_Db
dotnet tool run dotnet-ef database update --project Realty_Db
dotnet tool run dotnet-ef migrations script --project Realty_Db -o realty.sql    # SQL-сценарий для продуктивной БД
```

Первая миграция — `AddTableToDatabase` (имя из книги): таблицы Regions, Houses, Owners, Newbuildings, уникальные индексы по `GIBDD`, `Lot`, `NumTitul`, начальные данные.
Режим работы сайта выбирается в `RealtyWeb_Server/appsettings.json`: `Repository:Mode` = `Database` (EF Core + SQL Server, гл. 14) или `Mock` (хранилища в памяти, гл. 11–13); `Database:MigrateOnStartup` включает применение миграций при старте.

## Проекты

| Проект | Назначение | Главы |
|---|---|---|
| `RealtyWeb_Server` | Blazor Web App (InteractiveServer), Web API входа | 1–15 |
| `Realty_Models` | Модели: Region, House, Owner, Newbuilding, Tenant/Phone (учебные) | 2, 11–13, 16 |
| `Realty_Biz` | Интерфейсы репозиториев, Mock- и EF-реализации | 11–14, 16 |
| `Realty_Db` | `AppDbContext`, миграции, SQL Server | 14 |
| `InputboxComponents` | Библиотека классов Razor (`BeautifulButton`) | 10 |
| `RealtyWeb_API` | Web API для новостроек + Swagger | 16 |
| `RealtyWeb_Client` | Blazor WebAssembly: CRUD по API, `IHttpClientFactory`, защищенные страницы | 16 |
| `Realty_HostApp` | ASP.NET Core-хост для клиента WebAssembly | 16 |

## Карта «глава → страницы сервера»

| Гл. | Страницы / файлы |
|---|---|
| 1 | `trainingBlazor/hosting`, `counter`, `weather`, `Program.cs`, `App.razor`, `Routes.razor` |
| 2 | `bindingFeature` (листинги 2.1–2.5, @bind, события, select), `bindingfeaturePart` (partial), `bindingfeatureCodeBehind` (@inherits), `showTenants` |
| 3 | `_SeparateTenant`, `_ChangeDeleteButton` (параметры, EventCallback, обратные вызовы) |
| 4 | `parent` + `_Child` (RenderFragment, @ref, ElementReference), `listTenants` + `_DataList<TItem>` |
| 5 | `_OtherChild` (атрибуты, сплаттинг), `_ChildComponent` → `_GrandChild` → `_GreatGrandChild` (каскадные параметры, в т. ч. именованные) |
| 6 | `studyingRouting` (параметры, ограничения, необязательные, query, `[SupplyParameterFromQuery]`, NavigationManager), `StatusCode.razor` |
| 7 | `workJs` (confirm, Notyf, SweetAlert2, `JsHelper`), `wwwroot/js/operation.js` |
| 8 | `eventsLifecycle`, `_LifecycleNested` |
| 9 | `testCounter` + `_StateCounter` (каскад), `testMyCounter` + `StateContainerService`, `LocalStorageService`, `jsinterop.js` |
| 10 | `InputboxComponents`, `rayons` (Virtualize: Items, ItemsProvider, Placeholder) |
| 11 | `Regions/*`: список, форма с валидацией, SSR-форма (`[SupplyParameterFromForm]`), `_RemoveConfirmation`, асинхронные репозитории |
| 12 | `Houses/HouseList`, `HouseModify` (`InputSelect`, `InputFile`, `FileWork`) |
| 13 | `HouseModify` (`RadzenHtmlEditor`), `Houses/HouseOwners` (`RadzenDataGrid`: правка, добавление, удаление, фильтр, сортировка, пагинация, `DialogService`) |
| 14 | `Realty_Db`, `Realty_Biz/Repository/*Repository.cs` (`IDbContextFactory`, отслеживание изменений) |
| 15 | `Controllers/AuthController`, `CookieAuthenticationEvents`, `Account/Login`, `wwwroot/js/auth.js`, `AuthorizeRouteView` |
| 16 | `RealtyWeb_API`, `RealtyWeb_Client` (newbuildingList, addnewbuilding, editnewbuilding, deletenewbuilding, multipleHttpClients, login, logoff), `Realty_HostApp` |
| 17 | `trainingBlazor/deployment` (IIS, nginx, автономный WASM) |

## Отличия от книги

- SQL Server запускается в Docker, а не LocalDB; для WASM-клиента используется порт API 7220 (ключ `BaseAPIUrl` в `wwwroot/appsettings.json`).
- Версии Radzen и Bootstrap новее; тема Radzen подключается компонентом `RadzenTheme`.
- Анимация загрузки — CSS-спиннер (`_LoadingSpinner`) вместо `loading.gif`.
- Режимы `InteractiveWebAssembly`/`InteractiveAuto` внутри серверного приложения (проект `.Client`) только описаны; WASM показан отдельным проектом, как в гл. 16.
- Реальные развертывания IIS/nginx не выполнялись — только инструкции.
