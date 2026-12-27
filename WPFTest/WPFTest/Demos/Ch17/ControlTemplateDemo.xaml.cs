/*
КОНСПЕКТ. Гл. 17. Шаблоны элементов управления

Логика (поведение, свойства, события) отделена от вида. Вид задаётся ControlTemplate (Control.Template), содержимое/элементы - DataTemplate/ItemsPanelTemplate.
Логическое дерево: элементы, написанные в XAML. Визуальное дерево: все реальные визуальные элементы с учётом шаблонов. Смотреть: LogicalTreeHelper / VisualTreeHelper.
ControlTemplate TargetType="Button": ContentPresenter размещает Content (RecognizesAccessKey), ItemsPresenter, ScrollContentPresenter.
TemplateBinding {TemplateBinding Prop}: облегчённая односторонняя привязка к свойству шаблонизируемого элемента; полная форма {Binding RelativeSource={RelativeSource TemplatedParent}, Path=...} (двусторонняя, с конвертерами).
Триггеры шаблона: Trigger (IsMouseOver, IsPressed, IsEnabled, IsFocused, IsChecked), Setter с TargetName=имя элемента внутри шаблона.
Части шаблона (PART_*): элемент ожидает именованные детали (например PART_Track у ползунков и полос прокрутки; свойство TemplatePart документирует ожидаемые части); атрибут TemplatePart документирует их.
Состояния элемента (нормальное, наведён и т.п.): VisualStateManager - в книге в разделе "Поддержка визуальных состояний" гл. 18.
Организация: шаблоны в ResourceDictionary с ключом или неявные (TargetType без ключа).
Шаблоны сохраняют поведение элемента: Click, IsChecked, Value работают.
Свойство Template можно менять из стилей: <Setter Property="Template">.
*/

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfTest.Demos
{
    public partial class ControlTemplateDemo : UserControl
    {
        public ControlTemplateDemo() { InitializeComponent(); }

        private void OnShowTrees(object sender, RoutedEventArgs e)
        {
            // Логическое дерево — то, что написано в разметке; визуальное — то, что рисуется шаблоном
            var sb = new StringBuilder("Визуальное дерево (VisualTreeHelper):\r\n");
            Dump(sb, (DependencyObject)sender, 0);
            trees.Text = sb.ToString();
        }

        private static void Dump(StringBuilder sb, DependencyObject d, int depth)
        {
            sb.Append(' ', depth * 2).AppendLine(d.GetType().Name);
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
                Dump(sb, VisualTreeHelper.GetChild(d, i), depth + 1);
        }
    }
}
