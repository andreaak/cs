/*
КОНСПЕКТ: Учебная модель «Наниматель» (главы 2–9)
- Свойства разных типов демонстрируют привязку: string — text, double — number, bool — checkbox, DateTime — date.
- IEnumerable<Phone> Phones — коллекция для @foreach, <select>, LINQ (FirstOrDefault).
- = null! — подавление предупреждения nullable: значение обязательно присваивается позже.
- static CreateSamples() — фабрика тестовых данных (общие для нескольких страниц).
*/
namespace Realty_Models.TrainingBlazorModels;

/// <summary>Наниматель — учебная модель для гл. 2–9 (разд. «Однонаправленная привязка данных»).</summary>
public class Tenant
{
    public int Id { get; set; }                                   // Идентификатор
    public string Fio { get; set; } = string.Empty;               // Ф.И.О.
    public DateTime Dr { get; set; }                              // Дата рождения
    public DateTime DateContract { get; set; }                    // Дата договора
    public double Commission { get; set; }                        // Размер комиссионного вознаграждения
    public bool IsSend { get; set; }                              // Отправлять уведомления
    public IEnumerable<Phone> Phones { get; set; } = null!;       // Список контактных телефонов

    /// <summary>Тестовые данные (листинги 2.4 и 8.2).</summary>
    public static List<Tenant> CreateSamples() => new()
    {
        new Tenant
        {
            Id = 1, Fio = "Иванов Иван Иванович", Dr = new DateTime(1985, 3, 14),
            DateContract = new DateTime(2024, 2, 1), Commission = 15000.5, IsSend = true,
            Phones = new List<Phone>
            {
                new Phone { Id = 1, TypePhone = "Мобильный", NumberPhone = "+79184003080" },
                new Phone { Id = 2, TypePhone = "Домашний", NumberPhone = "2607060" },
                new Phone { Id = 3, TypePhone = "Рабочий", NumberPhone = "2355050" }
            }
        },
        new Tenant
        {
            Id = 2, Fio = "Петрова Мария Сергеевна", Dr = new DateTime(1990, 7, 21),
            DateContract = new DateTime(2024, 5, 20), Commission = 9800, IsSend = false,
            Phones = new List<Phone>
            {
                new Phone { Id = 1, TypePhone = "Мобильный", NumberPhone = "+79096007070" },
                new Phone { Id = 2, TypePhone = "Рабочий", NumberPhone = "2201010" }
            }
        }
    };
}
