/*
КОНСПЕКТ: Интерфейс доступа к localStorage браузера
- localStorage: пары ключ-значение (только строки), ~5–10 МБ, сохраняются после перезагрузки страницы и закрытия браузера; sessionStorage — до закрытия вкладки.
- SetAsync<T>/GetAsync<T> сериализуют объект в JSON; ограничение where T : class.
*/
namespace RealtyWeb_Server.Utils.IService;

/// <summary>Работа с хранилищем браузера (гл. 9, листинг 9.4).</summary>
public interface ILocalStorageService
{
    Task SetStringAsync(string key, string value);
    Task SetAsync<T>(string key, T item) where T : class;
    Task<string> GetStringAsync(string key);
    Task<T> GetAsync<T>(string key) where T : class;
    Task RemoveAsync(string key);
}
