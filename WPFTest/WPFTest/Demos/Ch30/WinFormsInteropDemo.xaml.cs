/*
КОНСПЕКТ. Гл. 30. Взаимодействие с Windows Forms

Оба направления на уровне окон Win32 (HWND):
- WPF внутри Windows Forms: ElementHost (System.Windows.Forms.Integration, WindowsFormsIntegration.dll) - Child = WPF-элемент; Dock, ElementHost.EnableModelessKeyboardInterop.
- Windows Forms внутри WPF: WindowsFormsHost - Child = Control; ссылки на System.Windows.Forms и WindowsFormsIntegration; в XAML: xmlns:wf="clr-namespace:System.Windows.Forms;assembly=System.Windows.Forms".
- Окна: WindowInteropHelper (Handle, Owner для WinForms-окон), Form.ShowDialog из WPF и Window.ShowDialog из WinForms; Application.EnableVisualStyles.
- Клавиатура: WindowsFormsHost.EnableWindowsFormsInterop() / WindowsFormsHost.EnableWindowsFormsInterop; ElementHost.EnableModelessKeyboardInterop(window).
- Свойства сопоставляются автоматически; PropertyMap задаёт дополнительные соответствия (например BackColor <-> Background).
- Ограничения «воздушного пространства» (airspace): HWND всегда сверху, не поддерживает прозрачность, RenderTransform, эффекты, обрезку, Opacity, Z-порядок с WPF-элементами; WindowsFormsHost не может быть внутри Popup/ScrollViewer без артефактов.
- Для вставки Win32: HwndHost (Win32-окно внутри WPF), HwndSource (WPF внутри Win32).
- Обмен данными: события и свойства обеих сторон.
*/

using System.Windows;
using System.Windows.Controls;
using WinForms = System.Windows.Forms;

namespace WpfTest.Demos
{
    public partial class WinFormsInteropDemo : UserControl
    {
        public WinFormsInteropDemo()
        {
            InitializeComponent();
            // DataGridView из WinForms внутри WPF
            var grid = new WinForms.DataGridView { Dock = WinForms.DockStyle.Fill, AllowUserToAddRows = false };
            grid.Columns.Add("a", "Колонка A");
            grid.Columns.Add("b", "Колонка B");
            grid.Rows.Add("WinForms", "DataGridView");
            grid.Rows.Add("внутри", "WPF");
            gridHost.Child = grid;
        }

        private void OnRead(object sender, RoutedEventArgs e)
        {
            info.Text = "MaskedTextBox.Text = \"" + masked.Text + "\"; IsMaskCompleted = " + masked.MaskCompleted;
        }
    }
}
