/*
КОНСПЕКТ: JavaScript-функции для вызова из C#
- window.Имя = (...) => {...} — глобальные функции, вызываются IJSRuntime.InvokeVoidAsync("Имя", аргументы).
- Notyf — неблокирующие уведомления (success/error); SweetAlert2 (Swal.fire) — модальные сообщения.
- ShowRemoveConfirmationModal/HideRemoveConfirmationModal — управление модальным окном Bootstrap через jQuery .modal('show'|'hide').
- BlazorResizeSubscribe(dotNetRef) — вызов метода C# из JS: DotNetObjectReference.invokeMethodAsync("Метод", аргументы); у C#-метода атрибут [JSInvokable].
- Скрипты подключаются в App.razor после jQuery/Bootstrap, до blazor.web.js.
*/
// ---------- Notyf (гл. 7) ----------
const notyf = new Notyf({
    duration: 5000,
    position: { x: 'right', y: 'top' },
    dismissible: true
});

window.DisplayNotyf = (type, message) => {
    if (type === "success") {
        notyf.success('<b>Успех</b><br>' + message);
    }
    if (type === "error") {
        notyf.error('<b>Неудача</b><br>' + message);
    }
};

// ---------- SweetAlert2 (гл. 7, листинг 7.1) ----------
window.ShowSweetAlert = (type, message) => {
    if (type === "success") {
        Swal.fire('Уведомление об успехе!', message, 'success');
    }
    if (type === "error") {
        Swal.fire('Уведомление об ошибке!', message, 'error');
    }
};

// ---------- Вызов метода C# из JS через DotNetObjectReference (гл. 7) ----------
window.BlazorResizeSubscribe = (dotNetRef) => {
    window.addEventListener('resize', () => {
        dotNetRef.invokeMethodAsync('OnResize', window.innerWidth, window.innerHeight)
            .catch(() => { /* компонент уже уничтожен */ });
    });
};

// ---------- Модальное окно подтверждения удаления (гл. 11) ----------
function ShowRemoveConfirmationModal() {
    $('#removeConfirmationModal').modal('show');
}

function HideRemoveConfirmationModal() {
    $('#removeConfirmationModal').modal('hide');
}
