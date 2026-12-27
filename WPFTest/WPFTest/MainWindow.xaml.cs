using System;
using System.Windows;
using System.Windows.Controls;
using WpfTest.Infrastructure;

namespace WpfTest
{
    /// <summary>
    /// Оболочка: слева список демо (сгруппирован по главам), справа выбранное демо.
    /// Демо создаётся заново при каждом выборе, поэтому состояние не "залипает".
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = DemoCatalog.All;
            list.SelectedIndex = 0;
        }

        private void list_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var info = list.SelectedItem as DemoInfo;
            if (info == null) return;
            title.Text = info.Chapter + " — " + info.Title;
            description.Text = info.Description;
            try
            {
                host.Content = Activator.CreateInstance(info.Type);
            }
            catch (Exception ex)
            {
                host.Content = new TextBlock { Text = ex.ToString(), Foreground = System.Windows.Media.Brushes.Red, TextWrapping = TextWrapping.Wrap };
            }
        }
    }
}
