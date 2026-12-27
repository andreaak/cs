/*
КОНСПЕКТ: Учебная модель «Телефон»
- Простейший класс-данные: Id, тип, номер. Используется как элемент коллекции Tenant.Phones.
- string.Empty как значение по умолчанию исключает null без дополнительных проверок.
*/
namespace Realty_Models.TrainingBlazorModels;

public class Phone
{
    public int Id { get; set; }                                   // Идентификатор
    public string TypePhone { get; set; } = string.Empty;         // Тип
    public string NumberPhone { get; set; } = string.Empty;       // Номер
}
