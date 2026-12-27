/*
КОНСПЕКТ. Гл. 11. Стили и поведения

Style: набор Setter-ов свойств (Property, Value) для TargetType. Несколько уровней: явный Style="{StaticResource key}", неявный (без x:Key, применяется ко всем элементам типа), стиль темы.
BasedOn строит цепочку унаследованных стилей; если свойство установлено дважды, побеждает более позднее значение.
EventSetter подключает обработчик события в стиле.
Триггеры (Style.Triggers, ControlTemplate.Triggers, FrameworkElement.Triggers):
- Trigger: Property + Value; Setter-ы действуют, пока условие истинно; возвращает прежнее значение само.
- MultiTrigger: несколько Condition (И).
- DataTrigger: по значению привязки (Binding + Value); MultiDataTrigger.
- EventTrigger: ждёт маршрутизируемое событие (RoutedEvent) и применяет анимацию (BeginStoryboard).
EnterActions/ExitActions - действия при входе/выходе из состояния.
Значения, заданные локально, имеют больший приоритет, чем Setter стиля и триггеры (см. приоритет значений гл. 4).
Поведения (behaviors): повторно используемый код, подключаемый к элементам без наследования. Поддержка - сборка System.Windows.Interactivity.dll (Blend SDK): собственное поведение пишется в библиотеке классов WPF со ссылкой на неё. (Вне книги, приём из демо: присоединённое свойство с PropertyChangedCallback, подписывающееся на события элемента.)
Setter может использовать TargetName внутри ControlTemplate.
*/

using System.Windows;
using System.Windows.Controls;

namespace WpfTest.Demos
{
    /// <summary>Присоединённое свойство-поведение: добавляет TextBox функциональность без наследования (глава 11).</summary>
    public static class Behaviors
    {
        public static readonly DependencyProperty SelectAllOnFocusProperty = DependencyProperty.RegisterAttached(
            "SelectAllOnFocus", typeof(bool), typeof(Behaviors), new UIPropertyMetadata(false, OnChanged));

        public static bool GetSelectAllOnFocus(DependencyObject d) { return (bool)d.GetValue(SelectAllOnFocusProperty); }
        public static void SetSelectAllOnFocus(DependencyObject d, bool value) { d.SetValue(SelectAllOnFocusProperty, value); }

        private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var tb = d as TextBox;
            if (tb == null) return;
            if ((bool)e.NewValue) tb.GotKeyboardFocus += Handler; else tb.GotKeyboardFocus -= Handler;
        }

        private static void Handler(object sender, RoutedEventArgs e) { ((TextBox)sender).SelectAll(); }
    }

    public partial class StylesTriggersDemo : UserControl
    {
        private int focusCount;

        public StylesTriggersDemo() { InitializeComponent(); }

        private void OnTextBoxGotFocus(object sender, RoutedEventArgs e)
        {
            log.Text = "EventSetter из стиля: GotFocus сработал " + (++focusCount) + " раз";
        }
    }
}
