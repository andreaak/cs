/*
КОНСПЕКТ. Гл. 4. Свойства зависимости (DependencyProperty)

Класс должен наследовать DependencyObject. Значение хранится не в поле, а во внутреннем словаре, поэтому экономится память и работает приоритет источников значений.
Регистрация: public static readonly DependencyProperty XProperty = DependencyProperty.Register("X", typeof(T), typeof(Owner), metadata, validateValueCallback). Оболочка-свойство CLR вызывает GetValue/SetValue и не должна содержать проверок или событий (WPF и XAML могут обращаться к DP напрямую); для проверок служат обратные вызовы. DP не генерируют событий об изменении - вызывают OnPropertyChangedCallback(), информируя привязку и триггеры.
Определение значения свойства: 1) базовое значение; по возрастанию приоритета: значение по умолчанию (FrameworkPropertyMetadata) < унаследованное (флаг Inherits) < значение из стиля темы (гл. 18) < значение из стиля проекта (гл. 11) < локальное (код или XAML); 2) если свойство задано выражением - оно вычисляется (привязка данных, ресурсы); 3) применяется анимация; 4) выполняется CoerceValueCallback.
Метаданные: PropertyMetadata (значение по умолчанию, PropertyChangedCallback), FrameworkPropertyMetadata (флаги: AffectsMeasure/AffectsArrange/AffectsRender/AffectsParentMeasure, Inherits, BindsTwoWayByDefault, Journal, NotDataBindable), CoerceValueCallback.
При установке значения: 1) CoerceValueCallback может изменить значение (например чтобы оно не противоречило другим свойствам) или вернуть DependencyProperty.UnsetValue - запрет применения; 2) ValidateValueCallback возвращает true (принять) или false (отвергнуть); он статический и не видит сам объект, поэтому не может сверять значения других свойств - для зависимых свойств служит приведение (Coerce), которое выполняется раньше; 3) PropertyChangedCallback (здесь можно генерировать событие изменения). Пример приведения: RangeBase.Maximum не меньше Minimum.
Наследование значений: флаг Inherits передаёт значение вниз по логическому дереву (FontSize, DataContext).
Присоединённые: DependencyProperty.RegisterAttached + статические Get/Set.
Совместное использование: разные классы могут разделять одно DependencyProperty через AddOwner() (TextBlock.FontFamily и Control.FontFamily - свойство, зарегистрированное в TextElement); побочный эффект - стиль для одного класса влияет и на другой.
ClearValue() удаляет локальное значение (так же работают BindingOperations.ClearBinding/ClearAllBindings - удаляют выражение привязки).
Зачем: привязка данных, анимация, стили/триггеры, наследование - работают только со свойствами зависимости.
*/

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfTest.Demos
{
    /// <summary>Полоса заполнения с собственным свойством зависимости (глава 4).</summary>
    public class PercentBox : Control
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(double), typeof(PercentBox),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnValueChanged, CoerceValue),
            ValidateValue);

        public static readonly DependencyProperty MaxProperty = DependencyProperty.Register(
            "Max", typeof(double), typeof(PercentBox),
            new FrameworkPropertyMetadata(100.0, (d, e) => d.CoerceValue(ValueProperty)));

        public double Value { get { return (double)GetValue(ValueProperty); } set { SetValue(ValueProperty, value); } }
        public double Max { get { return (double)GetValue(MaxProperty); } set { SetValue(MaxProperty, value); } }

        public static event Action<string> Logged;
        internal static void Log(string s) { var h = Logged; if (h != null) h(s); }

        private static bool ValidateValue(object v) { var d = (double)v; return !double.IsNaN(d) && d >= 0; }

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            var max = ((PercentBox)d).Max;
            var v = (double)baseValue;
            if (v > max) { Log("coerce: " + v.ToString("0.#") + " -> " + max); return max; }
            return v;
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Log("changed: " + e.OldValue + " -> " + e.NewValue);
        }

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(Brushes.WhiteSmoke, new Pen(Brushes.Gray, 1), new Rect(0, 0, ActualWidth, ActualHeight));
            var max = Max <= 0 ? 1 : Max;
            dc.DrawRectangle(Brushes.SeaGreen, null, new Rect(0, 0, ActualWidth * Value / max, ActualHeight));
        }
    }

    public partial class DependencyPropertyDemo : UserControl
    {
        public DependencyPropertyDemo()
        {
            InitializeComponent();
            Action<string> handler = s => log.AppendText(s + Environment.NewLine);
            PercentBox.Logged += handler;
            Unloaded += (s, e) => PercentBox.Logged -= handler;
        }

        private void OnSetNegative(object sender, RoutedEventArgs e)
        {
            try { box.Value = -5; }
            catch (Exception ex) { log.AppendText("Исключение: " + ex.GetType().Name + Environment.NewLine); }
        }

        private void OnClear(object sender, RoutedEventArgs e)
        {
            box.ClearValue(PercentBox.ValueProperty);
            log.AppendText("ClearValue — вернулось значение по умолчанию (привязка тоже снята)" + Environment.NewLine);
        }
    }
}
