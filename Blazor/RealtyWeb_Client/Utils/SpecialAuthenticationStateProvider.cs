/*
КОНСПЕКТ: Собственный AuthenticationStateProvider
- AuthenticationState = ClaimsPrincipal пользователя; анонимный — ClaimsIdentity без authenticationType. Если тип аутентификации задан («Token»), пользователь считается аутентифицированным.
- GetAuthenticationStateAsync читает SecurityToken из localStorage: нет/просрочен → анонимный; иначе claims: Name, Role=Administrator, Expired.
- NotifyAuthenticationStateChanged(Task<AuthenticationState>) — уведомляет все AuthorizeView и каскадное состояние о смене пользователя (выход).
- При предварительном рендеринге JS недоступен — исключение InvalidOperationException перехватывается.
- В реальном проекте токен выдает сервер (JWT) и проверяется Web API; здесь учебная схема.
*/
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using RealtyWeb_Client.Models;

namespace RealtyWeb_Client.Utils
{
    public class SpecialAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorageService;

        public SpecialAuthenticationStateProvider(ILocalStorageService localStorageService)
        {
            _localStorageService = localStorageService;
        }

        // Листинг 16.10. Окончательная версия метода GetAuthenticationStateAsync
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            AuthenticationState CreateAnonymous()
            {
                var anonymousIdentity = new ClaimsIdentity();
                var anonymousPrincipal = new ClaimsPrincipal(anonymousIdentity);
                return new AuthenticationState(anonymousPrincipal);
            }

            SecurityToken? token = null;
            try
            {
                token = await _localStorageService.GetAsync<SecurityToken>(nameof(SecurityToken));
            }
            catch (InvalidOperationException)
            {
                // Предварительная отрисовка: JavaScript еще недоступен
                return CreateAnonymous();
            }
            if (token == null)
            {
                return CreateAnonymous();
            }
            //Здесь можно добавить проверку существования пользователя в базе данных
            if (string.IsNullOrEmpty(token.UserName) | token.ExpiredAt < DateTime.UtcNow)
            {
                return CreateAnonymous();
            }
            //Создание AuthenticationState реального пользователя
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, token.UserName),
                new Claim(ClaimTypes.Role, "Administrator"),
                new Claim(ClaimTypes.Expired, token.ExpiredAt.ToLongDateString())
            };
            var identity = new ClaimsIdentity(claims, "Token");
            var principal = new ClaimsPrincipal(identity);
            return new AuthenticationState(principal);
        }

        /// <summary>Выход: удаляем токен и сообщаем приложению, что пользователь стал анонимным.</summary>
        public void MakeUserAnonymous()
        {
            _localStorageService.RemoveAsync(nameof(SecurityToken));
            var anonymousIdentity = new ClaimsIdentity();
            var anonymousPrincipal = new ClaimsPrincipal(anonymousIdentity);
            var authState = Task.FromResult(new AuthenticationState(anonymousPrincipal));
            NotifyAuthenticationStateChanged(authState);
        }
    }
}
