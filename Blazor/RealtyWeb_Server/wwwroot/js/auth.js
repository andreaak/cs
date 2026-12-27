/*
КОНСПЕКТ: Вызов Web API из JavaScript (HTTP, а не SignalR)
- XMLHttpRequest: open(метод, url), setRequestHeader (Accept, Content-Type), onreadystatechange (readyState === 4 — ответ получен), send(тело).
- JSON.stringify(объект) — тело запроса; сервер в ответ ставит cookie.
- location.replace(url) — переход после ответа с перезагрузкой, чтобы новое соединение Blazor увидело cookie.
*/
// Вызов Web API через HTTP (а не SignalR), чтобы сервер мог установить cookie (гл. 15, листинг 15.2).
export function SignIn(login, rigths, redirect) {
    var url = "./api/auth/signin";
    var xhr = new XMLHttpRequest();
    xhr.open("POST", url);
    xhr.setRequestHeader("Accept", "application/json");
    xhr.setRequestHeader("Content-Type", "application/json");
    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4) {
            console.log("Call '" + url + "'. Status " + xhr.status);
            if (redirect)
                location.replace(redirect);
        }
    };
    var data = { login: login, rigths: rigths };
    xhr.send(JSON.stringify(data));
}

export function SignOut(redirect) {
    var url = "./api/auth/signout";
    var xhr = new XMLHttpRequest();
    xhr.open("POST", url);
    xhr.setRequestHeader("Accept", "application/json");
    xhr.setRequestHeader("Content-Type", "application/json");
    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4) {
            console.log("Call '" + url + "'. Status " + xhr.status);
            if (redirect)
                location.replace(redirect);
        }
    };
    xhr.send();
}
