using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace WpfTest.Demos
{
    public partial class NumericUpDown : UserControl
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(int), typeof(NumericUpDown),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, Coerce));

        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
            "Minimum", typeof(int), typeof(NumericUpDown), new PropertyMetadata(0, (d, e) => d.CoerceValue(ValueProperty)));

        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            "Maximum", typeof(int), typeof(NumericUpDown), new PropertyMetadata(100, (d, e) => d.CoerceValue(ValueProperty)));

        // Собственное маршрутизируемое событие (bubble)
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
            "ValueChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericUpDown));

        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }

        public int Value { get { return (int)GetValue(ValueProperty); } set { SetValue(ValueProperty, value); } }
        public int Minimum { get { return (int)GetValue(MinimumProperty); } set { SetValue(MinimumProperty, value); } }
        public int Maximum { get { return (int)GetValue(MaximumProperty); } set { SetValue(MaximumProperty, value); } }

        public NumericUpDown()
        {
            InitializeComponent();
            box.Text = Value.ToString(CultureInfo.CurrentCulture);
        }

        private static object Coerce(DependencyObject d, object baseValue)
        {
            var c = (NumericUpDown)d;
            return Math.Max(c.Minimum, Math.Min(c.Maximum, (int)baseValue));
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var c = (NumericUpDown)d;
            c.box.Text = ((int)e.NewValue).ToString(CultureInfo.CurrentCulture);
            c.RaiseEvent(new RoutedEventArgs(ValueChangedEvent, c));
        }

        private void OnUp(object sender, RoutedEventArgs e) { Value++; }
        private void OnDown(object sender, RoutedEventArgs e) { Value--; }

        private void OnLostFocus(object sender, RoutedEventArgs e)
        {
            int v;
            if (int.TryParse(box.Text, out v)) Value = v;
            box.Text = Value.ToString(CultureInfo.CurrentCulture);
        }
    }
}
