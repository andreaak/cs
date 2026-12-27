/*
КОНСПЕКТ: Вторая половина partial-класса
- public partial class Имя — должно совпадать с именем компонента; namespace — как у компонента (каталог проекта).
- Поля и методы доступны в разметке по имени; using Microsoft.AspNetCore.Components нужен для ChangeEventArgs, [Parameter] и т. п.
*/
using Microsoft.AspNetCore.Components;
using Realty_Models.TrainingBlazorModels;

namespace RealtyWeb_Server.Components.Pages.TrainingBlazor
{
    // Частичный класс: вторая половина класса компонента BindingFeaturePart (гл. 2, «Частичный класс»)
    public partial class BindingFeaturePart
    {
        private Tenant tenant = Tenant.CreateSamples()[0];
        private string selectedPhone = string.Empty;
        string Status { get; set; } = "Кнопка еще не нажата!";

        private void ButtonClicked(bool isSingleClick)
        {
            Status = $"Кнопка нажата один раз {isSingleClick}";
        }

        private void ButtonDoubleClicked(string status)
        {
            Status = status;
        }

        private void SelectedPhonesChanged(ChangeEventArgs e)
        {
            if (e.Value is not null)
            {
                selectedPhone = (string)e.Value;
            }
        }
    }
}
