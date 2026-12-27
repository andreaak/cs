/*
КОНСПЕКТ: Entity Framework Core: контекст БД (DbContext)
- DbContext — «единица работы»: набор DbSet<T> (по одному на таблицу), отслеживание изменений, SaveChanges.
- Конструктор принимает DbContextOptions<AppDbContext> (провайдер и строка подключения задаются снаружи, в Program.cs).
- DbSet<T> Regions и др. — имена свойств определяют имена таблиц.
- OnModelCreating(ModelBuilder) — Fluent API: HasData (начальные данные в миграции), HasIndex(...).IsUnique() (уникальный индекс).
- Миграции: dotnet ef migrations add Имя → генерируется C#-код Up/Down; dotnet ef database update применяет; migrations script создает SQL-сценарий.
- Провайдер MS SQL Server: пакет Microsoft.EntityFrameworkCore.SqlServer, UseSqlServer(строка подключения).
*/
using Microsoft.EntityFrameworkCore;
using Realty_Models;

namespace Realty_Db.Data
{
    /// <summary>Контекст базы данных (гл. 14, разд. «Настройка контекста базы данных»). Провайдер — MS SQL Server.</summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Region> Regions { get; set; } = null!;
        public DbSet<House> Houses { get; set; } = null!;
        public DbSet<Owner> Owners { get; set; } = null!;
        public DbSet<Newbuilding> Newbuildings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Начальные данные справочника регионов
            modelBuilder.Entity<Region>().HasData(
                new Region() { Id = 1, Nm = "Москва", GIBDD = "77" },
                new Region() { Id = 2, Nm = "Московская область", GIBDD = "50" },
                new Region() { Id = 3, Nm = "Санкт-Петербург", GIBDD = "78" }
            );
            modelBuilder.Entity<Region>(entity =>
            {
                entity.HasIndex(e => e.GIBDD).IsUnique();
            });
            modelBuilder.Entity<House>(entity =>
            {
                entity.HasIndex(e => e.Lot).IsUnique();
            });
            modelBuilder.Entity<Owner>(entity =>
            {
                entity.HasIndex(e => e.NumTitul).IsUnique();
            });

            // Тестовые данные для домов и владельцев (те же, что в Mock-репозиториях из гл. 12–13)
            modelBuilder.Entity<House>().HasData(
                new House() { Id = 1, Lot = "111", Address = "Москва, Загорьевская ул., 10", IsExclusive = true, IsMortagege = true, NumOfRoms = 2, Squeare = 121.7d, Price = 8900000.0d, RegionId = 1, ImageUrl = "images/default.png" },
                new House() { Id = 2, Lot = "222", Address = "Московская область, Химки, ул. Московская, 5", IsExclusive = false, IsMortagege = true, NumOfRoms = 5, Squeare = 135.0d, Price = 7400000.0d, RegionId = 2, ImageUrl = "images/default.png" }
            );
            modelBuilder.Entity<Owner>().HasData(
                new Owner() { Id = 1, Fio = "Иванов И.М.", StartTitul = new DateTime(1988, 6, 6), TypeTitul = "Долевая собственность. 1/3 доли", NumTitul = "123-222.2", HouseId = 1 },
                new Owner() { Id = 2, Fio = "Петрова А.С.", StartTitul = new DateTime(2000, 10, 15), TypeTitul = "Долевая собственность. 1/3 доли", NumTitul = "123-222.4", HouseId = 1 },
                new Owner() { Id = 3, Fio = "Петров К.П.", StartTitul = new DateTime(2002, 12, 15), TypeTitul = "Долевая собственность. 1/3 доли", NumTitul = "123-222.6", HouseId = 1 }
            );

            // Таблица новостроек (в книге создается SQL-сценарием, листинг 16.1)
            modelBuilder.Entity<Newbuilding>().HasData(
                new Newbuilding() { Id = 1, NameHouse = "ЖК «Гринсайд»", TypeHouse = "Монолитно-кирпичный", Address = "Москва, ул. Зеленая, 12", YearOfDelivery = 2026, NumOfApart = 420, NumOfStoreys = 24, IsParking = true },
                new Newbuilding() { Id = 2, NameHouse = "ЖК «Северный»", TypeHouse = "Монолитный", Address = "Санкт-Петербург, Приморский пр., 7", YearOfDelivery = 2027, NumOfApart = 310, NumOfStoreys = 18, IsParking = false },
                new Newbuilding() { Id = 3, NameHouse = "ЖК «Речной»", TypeHouse = "Панельный", Address = "Московская область, Химки, наб. 3", YearOfDelivery = 2025, NumOfApart = 150, NumOfStoreys = 9, IsParking = true }
            );
        }
    }
}
