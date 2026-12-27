/*
КОНСПЕКТ: Типизированный HttpClient
- Класс принимает HttpClient в конструкторе; фабрика создает клиент с настройками, указанными в AddHttpClient<WebApiService>("webapi", ...).
- GetBaseUrl() возвращает BaseAddress; на нем можно строить методы обращения к API.
*/
namespace RealtyWeb_Client.Utils
{
    /// <summary>Типизированный клиент для Web API (гл. 16, «Выполнение HTTP-запросов с помощью IHttpClientFactory»).</summary>
    public class WebApiService
    {
        private readonly HttpClient httpClient;

        public WebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public string GetBaseUrl()
        {
            string url = string.Empty;
            url = httpClient.BaseAddress != null ? httpClient.BaseAddress.ToString() : string.Empty;
            return url;
        }
    }
}
