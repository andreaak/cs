/*
КОНСПЕКТ: Отдельный проект ASP.NET Core Web API
- AddControllers + MapControllers; AddSwaggerGen/UseSwagger/UseSwaggerUI — описание API и страница для ручных запросов (/swagger).
- CORS: клиент WebAssembly работает на другом origin (адрес:порт), браузер блокирует такие запросы без разрешения. UseCors(AllowAnyOrigin/AllowAnyHeader/AllowAnyMethod) — для учебного проекта; в продакшене перечисляют конкретные origin.
- Общий код: репозитории и модели подключены проектами, а не копированием.
*/
using Microsoft.EntityFrameworkCore;
using Realty_Biz.Repository;
using Realty_Biz.Repository.IRepository;
using Realty_Db.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Подключение к той же базе данных, что и у RealtyWeb_Server (гл. 16)
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<INewbuildingRepository, NewbuildingRepository>();

var app = builder.Build();

// Swagger UI для проверки методов Web API (гл. 16, рис. 16.3)
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// Клиентское приложение Blazor WebAssembly работает на другом origin, поэтому нужен CORS
app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.UseAuthorization();
app.MapControllers();

app.Run();
