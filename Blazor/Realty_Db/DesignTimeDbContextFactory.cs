/*
КОНСПЕКТ: IDesignTimeDbContextFactory<T>
- Нужна только инструментам dotnet ef: проект — библиотека классов, точки входа и Program.cs нет, поэтому фабрика сообщает, как создать контекст при добавлении миграций.
- Строка подключения берется из переменной окружения REALTY_CONNECTION или указывает на контейнер docker-compose (localhost,14330).
- В работе приложения не участвует.
*/
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Realty_Db.Data;

namespace Realty_Db
{
    /// <summary>
    /// Нужна только инструментам `dotnet ef` (проект — библиотека классов). Строка подключения берется из переменной
    /// окружения REALTY_CONNECTION или указывает на SQL Server из docker-compose.yml.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public const string DockerConnection =
            "Server=localhost,14330;Database=Realty;User Id=sa;Password=Realty_Passw0rd!;TrustServerCertificate=True;";

        public AppDbContext CreateDbContext(string[] args)
        {
            var cs = Environment.GetEnvironmentVariable("REALTY_CONNECTION") ?? DockerConnection;
            var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs).Options;
            return new AppDbContext(options);
        }
    }
}
