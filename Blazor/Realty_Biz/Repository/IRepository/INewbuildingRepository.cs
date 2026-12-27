/*
КОНСПЕКТ: Интерфейс репозитория новостроек
- Используется Web API (RealtyWeb_API): контроллер получает репозиторий через конструктор (внедрение зависимостей).
*/
using Realty_Models;

namespace Realty_Biz.Repository.IRepository
{
    public interface INewbuildingRepository
    {
        public Task<Newbuilding> Create(Newbuilding obj);
        public Task<Newbuilding> Update(Newbuilding obj);
        public Task<int> Delete(int id);
        public Task<Newbuilding> Get(int id);
        public Task<IEnumerable<Newbuilding>> GetAll();
    }
}
