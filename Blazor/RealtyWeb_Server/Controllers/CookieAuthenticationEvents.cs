/*
КОНСПЕКТ: Проверка cookie при каждом запросе
- Наследник Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationEvents; ValidatePrincipal вызывается при каждой проверке cookie.
- RejectPrincipal() + SignOutAsync — принудительный выход, если пользователь больше не допустим (например, удален из БД).
- Подключение: options.EventsType = typeof(...) и регистрация класса в DI (AddScoped).
*/
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace RealtyWeb_Server.Controllers;

/// <summary>Проверка cookie при каждом запросе (гл. 15, листинг 15.6). Здесь допустим только пользователь admin.</summary>
public class CookieAuthenticationEvents : Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var userPrincipal = context.Principal;
        if (userPrincipal?.Identity?.Name?.ToLower() != "admin")
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
