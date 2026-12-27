/*
КОНСПЕКТ. Гл. 19-20. Привязка данных

DataContext: наследуемое свойство; Binding без Source берёт DataContext текущего элемента (или предка). Path - свойство объекта данных.
Объекты данных: публичные свойства; для обновления интерфейса при изменении объекта - INotifyPropertyChanged (PropertyChanged(имя)) или свойства зависимости.
Коллекции: ObservableCollection<T> (INotifyCollectionChanged) уведомляет об добавлении/удалении; List<T> не уведомляет. ItemsSource, DisplayMemberPath, ItemTemplate.
Шаблоны данных DataTemplate: DataType (неявное применение ко всем элементам типа), ItemTemplate, ContentTemplate, HierarchicalDataTemplate (ItemsSource - дочерние элементы). Селектор: DataTemplateSelector.SelectTemplate.
Форматирование: Binding.StringFormat ({0:C}, {0:d}, {0:N2}), конвертеры IValueConverter. Привязанные данные форматируются конвертерами IValueConverter, IMultiValueConverter/MultiBinding и StringFormat (гл. 20 - "Форматирование привязанных данных").
Валидация: ValidatesOnExceptions (исключения в set и конвертере), ValidatesOnDataErrors (IDataErrorInfo: Error, this[имя]), ValidationRules (ValidationRule.Validate, ExceptionValidationRule). Validation.HasError, Validation.Errors, Validation.ErrorTemplate (AdornedElementPlaceholder), событие Validation.Error (NotifyOnValidationError).
Главный-детальный: IsSynchronizedWithCurrentItem=True синхронизирует выбор с текущим элементом представления; DataContext детали = SelectedItem.
Виртуализация: список создаёт контейнеры только для видимых элементов (WPF 4 улучшил виртуализацию и повторное использование контейнеров). Она зашита не в ListBox, а в VirtualizingStackPanel; ListBox, ListView и DataGrid используют её автоматически; в ComboBox - через ItemsPanelTemplate с VirtualizingStackPanel; в TreeView по умолчанию выключена (VirtualizingStackPanel.IsVirtualizing="True"). Виртуализацию ломают: помещение списка в ScrollViewer, шаблон без ItemsPresenter или ItemsPanelTemplate без VirtualizingStackPanel, группирование (прокрутка по пикселям вместо элементов). ScrollViewer.IsDeferredScrollingEnabled="True" - отложенная прокрутка; VirtualizationMode=Recycling - повторное использование контейнеров.
BindingGroup - групповая проверка нескольких привязок.
*/

using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using WpfTest.Infrastructure;

namespace WpfTest.Demos
{
    public class StockToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var stock = (int)value;
            return stock == 0 ? Brushes.Red : stock < 10 ? Brushes.Orange : Brushes.SeaGreen;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) { throw new NotSupportedException(); }
    }

    /// <summary>Своё правило валидации (ValidationRule).</summary>
    public class RangeRule : ValidationRule
    {
        public int Min { get; set; }
        public int Max { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            int v;
            if (!int.TryParse(value as string, out v)) return new ValidationResult(false, "Нужно целое число");
            if (v < Min || v > Max) return new ValidationResult(false, string.Format("Допустимо от {0} до {1}", Min, Max));
            return ValidationResult.ValidResult;
        }
    }

    public partial class DataBindingDemo : UserControl
    {
        private readonly ObservableCollection<Product> products = SampleData.CreateProducts();
        private int counter = 100;

        public DataBindingDemo()
        {
            InitializeComponent();
            DataContext = products;
            list.SelectedIndex = 0;
        }

        private void OnAdd(object sender, RoutedEventArgs e)
        {
            products.Add(new Product { Name = "Новый " + (++counter), Category = "Книги", Price = 10, Stock = 5, Added = DateTime.Today });
            list.SelectedIndex = products.Count - 1;
            list.ScrollIntoView(list.SelectedItem);
        }

        private void OnRemove(object sender, RoutedEventArgs e)
        {
            var p = list.SelectedItem as Product;
            if (p != null) products.Remove(p);
        }

        private void OnRename(object sender, RoutedEventArgs e)
        {
            var p = list.SelectedItem as Product;
            if (p != null) { p.Name = p.Name + "*"; p.Price += 1; } // список и форма обновятся сами
        }
    }
}
