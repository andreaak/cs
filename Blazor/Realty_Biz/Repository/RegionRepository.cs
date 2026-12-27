/*
КОНСПЕКТ: Репозиторий на EF Core с IDbContextFactory
- Blazor Server: компонент живет столько же, сколько SignalR-соединение. Один общий DbContext на все операции небезопасен (не потокобезопасен, накапливает отслеживаемые сущности).
- IDbContextFactory<AppDbContext>.CreateDbContext() создает короткоживущий контекст на каждую операцию; using освобождает его.
- Add + SaveChangesAsync — вставка; Remove — удаление; FirstOrDefaultAsync/ToListAsync — запросы.
- Update: найти запись и _db.Entry(found).CurrentValues.SetValues(obj) — копирует значения; EF сам определит изменившиеся поля (отслеживание изменений).
- DbUpdateException (например, нарушение уникального индекса) перехватывается и превращается в понятное сообщение.
*/
using Microsoft.EntityFrameworkCore;
using Realty_Biz.Repository.IRepository;
using Realty_Db.Data;
using Realty_Models;

namespace Realty_Biz.Repository
{
    /// <summary>
    /// Репозиторий регионов на EF Core (гл. 14). Окончательный вариант с IDbContextFactory
    /// (разд. «Использование DbContextFactory»): для каждой операции создается короткоживущий контекст.
    /// </summary>
    public class RegionRepository : IRegionRepository
    {
        IDbContextFactory<AppDbContext> _factory;

        public RegionRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<Region> Create(Region obj)
        {
            using var _db = _factory.CreateDbContext();
            try
            {
                var addedObj = _db.Regions.Add(obj);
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
            var obj = await _db.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                _db.Regions.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<Region> Get(int id)
        {
            using var _db = _factory.CreateDbContext();
            var obj = await _db.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            return new Region();
        }

        public async Task<IEnumerable<Region>> GetAll()
        {
            using var _db = _factory.CreateDbContext();
            return await _db.Regions.ToListAsync();
        }

        public async Task<Region> Update(Region obj)
        {
            using var _db = _factory.CreateDbContext();
            try
            {
                if (await _db.Regions.FirstOrDefaultAsync(x => x.Id == obj.Id) is Region found)
                {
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
