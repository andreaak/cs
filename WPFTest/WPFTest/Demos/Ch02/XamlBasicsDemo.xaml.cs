/*
КОНСПЕКТ. Гл. 2. XAML

XAML - декларативный XML-язык создания деревьев объектов .NET. Каждый элемент = экземпляр класса (нужен публичный конструктор без параметров), каждый атрибут = свойство или событие.
Компиляция: .xaml -> BAML (двоичный ресурс сборки) + генерируемый .g.cs с частичным классом. InitializeComponent() загружает BAML и связывает именованные элементы с полями класса.
Пространства имён: xmlns (по умолчанию) = WPF; xmlns:x = язык XAML (x:Name, x:Key, x:Class, x:Static, x:Type, x:Null, x:Shared). Свои типы: xmlns:local="clr-namespace:Ns" или "clr-namespace:Ns;assembly=Asm".
Простые свойства: атрибут-строка, превращается в значение через TypeConverter (Background="Red" -> Brush, Margin="1,2,3,4" -> Thickness).
Сложные свойства: синтаксис элемента свойства <Button.Background>...</Button.Background>.
Свойство содержимого (ContentProperty): вложенное содержимое пишется без обёртки (Content у Button, Children у Panel, Items у ListBox).
Расширения разметки {...}: StaticResource, DynamicResource, Binding, x:Static, x:Type, x:Null, RelativeSource, TemplateBinding. Первый аргумент - позиционный, остальные Имя=Значение. Литерал фигурных скобок в начале строки экранируется как {}{0}.
Присоединённые свойства: Класс.Свойство="..." задаётся на дочерних элементах (Grid.Row, DockPanel.Dock, Canvas.Left), хранится в самом дочернем объекте.
Именование: x:Name создаёт поле в частичном классе (доступно после InitializeComponent). Name у FrameworkElement - то же самое.
Коллекции: вложенные элементы добавляются через Add(); словари - с обязательным x:Key.
Разбор из кода: XamlReader.Parse(строка) / XamlReader.Load(поток); обратно: XamlWriter.Save(объект).
Пробелы: по умолчанию схлопываются; xml:space="preserve" сохраняет.
Загрузка файла без компиляции: XamlReader.Load + Application.LoadComponent(Uri) для скомпилированных ресурсов.
События: обработчик назначается атрибутом (Click="Метод") - автоматическая привязка событий; подписаться можно и в коде (в книге разделы "Только код", "Код и скомпилированный XAML").
*/

using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace WpfTest.Demos
{
    public partial class XamlBasicsDemo : UserControl
    {
        public const string Version = "Значение из x:Static (const в коде)";

        public XamlBasicsDemo() { InitializeComponent(); }

        private void OnParse(object sender, RoutedEventArgs e)
        {
            const string xaml = "<Button xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Background='Gold' Margin='0,4,0,0'>Я создана из XAML-строки</Button>";
            parsed.Content = XamlReader.Parse(xaml);
        }
    }
}
