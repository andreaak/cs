/*
КОНСПЕКТ: Mock-репозиторий (хранилище в памяти)
- Mock — фиктивная реализация интерфейса для разработки и тестов: данные хранятся в List<T> внутри объекта.
- Task.Delay(500) имитирует задержку БД — видны индикаторы загрузки в интерфейсе.
- Create: проверка дубликата (LINQ Where/Count) и генерация Id как Max+1 (в БД Id создает сама БД).
- Get возвращает копию, чтобы правки в форме не меняли «хранилище» до нажатия Сохранить.
- Время жизни в DI: AddScoped — состояние живет в рамках соединения; AddSingleton — до остановки приложения (нужно для SSR-форм).
*/
using Realty_Biz.Repository.IRepository;
using Realty_Models;

namespace Realty_Biz.Repository
{
    /// <summary>Листинги 11.5 и 11.11. Фиктивное хранилище в памяти; задержка 500 мс имитирует работу с БД.</summary>
    public class MockRegionRepository : IRegionRepository
    {
        private List<Region> data;

        public MockRegionRepository()
        {
            data = new List<Region>()
            {
                new Region() { Id = 1, Nm = "Москва", GIBDD = "77" },
                new Region() { Id = 2, Nm = "Московская область", GIBDD = "50" },
                new Region() { Id = 3, Nm = "Санкт-Петербург", GIBDD = "78" }
            };
        }

        public async Task<Region> Create(Region obj)
        {
            await Task.Delay(500);
            if (data.Where(x => x.Nm?.ToUpper() == obj.Nm?.ToUpper()).Count() > 0) throw new Exception("Элемент уже существует в списке.");
            obj.Id = data.Max(p => p.Id) + 1;
            data.Add(obj);
            return obj;
        }

        public async Task<int> Delete(int id)
        {
            await Task.Delay(500);
            var obj = data.FirstOrDefault(p => p.Id == id);
            if (obj == null) return 0;
            return data.RemoveAll(x => x.Id == id);
        }

        public async Task<Region> Get(int id)
        {
            await Task.Delay(500);
            var obj = data.FirstOrDefault(p => p.Id == id);
            Region region = new Region();
            if (obj != null)
            {
                region.Id = obj.Id;
                region.Nm = obj.Nm;
                region.GIBDD = obj.GIBDD;
            }
            return region;
        }

        public async Task<IEnumerable<Region>> GetAll()
        {
            await Task.Delay(500);
            return data;
        }

        public async Task<Region> Update(Region obj)
        {
            await Task.Delay(500);
            var objFromData = data.FirstOrDefault(p => p.Id == obj.Id);
            if (objFromData != null)
            {
                objFromData.Nm = obj.Nm;
                objFromData.GIBDD = obj.GIBDD;
                data.Where(p => p.Id == obj.Id).ToList().ForEach(x => { x.Nm = obj.Nm; x.GIBDD = obj.GIBDD; });
                return objFromData;
            }
            return obj;
        }
    }
}
