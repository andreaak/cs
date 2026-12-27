/*
КОНСПЕКТ: Модель с внешним ключом и навигационным свойством
- [Range(min, max, ErrorMessage)] — числовой диапазон; [Required] + [RegularExpression] — обязательный формат (лот из 3 цифр).
- RegionId — внешний ключ (скалярное свойство); Region? — навигационное свойство (объект связанной записи).
- [ForeignKey("RegionId")] явно связывает навигационное свойство с полем внешнего ключа.
- Навигационное свойство заполняется только при загрузке через Include(...); иначе null.
- double/int/bool — значимые типы, nullable не нужен; DateTime? и int? — необязательные значения.
*/
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Realty_Models
{
    /// <summary>Объект недвижимости. Листинг 12.6 (+ атрибуты [Key] и [ForeignKey] из гл. 14).</summary>
    public class House
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите Номер лота")]
        [RegularExpression(@"\d{3}", ErrorMessage = "Некорректный Номер лота")]
        public string? Lot { get; set; }

        [Required(ErrorMessage = "Введите Адрес объекта")]
        public string? Address { get; set; }

        public string? Notes { get; set; }

        public bool IsExclusive { get; set; }

        public bool IsMortagege { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Введите корректную Жилую площадь")]
        public double Squeare { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Введите корректное Число комнат")]
        public int NumOfRoms { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Введите корректную Цену")]
        public double Price { get; set; }

        public string? ImageUrl { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Выберите регион")]
        public int RegionId { get; set; }

        [ForeignKey("RegionId")]
        public Region? Region { get; set; } // Навигационное поле
    }
}
