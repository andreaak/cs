/*
КОНСПЕКТ: Состояния сущностей и обработка ошибок индекса
- EntityState: Detached (не отслеживается), Unchanged, Added, Modified, Deleted. SaveChanges обрабатывает Added/Modified/Deleted.
- При нарушении уникального индекса (NumTitul) вставленная сущность остается в трекере со статусом Added — ее нужно перевести в Detached, иначе повторный SaveChanges повторит ошибку.
- Where(x => x.HouseId == id).ToListAsync() — выборка подчиненных записей.
*/
using Microsoft.EntityFrameworkCore;
using Realty_Biz.Repository.IRepository;
using Realty_Db.Data;
using Realty_Models;

namespace Realty_Biz.Repository
{
    /// <summary>Листинги 14.2 и 14.3. Класс OwnerRepository; при нарушении уникального индекса состояние сущности возвращается в исходное.</summary>
    public class OwnerRepository : IOwnerRepository
    {
        IDbContextFactory<AppDbContext> _factory;

        public OwnerRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<Owner> Create(Owner obj)
        {
            using var _db = _factory.CreateDbContext();
            try
            {
                obj.House = null;
                var addedObj = _db.Owners.Add(obj);
                await _db.SaveChangesAsync();
                return addedObj.Entity;
            }
            catch (DbUpdateException ex)
            {
                // Нарушен уникальный индекс IX_Owners_NumTitul: сущность не должна остаться отслеживаемой
                _db.Entry(obj).State = EntityState.Detached;
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _factory.CreateDbContext();
            var obj = await _db.Owners.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                _db.Owners.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<Owner> Get(int id)
        {
            using var _db = _factory.CreateDbContext();
            var obj = await _db.Owners.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            return new Owner();
        }

        public async Task<IEnumerable<Owner>> GetAll(int? id = null)
        {
            using var _db = _factory.CreateDbContext();
            if (id != null && id > 0)
            {
                return await _db.Owners.Where(x => x.HouseId == id).ToListAsync();
            }
            else
            {
                return await _db.Owners.ToListAsync();
            }
        }

        public async Task<Owner> Update(Owner obj)
        {
            using var _db = _factory.CreateDbContext();
            try
            {
                if (await _db.Owners.FirstOrDefaultAsync(x => x.Id == obj.Id) is Owner found)
                {
                    obj.House = null;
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
