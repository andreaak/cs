/*
КОНСПЕКТ. Гл. 3. Компоновка

Компоновка идёт в два этапа: измерение (контейнер опрашивает предпочтительные размеры дочерних элементов) и расстановка (контейнер помещает дочерние элементы в позиции). Панель меняет их поведение переопределением MeasureOverride()/ArrangeOverride() (гл. 18).
Свойства компоновки FrameworkElement: Width/Height (явные), MinWidth/MaxWidth/MinHeight/MaxHeight, Margin (снаружи), Padding (внутри у Control/Border), HorizontalAlignment/VerticalAlignment (Left/Center/Right/Stretch), HorizontalContentAlignment/VerticalContentAlignment, ActualWidth/ActualHeight (после компоновки).
Контейнеры:
- StackPanel: стопка элементов в одном направлении (Orientation).
- WrapPanel: элементы идут в строке слева направо, затем перенос на следующую строку; при вертикальной ориентации - колонками.
- DockPanel: DockPanel.Dock = Left/Top/Right/Bottom; порядок элементов важен; LastChildFill=True заполняет остаток.
- Grid: строки/колонки RowDefinitions/ColumnDefinitions. Размер: Auto (по содержимому), фиксированный, * (доля остатка, 2* = вдвое больше). Grid.Row/Column/RowSpan/ColumnSpan. Без заданных строк - одна ячейка, элементы накладываются.
  SharedSizeGroup + Grid.IsSharedSizeScope: одинаковый размер колонок разных Grid. GridSplitter: изменяет размеры соседних строк/колонок. UseLayoutRounding="True": контейнер не размещает элементы по дробным координатам (иначе размытые фигуры и изображения).
- UniformGrid: одинаковые ячейки, Rows/Columns.
- Canvas: абсолютные координаты Canvas.Left/Top/Right/Bottom; не вычисляет размер по содержимому; ClipToBounds для обрезки; Panel.ZIndex задаёт порядок (раздел "Z-порядок"). InkCanvas - панель в духе Canvas с поддержкой рукописного ввода.
Panel.Children - коллекция UIElement; порядок = порядок рисования (позже = выше).
ScrollViewer добавляет прокрутку; Viewbox масштабирует содержимое.
*/

using System.Windows.Controls;

namespace WpfTest.Demos
{
    public partial class LayoutDemo : UserControl
    {
        public LayoutDemo() { InitializeComponent(); }
    }
}
