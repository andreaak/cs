/*
КОНСПЕКТ: Загрузка связанных данных и внешние ключи
- Include(x => x.Region) — жадная загрузка навигационного свойства (JOIN); без нее Region == null.
- Перед сохранением навигационное свойство обнуляется: связь задается внешним ключом RegionId, иначе EF попытается вставить регион.
- SetValues копирует значения в отслеживаемую сущность — обновятся только изменившиеся столбцы.
*/
using Microsoft.EntityFrameworkCore;
using Realty_Biz.Repository.IRepository;
using Realty_Db.Data;
using Realty_Models;

namespace Realty_Biz.Repository
{
    /// <summary>Листинг 14.1. Класс HouseRepository (с IDbContextFactory и обновлением через SetValues).</summary>
    public class HouseRepository : IHouseRepository
    {
        IDbContextFactory<AppDbContext> _factory;

        public HouseRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<House> Create(House obj)
        {
            using var _db = _factory.CreateDbContext();
            try
            {
                obj.Region = null; // регион задается внешним ключом RegionId
                var addedObj = _db.Houses.Add(obj);
                await _db.SaveChangesAsync();
                return addedObj.Entity;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _factory.CreateDbContext();
            var obj = await _db.Houses.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                _db.Houses.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<House> Get(int id)
        {
            using var _db = _factory.CreateDbContext();
            var obj = await _db.Houses.Include(x => x.Region).FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            return new House();
        }

        public async Task<IEnumerable<House>> GetAll()
        {
            using var _db = _factory.CreateDbContext();
            return await _db.Houses.Include(x => x.Region).ToListAsync();
        }

        public async Task<House> Update(House obj)
        {
            using var _db = _factory.CreateDbContext();
            try
            {
                if (await _db.Houses.FirstOrDefaultAsync(x => x.Id == obj.Id) is House found)
                {
                    obj.Region = null;
                    _db.Entry(found).CurrentValues.SetValues(obj);
                    await _db.SaveChangesAsync();
                }
                return obj;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
