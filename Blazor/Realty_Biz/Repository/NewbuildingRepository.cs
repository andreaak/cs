/*
КОНСПЕКТ: Репозиторий для Web API
- Update: _db.Newbuildings.Update(obj) помечает весь объект как Modified (обновляются все столбцы).
- Get возвращает new Newbuilding() (Id == 0), если запись не найдена: вызывающий код проверяет Id.
*/
using Microsoft.EntityFrameworkCore;
using Realty_Biz.Repository.IRepository;
using Realty_Db.Data;
using Realty_Models;

namespace Realty_Biz.Repository
{
    /// <summary>Листинг 16.3. Класс NewbuildingRepository (используется Web API, гл. 16).</summary>
    public class NewbuildingRepository : INewbuildingRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public NewbuildingRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<Newbuilding> Create(Newbuilding obj)
        {
            using var _db = _factory.CreateDbContext();
            _db.Newbuildings.Add(obj);
            await _db.SaveChangesAsync();
            return obj;
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _factory.CreateDbContext();
            var obj = await _db.Newbuildings.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                _db.Newbuildings.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<Newbuilding> Get(int id)
        {
            using var _db = _factory.CreateDbContext();
            var obj = await _db.Newbuildings.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            return new Newbuilding();
        }

        public async Task<IEnumerable<Newbuilding>> GetAll()
        {
            using var _db = _factory.CreateDbContext();
            return await _db.Newbuildings.ToListAsync();
        }

        public async Task<Newbuilding> Update(Newbuilding obj)
        {
            using var _db = _factory.CreateDbContext();
            _db.Newbuildings.Update(obj);
            await _db.SaveChangesAsync();
            return obj;
        }
    }
}
