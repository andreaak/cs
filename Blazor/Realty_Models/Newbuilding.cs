/*
КОНСПЕКТ: Модель для Web API и WebAssembly-клиента
- [Display(Name)] — подпись свойства для интерфейса (метки, ValidationSummary).
- Nullable значимые типы (int?, bool?) — «не заполнено» отличается от 0/false.
- Один и тот же класс подключается и к серверу (EF Core), и к API, и к клиенту WASM — общий проект моделей.
- JSON (System.Text.Json) сериализует свойства в camelCase: nameHouse, yearOfDelivery.
*/
using System.ComponentModel.DataAnnotations;

namespace Realty_Models
{
    /// <summary>Новостройка (гл. 16, листинг 16.2). В книге класс создается командой Scaffold-DbContext.</summary>
    public class Newbuilding
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Наименование ЖК")]
        public string NameHouse { get; set; } = string.Empty;

        [Display(Name = "Тип дома")]
        public string TypeHouse { get; set; } = string.Empty;

        [Display(Name = "Адрес ЖК")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Год сдачи")]
        public int? YearOfDelivery { get; set; }

        [Display(Name = "Количество квартир")]
        public int? NumOfApart { get; set; }

        [Display(Name = "Этажность")]
        public int? NumOfStoreys { get; set; }

        [Display(Name = "Есть ли парковка")]
        public bool? IsParking { get; set; }
    }
}
