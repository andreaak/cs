/*
КОНСПЕКТ. Гл. 18. Пользовательские элементы

Варианты:
- UserControl: составной элемент из готовых (XAML + код); просто, но не стилизуется через ControlTemplate.
- Пользовательский элемент (наследник Control): вид задаётся стилем с ControlTemplate в словаре generic.xaml (папка Themes); в статическом конструкторе вызывается DefaultStyleKeyProperty.OverrideMetadata(typeof(T), new FrameworkPropertyMetadata(typeof(T))); в AssemblyInfo нужен ThemeInfo.
- Наследование от существующего (Button, TextBox...).
- FrameworkElement с OnRender или хостом визуалов (максимум контроля).
Элемент обязан: объявить свойства зависимости (значение, границы), события (RoutedEvent), команды; метод OnApplyTemplate() для получения частей шаблона GetTemplateChild("PART_...").
Визуальные состояния: в примере книги метод ChangeVisualState(true) приводит вид элемента в соответствие с состоянием; в шаблоне - VisualStateManager; TemplateVisualState/TemplatePart документируют состояния и части шаблона.
Пользовательские панели: наследник Panel; MeasureOverride(availableSize) - вызвать child.Measure для каждого и вернуть желаемый размер; ArrangeOverride(finalSize) - вызвать child.Arrange(Rect) и вернуть использованный размер. InternalChildren вместо Children. Свойства компоновки регистрировать с флагами AffectsMeasure/AffectsArrange.
Прикреплённые свойства панели (как Canvas.Left) регистрируются через RegisterAttached (гл. 4).
Декораторы (Decorator: Child, Border, Viewbox), Adorner и AdornerLayer для украшений поверх элемента.
*/

using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfTest.Demos
{
    /// <summary>Пользовательская панель: раскладывает детей по окружности (глава 18).</summary>
    public class RadialPanel : Panel
    {
        protected override Size MeasureOverride(Size availableSize)
        {
            // Каждому ребёнку даём сколько угодно места, чтобы узнать желаемый размер
            foreach (UIElement child in InternalChildren) child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var side = Math.Min(double.IsInfinity(availableSize.Width) ? 300 : availableSize.Width,
                                double.IsInfinity(availableSize.Height) ? 300 : availableSize.Height);
            return new Size(side, side);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var n = InternalChildren.Count;
            double cx = finalSize.Width / 2, cy = finalSize.Height / 2;
            for (int i = 0; i < n; i++)
            {
                var child = InternalChildren[i];
                var r = Math.Min(cx, cy) - Math.Max(child.DesiredSize.Width, child.DesiredSize.Height) / 2;
                var a = 2 * Math.PI * i / n - Math.PI / 2;
                child.Arrange(new Rect(
                    cx + r * Math.Cos(a) - child.DesiredSize.Width / 2,
                    cy + r * Math.Sin(a) - child.DesiredSize.Height / 2,
                    child.DesiredSize.Width, child.DesiredSize.Height));
            }
            return finalSize;
        }
    }

    public partial class CustomControlsDemo : UserControl
    {
        public CustomControlsDemo()
        {
            InitializeComponent();
            OnCount(null, null);
            OnNudChanged(null, null);
        }

        private void OnNudChanged(object sender, RoutedEventArgs e) { if (nudInfo == null) return; nudInfo.Text = "ValueChanged (маршрутизируемое событие): Value = " + nud.Value; }

        private void OnCount(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (radial == null) return;
            radial.Children.Clear();
            for (int i = 1; i <= (int)count.Value; i++)
                radial.Children.Add(new Button { Content = i, Width = 36, Height = 36 });
        }
    }
}
