/*
КОНСПЕКТ. Гл. 21. Представления данных (ICollectionView)

Любая привязка к коллекции идёт через представление: CollectionViewSource.GetDefaultView(коллекция) - одно общее для коллекции; new CollectionViewSource{Source=...}.View - независимое.
Типы: ListCollectionView (IList), BindingListCollectionView (IBindingList), CollectionView (IEnumerable, только чтение). Представление не меняет исходные данные.
Текущий элемент: CurrentItem, MoveCurrentToFirst/Last/Next/Previous/To(...), событие CurrentChanged. IsSynchronizedWithCurrentItem=True у ItemsControl связывает выбор с текущим элементом.
Фильтрация: view.Filter = Predicate<object>; view.Refresh() после изменения условия; CanFilter.
Сортировка: SortDescriptions.Add(new SortDescription("Prop", ListSortDirection)); CustomSort (IComparer) для собственной логики.
Группировка: GroupDescriptions.Add(new PropertyGroupDescription("Prop", converter)); ItemsControl.GroupStyle (HeaderTemplate, ContainerStyle, Panel).
В XAML: CollectionViewSource (SortDescriptions через System.ComponentModel, GroupDescriptions); ресурс со Source={Binding} из окна/DataContext.
*/

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using WpfTest.Infrastructure;

namespace WpfTest.Demos
{
    /// <summary>ICollectionView: фильтрация, сортировка, группировка и текущий элемент без изменения самой коллекции (глава 21).</summary>
    public partial class CollectionViewDemo : UserControl
    {
        private readonly ICollectionView view;

        public CollectionViewDemo()
        {
            InitializeComponent();
            var products = SampleData.CreateProducts();
            // Представление — "окно" на коллекцию; одна коллекция может иметь много независимых View (через CollectionViewSource)
            view = CollectionViewSource.GetDefaultView(products);
            list.ItemsSource = view;
            view.CurrentChanged += (s, e) => UpdateStatus();
            OnSort(null, null);
        }

        private void UpdateStatus()
        {
            var p = view.CurrentItem as Product;
            status.Text = "Видимо элементов: " + System.Linq.Enumerable.Count(System.Linq.Enumerable.Cast<object>(view)) +
                          "; текущий: " + (p == null ? "—" : p.Name + " (" + p.Category + ", " + p.Price.ToString("C") + ")");
        }

        private void OnFilter(object sender, TextChangedEventArgs e)
        {
            var text = filter.Text;
            view.Filter = string.IsNullOrEmpty(text) ? null : new System.Predicate<object>(o => ((Product)o).Name.Contains(text));
            UpdateStatus();
        }

        private void OnSort(object sender, RoutedEventArgs e)
        {
            if (view == null || sort.SelectedItem == null) return;
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(new SortDescription(((ComboBoxItem)sort.SelectedItem).Content.ToString(),
                desc.IsChecked == true ? ListSortDirection.Descending : ListSortDirection.Ascending));
            UpdateStatus();
        }

        private void OnGroup(object sender, RoutedEventArgs e)
        {
            view.GroupDescriptions.Clear();
            if (group.IsChecked == true) view.GroupDescriptions.Add(new PropertyGroupDescription("Category"));
        }

        private void OnPrev(object sender, RoutedEventArgs e) { if (!view.MoveCurrentToPrevious()) view.MoveCurrentToLast(); }
        private void OnNext(object sender, RoutedEventArgs e) { if (!view.MoveCurrentToNext()) view.MoveCurrentToFirst(); }
    }
}
