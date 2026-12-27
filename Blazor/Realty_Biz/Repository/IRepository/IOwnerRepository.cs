/*
КОНСПЕКТ: Интерфейс репозитория подчиненной таблицы
- GetAll(int? id = null) — необязательный параметр: id дома фильтрует собственников, без него возвращаются все.
- Подчиненные записи удаляются/изменяются по собственному Id, а принадлежность дому хранится в HouseId.
*/
using Realty_Models;

namespace Realty_Biz.Repository.IRepository
{
    /// <summary>Листинг 13.2. Интерфейс IOwnerRepository. GetAll(id) возвращает владельцев конкретного дома.</summary>
    public interface IOwnerRepository
    {
        public Task<Owner> Create(Owner obj);
        public Task<Owner> Update(Owner obj);
        public Task<int> Delete(int id);
        public Task<Owner> Get(int id);
        public Task<IEnumerable<Owner>> GetAll(int? id = null);
    }
}
