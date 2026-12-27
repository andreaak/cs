/*
КОНСПЕКТ: Данные входа в localStorage
- UserName, AccessToken, ExpiredAt (срок). Пароль в хранилище браузера не сохраняют.
- Объект сериализуется в JSON (SetAsync) и читается провайдером аутентификации.
*/
namespace RealtyWeb_Client.Models
{
    /// <summary>Данные о вошедшем пользователе, которые сохраняются в localStorage браузера (гл. 16).</summary>
    public class SecurityToken
    {
        public string UserName { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public DateTime ExpiredAt { get; set; }
    }
}
