/*
КОНСПЕКТ: DTO (data transfer object)
- Простой класс для передачи данных в тело POST-запроса; контроллер [ApiController] десериализует JSON в объект.
- Rigths (опечатка из книги) — роль, которая попадет в claim ClaimTypes.Role.
*/
namespace Realty_Models;

/// <summary>Данные для создания аутентификационного cookie (гл. 15, листинг 15.1).</summary>
public class SigninData
{
    public string Login { get; set; } = string.Empty;
    public string Rigths { get; set; } = string.Empty;
}
