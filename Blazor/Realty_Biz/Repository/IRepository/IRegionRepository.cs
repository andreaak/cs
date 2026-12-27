/*
КОНСПЕКТ: Паттерн «Репозиторий» (интерфейс)
- Репозиторий — слой-абстракция над хранилищем: интерфейс CRUD-операций скрывает, где лежат данные (память, SQL Server).
- Операции: Create, Update, Delete (возвращает число удаленных строк), Get (одна запись), GetAll (список).
- Методы асинхронные: Task<T>; вызывающий код использует await, интерфейс пользователя не блокируется.
- Реализации подменяются регистрацией в контейнере зависимостей (AddScoped<IRegionRepository, ...>) без изменения компонентов.
*/
using Realty_Models;

namespace Realty_Biz.Repository.IRepository
{
    /// <summary>Листинг 11.10. Описание интерфейса IRegionRepository с асинхронными операциями.</summary>
    public interface IRegionRepository
    {
        public Task<Region> Create(Region obj);
        public Task<Region> Update(Region obj);
        public Task<int> Delete(int id);
        public Task<Region> Get(int id);
        public Task<IEnumerable<Region>> GetAll();
    }
}
