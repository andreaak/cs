/*
КОНСПЕКТ: Mock-репозиторий собственников
- DateTime.Parse(строка, CultureInfo) — разбор дат в нужной культуре.
- GetAll(id): where HouseId == id возвращает подчиненные записи дома.
- Уникальность NumTitul проверяется в Create (в БД — уникальный индекс).
*/
using System.Globalization;
using Realty_Biz.Repository.IRepository;
using Realty_Models;

namespace Realty_Biz.Repository
{
    /// <summary>Листинг 13.3. Класс MockOwnerRepository.</summary>
    public class MockOwnerRepository : IOwnerRepository
    {
        private List<Owner> data;

        public MockOwnerRepository()
        {
            var ru = new CultureInfo("ru-RU");
            data = new List<Owner>()
            {
                new Owner() { Id = 1, Fio = "Иванов И.М.", StartTitul = DateTime.Parse("06.06.1988", ru),
                    TypeTitul = "Долевая собственность. 1/3 доли", NumTitul = "123-222.2", HouseId = 1 },
                new Owner() { Id = 2, Fio = "Петрова А.С.", StartTitul = DateTime.Parse("15.10.2000", ru),
                    TypeTitul = "Долевая собственность. 1/3 доли", NumTitul = "123-222.4", HouseId = 1 },
                new Owner() { Id = 3, Fio = "Петров К.П.", StartTitul = DateTime.Parse("15.12.2002", ru),
                    TypeTitul = "Долевая собственность. 1/3 доли", NumTitul = "123-222.6", HouseId = 1 }
            };
        }

        public async Task<Owner> Create(Owner obj)
        {
            await Task.Delay(500);
            if (data.Where(x => x.NumTitul?.ToUpper() == obj.NumTitul?.ToUpper()).Count() > 0) throw new Exception("Элемент уже существует в списке.");
            obj.Id = data.Count == 0 ? 1 : data.Max(p => p.Id) + 1;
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

        public async Task<Owner> Get(int id)
        {
            await Task.Delay(500);
            var obj = data.FirstOrDefault(p => p.Id == id);
            Owner owner = new Owner();
            if (obj != null)
            {
                owner.Id = obj.Id;
                owner.Fio = obj.Fio;
                owner.StartTitul = obj.StartTitul;
                owner.TypeTitul = obj.TypeTitul;
                owner.NumTitul = obj.NumTitul;
                owner.EndTitul = obj.EndTitul;
                owner.HouseId = obj.HouseId;
            }
            return owner;
        }

        public async Task<IEnumerable<Owner>> GetAll(int? id = null)
        {
            await Task.Delay(500);
            if (id != null && id > 0)
            {
                return data.Where(x => x.HouseId == id).ToList();
            }
            else
            {
                return data;
            }
        }

        public async Task<Owner> Update(Owner obj)
        {
            await Task.Delay(500);
            var objFromData = data.FirstOrDefault(p => p.Id == obj.Id);
            if (objFromData != null)
            {
                objFromData.Fio = obj.Fio;
                objFromData.StartTitul = obj.StartTitul;
                objFromData.TypeTitul = obj.TypeTitul;
                objFromData.NumTitul = obj.NumTitul;
                objFromData.EndTitul = obj.EndTitul;
                objFromData.HouseId = obj.HouseId;
                return objFromData;
            }
            return obj;
        }
    }
}
