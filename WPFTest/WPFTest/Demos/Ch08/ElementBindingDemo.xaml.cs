/*
КОНСПЕКТ. Гл. 8. Привязка элементов (Binding)

Binding связывает целевое свойство (обязательно свойство зависимости) с источником; выражение привязки пишется расширением разметки {Binding ...}. Основные свойства: ElementName, Source, RelativeSource, Path, Mode, UpdateSourceTrigger. Источник - объект с открытыми свойствами (поля и закрытые члены недоступны).
Источник: ElementName="имя" (элемент XAML), Source={StaticResource ...}, RelativeSource: Self, FindAncestor (AncestorType, AncestorLevel), TemplatedParent, PreviousData.
Path: свойство, вложенный путь A.B, индексатор [0], присоединённое свойство (Grid.Row).
Mode (табл. 8.1): OneWay, TwoWay, OneTime, OneWayToSource (данные идут от цели к источнику - способ установить свойство, не являющееся DP), Default (зависит от целевого свойства: для TextBox.Text - TwoWay). Книга советует задавать режим явно.
UpdateSourceTrigger (табл. 8.2): PropertyChanged, LostFocus, Explicit, Default. Для большинства свойств по умолчанию PropertyChanged, для TextBox.Text - LostFocus (иначе множество обновлений при вводе). Explicit: источник обновляется вручную - GetBindingExpression(свойство) -> BindingExpression.UpdateSource()/UpdateTarget().
Конвертеры значений, MultiBinding и StringFormat в этой главе не рассматриваются (см. гл. 19-20).
Множественные привязки: разные свойства одного элемента можно привязать к разным источникам (FontSize, Text, Foreground); на одно целевое свойство допустима одна привязка - для двух равноправных источников используют Mode=TwoWay (пример: ползунок и текстовое поле размера шрифта).
Привязка в коде: new Binding{Source, Path = new PropertyPath("Value"), Mode}; target.SetBinding(Свойство, binding). Удаление: BindingOperations.ClearBinding(свойство)/ClearAllBindings(элемент) (используют ClearValue).
Ошибки привязки - отдельный раздел главы (привязка к неверному пути не вызывает исключения).
Привязка к объектам, не являющимся элементами: вместо ElementName используют Source (например {x:Static SystemFonts.IconFontFamily}), RelativeSource или унаследованный DataContext (WPF ищет первый заданный вверх по дереву элементов).
Чтобы источник-объект данных уведомлял привязку об изменениях, он должен поддерживать уведомления (INotifyPropertyChanged - гл. 19).
*/

using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace WpfTest.Demos
{
    public class ColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var v = (byte)(double)value;
            return new SolidColorBrush(Color.FromRgb(v, (byte)(255 - v), 128));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public class SumConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            double x, y;
            if (double.TryParse(values[0] as string, out x) && double.TryParse(values[1] as string, out y)) return x + y;
            return "?";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public partial class ElementBindingDemo : UserControl
    {
        public ElementBindingDemo()
        {
            InitializeComponent();
            // То же, что и {Binding ElementName=src, Path=Text, StringFormat=...}
            dst.SetBinding(TextBlock.TextProperty, new Binding("Text")
            {
                Source = src,
                Mode = BindingMode.OneWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                StringFormat = "Привязано в коде: {0}"
            });
        }
    }
}
