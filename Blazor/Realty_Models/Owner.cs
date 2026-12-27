/*
КОНСПЕКТ: Модель «подчиненная таблица» (многие к одному с House)
- HouseId + [ForeignKey("HouseId")] House? — связь «собственник принадлежит дому».
- DateTime? EndTitul — необязательная дата (NULL в БД).
- Уникальный индекс по NumTitul задается в AppDbContext (не атрибутом).
- Свойства с [Required] проверяются на форме и в RadzenDataGrid через валидаторы.
*/
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Realty_Models
{
    /// <summary>Собственник дома. Листинг 13.1 «Новая версия класса Owner».</summary>
    public class Owner
    {
        [Key]
        public int Id { get; set; } //Идентификатор

        [Required(ErrorMessage = "Введите Ф.И.О. собственника")]
        public string? Fio { get; set; } //Ф.И.О. собственника

        [Required(ErrorMessage = "Введите Дату регистрации")]
        public DateTime StartTitul { get; set; } //Дата регистрации права

        [Required(ErrorMessage = "Введите Вид собственности")]
        public string? TypeTitul { get; set; } //Вид собственности

        [Required(ErrorMessage = "Введите Номер регистрации права")]
        public string? NumTitul { get; set; } //Номер регистрации права

        public DateTime? EndTitul { get; set; } //Дата прекращения права

        [Range(1, int.MaxValue, ErrorMessage = "Выберите дом")]
        public int HouseId { get; set; } //Идентификатор дома

        [ForeignKey("HouseId")]
        public House? House { get; set; } //Навигационное поле
    }
}
