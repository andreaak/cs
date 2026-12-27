/*
КОНСПЕКТ: Класс-логика (не partial)
- public class BindingFeatureBehavior : ComponentBase — базовый класс компонента; ComponentBase содержит жизненный цикл, StateHasChanged, InvokeAsync, параметры.
- Член с protected виден наследнику (компоненту), но не снаружи.
*/
using Microsoft.AspNetCore.Components;
using Realty_Models.TrainingBlazorModels;

namespace RealtyWeb_Server.Components.Pages.TrainingBlazor
{
    // Базовый класс компонента (не partial): члены должны быть protected или public, чтобы разметка их видела
    public class BindingFeatureBehavior : ComponentBase
    {
        protected Tenant tenant = Tenant.CreateSamples()[1];
        protected string selectedPhone = string.Empty;
        protected string Status { get; set; } = "Кнопка еще не нажата!";

        protected void ButtonClicked(bool isSingleClick)
        {
            Status = $"Кнопка нажата один раз {isSingleClick}";
        }

        protected void ButtonDoubleClicked(string status)
        {
            Status = status;
        }

        protected void SelectedPhonesChanged(ChangeEventArgs e)
        {
            if (e.Value is not null)
            {
                selectedPhone = (string)e.Value;
            }
        }
    }
}
