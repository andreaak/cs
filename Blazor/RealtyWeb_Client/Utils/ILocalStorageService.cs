/*
КОНСПЕКТ: Интерфейс localStorage для клиента
- Те же пять методов, что и на сервере; реализация одна (через JS interop), потому что в WASM JS вызывается напрямую из браузера.
*/
namespace RealtyWeb_Client.Utils
{
    public interface ILocalStorageService
    {
        Task SetStringAsync(string key, string value);
        Task SetAsync<T>(string key, T item) where T : class;
        Task<string> GetStringAsync(string key);
        Task<T> GetAsync<T>(string key) where T : class;
        Task RemoveAsync(string key);
    }
}
