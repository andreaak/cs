/*
КОНСПЕКТ. Гл. 25. Меню, панели инструментов и ленты

Menu (ItemsControl): MenuItem (Header с _мнемоникой, Command, CommandParameter, InputGestureText, Icon, IsCheckable/IsChecked, Items - подменю, StaysOpenOnClick), Separator. Click или Command. Взаимоисключающих групп у MenuItem нет: для выбора одного пункта используйте IsCheckable и снимайте остальные вручную.
ContextMenu: свойство ContextMenu любого элемента.
ToolBar/ToolBarTray: ToolBar (Band, BandIndex, OverflowMode Always/AsNeeded/Never, ToolBar.OverflowMode), в нём Button, ToggleButton, ComboBox, Separator. ToolBarTray - компоновка в полосы и перетаскивание.
StatusBar/StatusBarItem: строка состояния (Items, Grid для разметки).
Команды (гл. 9) - основной способ связи: MenuItem Command="ApplicationCommands.Copy" берёт Header и жест автоматически, включается/выключается сам.
Ленты (Ribbon): в состав .NET Framework 4 элемент не входит; предлагается отдельным компонентом для загрузки (RibbonControlsLibrary.dll): RibbonWindow, Ribbon, QuickAccessToolBar и др. Ленты вытесняют панели инструментов, которые после первой версии WPF не развивались.
Отдельные меню: MenuItem.Icon, ItemContainerStyle, ItemsSource (меню из данных).
Мнемоники: _ перед буквой; Alt открывает меню.
*/

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfTest.Demos
{
    public partial class MenusToolbarsDemo : UserControl
    {
        public MenusToolbarsDemo() { InitializeComponent(); }

        private void OnCommand(object sender, ExecutedRoutedEventArgs e) { status.Text = "Команда: " + ((RoutedUICommand)e.Command).Text; }

        private void OnClick(object sender, RoutedEventArgs e) { status.Text = "Выбрано: " + ((MenuItem)sender).Header; }

        private void OnWrap(object sender, RoutedEventArgs e)
        {
            // RichTextBox переносит по ширине страницы документа
            editor.Document.PageWidth = wrap.IsChecked ? double.NaN : 2000;
        }

        private void OnSize(object sender, RoutedEventArgs e)
        {
            var item = (MenuItem)sender;
            foreach (MenuItem other in ((MenuItem)item.Parent).Items) other.IsChecked = other == item;
            editor.FontSize = double.Parse((string)item.Tag);
        }

        private void OnFont(object sender, SelectionChangedEventArgs e)
        {
            var item = ((ComboBox)sender).SelectedItem as ComboBoxItem;
            if (item != null && editor != null) editor.FontFamily = new System.Windows.Media.FontFamily(item.Content.ToString());
        }

        private void OnSelection(object sender, RoutedEventArgs e)
        {
            var len = editor.Selection.Text.Length;
            pos.Text = "Выделено символов: " + len;
        }
    }
}
