/*
КОНСПЕКТ: Интерфейс репозитория домов
- Тот же набор CRUD-операций; Get/GetAll в EF-реализации подгружают регион через Include.
- Компоненты зависят только от интерфейса (@inject IHouseRepository), а не от конкретного класса.
*/
using Realty_Models;

namespace Realty_Biz.Repository.IRepository
{
    /// <summary>Листинг 12.1. Интерфейс IHouseRepository.</summary>
    public interface IHouseRepository
    {
        public Task<House> Create(House obj);
        public Task<House> Update(House obj);
        public Task<int> Delete(int id);
        public Task<House> Get(int id);
        public Task<IEnumerable<House>> GetAll();
    }
}
