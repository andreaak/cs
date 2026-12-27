/*
КОНСПЕКТ. Гл. 23. Окна

Window (ContentControl): Title, Icon, WindowStyle (None, SingleBorderWindow, ToolWindow...), ResizeMode (NoResize, CanMinimize, CanResize, CanResizeWithGrip), WindowState, Topmost, ShowInTaskbar, SizeToContent (Manual, Width, Height, WidthAndHeight), WindowStartupLocation (Manual, CenterScreen, CenterOwner), Left/Top/Width/Height, RestoreBounds, Owner (дочернее окно сворачивается/закрывается вместе с владельцем и всегда поверх), Owned Windows.
Показ: Show() (немодально, возвращается сразу); ShowDialog() (модально, возвращает bool? - значение DialogResult); DialogResult=true/false закрывает диалог; Button.IsDefault/IsCancel. Hide() прячет без закрытия; Close() закрывает (после закрытия показывать повторно нельзя).
Перемещение: DragMove() при нажатой левой кнопке мыши.
Непрямоугольные окна: WindowStyle=None + AllowsTransparency=True + Background=Transparent; содержимое определяет форму; AllowsTransparency использует программную отрисовку (медленнее).
Aero Glass: P/Invoke DwmExtendFrameIntoClientArea (проверка DwmIsCompositionEnabled) + прозрачный фон; нужна ОС с Aero (не Windows XP, Vista Home Basic, Windows 7 Starter).
Стандартные диалоги: OpenFileDialog/SaveFileDialog (Microsoft.Win32, Filter, FileName, ShowDialog), MessageBox.Show (кнопки, значки, результат), PrintDialog.
Handle: WindowInteropHelper(window).Handle для Win32.
*/

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace WpfTest.Demos
{
    /// <summary>Окна: модальные, немодальные, с Owner, непрямоугольные, стандартные диалоги (глава 23).</summary>
    public partial class WindowsDemo : UserControl
    {
        public WindowsDemo() { InitializeComponent(); }

        private void Print(string s) { log.AppendText(s + Environment.NewLine); }

        private Window Owner { get { return Window.GetWindow(this); } }

        private void OnModal(object sender, RoutedEventArgs e)
        {
            var input = new TextBox { Text = "значение", Margin = new Thickness(0, 0, 0, 8) };
            var ok = new Button { Content = "OK", IsDefault = true, Width = 70, Margin = new Thickness(0, 0, 6, 0) };
            var cancel = new Button { Content = "Отмена", IsCancel = true, Width = 70 };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            var panel = new StackPanel { Margin = new Thickness(12) };
            panel.Children.Add(new TextBlock { Text = "Введите значение:", Margin = new Thickness(0, 0, 0, 4) });
            panel.Children.Add(input);
            panel.Children.Add(buttons);

            var dlg = new Window
            {
                Title = "Модальный диалог", Content = panel, Owner = Owner, SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterOwner, ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false
            };
            ok.Click += (s, a) => dlg.DialogResult = true; // закрывает окно и задаёт результат ShowDialog
            var result = dlg.ShowDialog();                  // блокирует до закрытия
            Print("ShowDialog вернул " + (result.HasValue ? result.ToString() : "null") + ", текст = " + input.Text);
        }

        private void OnModeless(object sender, RoutedEventArgs e)
        {
            var w = new Window
            {
                Title = "Немодальное окно", Width = 280, Height = 120, Owner = Owner, // Owner: сворачивается и закрывается вместе с главным
                Content = new TextBlock { Text = "Можно работать с главным окном", Margin = new Thickness(12) }
            };
            w.Closed += (s, a) => Print("Немодальное окно закрыто");
            w.Show();
            Print("Window.Show — управление вернулось сразу");
        }

        private void OnShaped(object sender, RoutedEventArgs e)
        {
            // AllowsTransparency + WindowStyle.None + прозрачный фон — окно любой формы
            var w = new Window
            {
                WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent,
                Width = 220, Height = 220, Owner = Owner, WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            var circle = new System.Windows.Shapes.Ellipse { Fill = Brushes.Gold, Stroke = Brushes.DarkOrange, StrokeThickness = 4 };
            var label = new TextBlock { Text = "Тяни меня\nДвойной клик — закрыть", TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeights.Bold };
            var grid = new Grid();
            grid.Children.Add(circle);
            grid.Children.Add(label);
            w.Content = grid;
            w.MouseLeftButtonDown += (s, a) => { if (a.ClickCount == 2) w.Close(); else w.DragMove(); };
            w.Show();
        }

        private void OnCommonDialogs(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog { Title = "OpenFileDialog", Filter = "Все файлы|*.*" };
            Print("OpenFileDialog: " + (ofd.ShowDialog(Owner) == true ? ofd.FileName : "отмена"));
            var r = MessageBox.Show(Owner, "Это MessageBox. Продолжить?", "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);
            Print("MessageBox: " + r);
        }

        private void OnPosition(object sender, RoutedEventArgs e)
        {
            var w = Owner;
            Print(string.Format("Left={0:0} Top={1:0} Width={2:0} Height={3:0} State={4}", w.Left, w.Top, w.ActualWidth, w.ActualHeight, w.WindowState));
            Print("RestoreBounds=" + w.RestoreBounds);
        }
    }
}
