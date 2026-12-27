/*
КОНСПЕКТ: Служба управления состоянием (State container)
- Сервис в DI хранит значение и событие OnStateChange; компоненты подписываются и вызывают StateHasChanged.
- Время жизни: AddScoped — один экземпляр на соединение (пользователя); AddSingleton — один на приложение; AddTransient — новый при каждом запросе.
- Подписку нужно снимать в Dispose (IDisposable), иначе утечка памяти и вызовы уничтоженных компонентов.
*/
namespace RealtyWeb_Server.Utils;

/// <summary>Служба управления состоянием (гл. 9, листинг 9.2): состояние + событие изменения.</summary>
public class StateContainerService
{
    public int Value { get; set; } = 0;

    public event Action OnStateChange = null!;

    public void SetValue(int value)
    {
        Value = value;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnStateChange?.Invoke();
}
