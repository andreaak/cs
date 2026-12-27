/*
КОНСПЕКТ: Web API входа/выхода (cookie-аутентификация)
- Blazor Server общается по SignalR и не может установить cookie; поэтому вход выполняется обычным HTTP POST (api/auth/signin).
- [ApiController] — API-поведение (авто-проверка модели, привязка JSON); [HttpPost] + [Route] задают метод и адрес.
- Claim — утверждение о пользователе (имя, роль); ClaimsIdentity → ClaimsPrincipal.
- HttpContext.SignInAsync(схема, principal, AuthenticationProperties) создает зашифрованный cookie (срок, IsPersistent); SignOutAsync удаляет.
- Не храните в cookie пароли и платежные данные.
*/
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Realty_Models;

namespace RealtyWeb_Server.Controllers;

/// <summary>
/// Blazor Server не может отправлять cookie через SignalR, поэтому вход и выход выполняются
/// обычными HTTP POST-запросами к Web API (гл. 15, листинг 15.1).
/// </summary>
[ApiController]
public class AuthController : ControllerBase
{
    [HttpPost]
    [Route("api/auth/signin")]
    public async Task<ActionResult> SignInPost(SigninData value)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, value.Login),
            new Claim(ClaimTypes.Role, value.Rigths),
        };
        var authProperties = new AuthenticationProperties
        {
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10),
            IsPersistent = true
        };
        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme,
            ClaimTypes.Name, ClaimTypes.Role);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity), authProperties);
        return Ok();
    }

    [HttpPost]
    [Route("api/auth/signout")]
    public async Task<ActionResult> SignOutPost()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }
}
