/*
КОНСПЕКТ: Модель данных + аннотации валидации (System.ComponentModel.DataAnnotations)
- Модель (POCO) — обычный класс со свойствами; по нему строятся форма, валидация и таблица БД (EF Core).
- [Key] — первичный ключ. [Required(ErrorMessage)] — поле обязательно. [RegularExpression(шаблон)] — значение должно соответствовать regex.
- string? — nullable reference type: строка может быть null; без ? компилятор требует значение.
- Атрибуты проверяются компонентом DataAnnotationsValidator внутри EditForm; текст ошибки выводит ValidationMessage/ValidationSummary.
- Те же атрибуты EF Core использует при создании схемы БД.
*/
using System.ComponentModel.DataAnnotations;

namespace Realty_Models
{
    /// <summary>Справочник регионов. Листинг 11.6 «Новая версия класса Region».</summary>
    public class Region
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите наименование")]
        public string? Nm { get; set; }

        [RegularExpression(@"\d{2}", ErrorMessage = "Некорректный код")]
        public string? GIBDD { get; set; }
    }
}
