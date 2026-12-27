/*
КОНСПЕКТ. Гл. 22. ListView, TreeView, DataGrid

ListView (ListBox + View): свойство View. GridView - таблица: GridViewColumn (Header, Width, DisplayMemberBinding, CellTemplate, HeaderTemplate), ширина столбцов меняется пользователем. Сортировка по заголовку - вручную через Click и SortDescriptions. Другие виды - наследование от ViewBase (плитки, карточки). ItemContainerStyle настраивает строки.
TreeView: TreeViewItem (Header, IsExpanded, IsSelected, Items); с данными - HierarchicalDataTemplate (DataType, ItemsSource - свойство с дочерними). Виртуализация TreeView по умолчанию выключена, включается VirtualizingStackPanel.IsVirtualizing="True" (гл. 19). Ленивая загрузка детей по Expanded.
DataGrid (WPF 4): AutoGenerateColumns, Columns - DataGridTextColumn, DataGridCheckBoxColumn, DataGridComboBoxColumn (SelectedItemBinding), DataGridHyperlinkColumn, DataGridTemplateColumn (CellTemplate/CellEditingTemplate). Свойства: IsReadOnly, GridLinesVisibility, AlternatingRowBackground, RowStyle, RowDetailsTemplate/RowDetailsVisibilityMode, FrozenColumnCount, RowHeaderWidth, Width столбца: Auto, SizeToCells, SizeToHeader, * .
События редактирования: BeginningEdit, CellEditEnding, RowEditEnding.
Сортировка встроена (по щелчку на заголовке); требуется привязка к коллекции, реализующей IList.
*/

using System.Windows;
using System.Windows.Controls;
using WpfTest.Infrastructure;

namespace WpfTest.Demos
{
    public partial class ListTreeGridDemo : UserControl
    {
        public ListTreeGridDemo()
        {
            InitializeComponent();
            DataContext = SampleData.CreateProducts();
            tree.ItemsSource = new[] { SampleData.CreateTree() };
            catColumn.ItemsSource = new[] { "Книги", "Музыка", "Игры", "Фильмы" };
        }

        private void OnTreeSelected(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            var c = e.NewValue as Category;
            selected.Text = c == null ? "" : "Выбрано: " + c.Name + " (потомков: " + c.Children.Count + ")";
        }
    }
}
