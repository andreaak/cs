/*
КОНСПЕКТ. Гл. 5. Маршрутизируемые события и ввод

Маршрутизируемое событие проходит по дереву элементов. Три стратегии: Direct (как обычное, только источник), Bubble (всплытие от источника вверх к корню), Tunnel (туннелирование от корня вниз к источнику; имена начинаются с Preview).
Пары: PreviewMouseDown (туннель) -> MouseDown (всплытие), PreviewKeyDown -> KeyDown. Сначала туннель, потом всплытие.
Регистрация: EventManager.RegisterRoutedEvent(имя, стратегия, тип делегата, тип-владелец); публичное событие CLR через AddHandler/RemoveHandler; RaiseEvent(new RoutedEventArgs(Event, source)) для генерации.
RoutedEventArgs: Source (элемент логического дерева), OriginalSource (элемент визуального дерева, например TextBlock внутри кнопки), Handled (true останавливает маршрут для обычных обработчиков; подписка AddHandler(event, handler, true) получает и обработанные), RoutedEvent.
Присоединённые события: Button.Click на родителе, Mouse.MouseDown и т.д.
События времени жизни: Initialized, Loaded, Unloaded, SizeChanged.
Клавиатура: PreviewKeyDown/KeyDown, KeyUp (Key, IsRepeat); PreviewTextInput/TextInput - текстовый ввод (не возникает для клавиш, не "печатающих" символы); состояние клавиши - Keyboard.IsKeyDown(), GetKeyStates() (раздел "Получение состояния клавиши"); есть раздел о фокусе.
Мышь: MouseEnter/MouseLeave - прямые (direct) события; PreviewMouseMove/MouseMove (MouseEventArgs: состояние кнопок, GetPosition(элемент)); события кнопок - MouseButtonEventArgs (MouseButton, ButtonState, ClickCount); колесо - MouseWheel; захват - Mouse.Capture(элемент) (CaptureMode.Element по умолчанию, CaptureMode.SubTree) и повторный вызов для освобождения; перетаскивание - DragDrop.DoDragDrop.
Мультитач (Windows 7+): Touch-события, Manipulation (IsManipulationEnabled, ManipulationDelta: перенос/масштаб/поворот), инерция (ManipulationInertiaStarting).
*/

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfTest.Demos
{
    public partial class RoutedEventsDemo : UserControl
    {
        public RoutedEventsDemo() { InitializeComponent(); }

        private void Write(string s)
        {
            log.Items.Add(s);
            log.ScrollIntoView(log.Items[log.Items.Count - 1]);
        }

        private void OnEvent(object sender, RoutedEventArgs e)
        {
            var name = sender == button ? "button" : sender == middle ? "middle" : "outer";
            Write(string.Format("{0,-6} {1,-18} source={2}", name, e.RoutedEvent.Name, e.Source.GetType().Name));
            if (sender == button && e.RoutedEvent == UIElement.PreviewMouseDownEvent && handled.IsChecked == true)
            {
                e.Handled = true;
                Write("       -> Handled=true, маршрут остановлен");
            }
        }

        private void OnKey(object sender, KeyEventArgs e)
        {
            Write("PreviewKeyDown " + e.Key + " (mods: " + Keyboard.Modifiers + ")");
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e) { Write("TextChanged"); }

        private void OnPadMove(object sender, MouseEventArgs e)
        {
            var p = e.GetPosition(pad);
            padText.Text = string.Format("x={0:0}  y={1:0}  captured={2}", p.X, p.Y, Mouse.Captured != null);
        }

        private void OnPadWheel(object sender, MouseWheelEventArgs e) { Write("MouseWheel delta=" + e.Delta); }
        private void OnPadDown(object sender, MouseButtonEventArgs e) { pad.CaptureMouse(); Write("Capture ON"); }
        private void OnPadUp(object sender, MouseButtonEventArgs e) { pad.ReleaseMouseCapture(); Write("Capture OFF"); }
        private void OnClear(object sender, RoutedEventArgs e) { log.Items.Clear(); }
    }
}
