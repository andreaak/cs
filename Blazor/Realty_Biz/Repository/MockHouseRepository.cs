/*
КОНСПЕКТ: Mock-репозиторий домов
- Стартовые данные в конструкторе; уникальность по Lot проверяется в Create.
- Update копирует поля в найденный объект списка; удаление — List.RemoveAll(предикат).
*/
using Realty_Biz.Repository.IRepository;
using Realty_Models;

namespace Realty_Biz.Repository
{
    /// <summary>Листинг 12.2. Класс MockHouseRepository.</summary>
    public class MockHouseRepository : IHouseRepository
    {
        private List<House> data;

        public MockHouseRepository()
        {
            data = new List<House>()
            {
                new House() { Id = 1, Lot = "111", Address = "Москва, Загорьевская ул., 10",
                    IsExclusive = true, IsMortagege = true, NumOfRoms = 2, Squeare = 121.7d,
                    Price = 8900000.0d, RegionId = 1, ImageUrl = "images/default.png" },
                new House() { Id = 2, Lot = "222", Address = "Московская область, Химки, ул. Московская, 5",
                    IsExclusive = false, IsMortagege = true,
                    NumOfRoms = 5, Squeare = 135.0d, Price = 7400000.0d, RegionId = 2, ImageUrl = "images/default.png" }
            };
        }

        public async Task<House> Create(House obj)
        {
            await Task.Delay(500);
            if (data.Where(x => x.Lot == obj.Lot).Count() > 0) throw new Exception("Элемент уже существует в списке.");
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

        public async Task<House> Get(int id)
        {
            await Task.Delay(500);
            var obj = data.FirstOrDefault(p => p.Id == id);
            House house = new House();
            if (obj != null)
            {
                house.Id = obj.Id;
                house.Lot = obj.Lot;
                house.Address = obj.Address;
                house.Notes = obj.Notes;
                house.IsExclusive = obj.IsExclusive;
                house.IsMortagege = obj.IsMortagege;
                house.Squeare = obj.Squeare;
                house.NumOfRoms = obj.NumOfRoms;
                house.Price = obj.Price;
                house.ImageUrl = obj.ImageUrl;
                house.RegionId = obj.RegionId;
            }
            return house;
        }

        public async Task<IEnumerable<House>> GetAll()
        {
            await Task.Delay(500);
            return data;
        }

        public async Task<House> Update(House obj)
        {
            await Task.Delay(500);
            var objFromData = data.FirstOrDefault(p => p.Id == obj.Id);
            if (objFromData != null)
            {
                objFromData.Lot = obj.Lot;
                objFromData.Address = obj.Address;
                objFromData.Notes = obj.Notes;
                objFromData.IsExclusive = obj.IsExclusive;
                objFromData.IsMortagege = obj.IsMortagege;
                objFromData.Squeare = obj.Squeare;
                objFromData.NumOfRoms = obj.NumOfRoms;
                objFromData.Price = obj.Price;
                objFromData.ImageUrl = obj.ImageUrl;
                objFromData.RegionId = obj.RegionId;
                return objFromData;
            }
            return obj;
        }
    }
}
