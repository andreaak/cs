/*
КОНСПЕКТ: REST-контроллер (CRUD через HTTP-методы)
- [Route("api/[controller]")] — адрес по имени класса (api/newbuilding); [ApiController].
- GET — чтение (список, по id), POST — создание ([FromBody]), PUT — обновление, DELETE — удаление.
- Конструктор принимает INewbuildingRepository — внедрение зависимостей.
- Результат (объект, bool) сериализуется в JSON; клиент читает ReadFromJsonAsync<T>().
*/
using Microsoft.AspNetCore.Mvc;
using Realty_Biz.Repository.IRepository;
using Realty_Models;

namespace RealtyWeb_API.Controllers
{
    /// <summary>Листинг 16.4. Класс контроллера API NewbuildingController (маршрут api/newbuilding).</summary>
    [Route("api/[controller]")]
    [ApiController]
    public class NewbuildingController : ControllerBase
    {
        private readonly INewbuildingRepository _newbuilding;

        public NewbuildingController(INewbuildingRepository newbuilding)
        {
            _newbuilding = newbuilding;
        }

        [HttpGet]
        public async Task<IEnumerable<Newbuilding>> GetAll()
        {
            return await _newbuilding.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<Newbuilding> Get(int id)
        {
            return await _newbuilding.Get(id);
        }

        [HttpPost]
        public async Task<Newbuilding> AddNewbuilding([FromBody] Newbuilding newbuilding)
        {
            return await _newbuilding.Create(newbuilding);
        }

        [HttpDelete("{id}")]
        public async Task<bool> DeleteNewbuilding(int id)
        {
            var del_rows = await _newbuilding.Delete(id);
            return del_rows > 0 ? true : false;
        }

        [HttpPut("{id}")]
        public async Task<bool> UpdateNewbuilding(int id, [FromBody] Newbuilding newbuilding)
        {
            var data = await _newbuilding.Get(id);
            if (data != null && data.Id > 0)
            {
                data.NameHouse = newbuilding.NameHouse;
                data.TypeHouse = newbuilding.TypeHouse;
                data.Address = newbuilding.Address;
                data.YearOfDelivery = newbuilding.YearOfDelivery;
                data.NumOfApart = newbuilding.NumOfApart;
                data.NumOfStoreys = newbuilding.NumOfStoreys;
                data.IsParking = newbuilding.IsParking;
                await _newbuilding.Update(data);
                return true;
            }
            else
                return false;
        }
    }
}
