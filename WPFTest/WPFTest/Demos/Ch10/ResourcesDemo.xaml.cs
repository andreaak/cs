/*
КОНСПЕКТ. Гл. 10. Ресурсы

Ресурс - именованный объект в ResourceDictionary (FrameworkElement.Resources, Application.Resources). Ключ x:Key (для стилей без ключа - TargetType, неявный стиль).
Поиск: от элемента вверх по дереву -> Application.Resources -> системные ресурсы (SystemColors, SystemFonts, SystemParameters; ключи через {x:Static}).
StaticResource: значение берётся один раз при загрузке XAML, ресурс должен быть объявлен выше по документу. Статические ресурсы всегда загружаются при создании окна, динамические - при первом использовании (иногда это ускоряет начальную загрузку).
DynamicResource: подписка на изменения, ресурс может быть объявлен позже и заменяться на лету (темы, системные цвета). Применим только к свойствам зависимости.
Разделяемость: по умолчанию ресурс - один экземпляр на все использования; x:Shared="False" создаёт отдельный экземпляр на каждое использование (нужно, если экземпляры будут изменяться по отдельности).
Доступ из кода: FindResource (исключение, если нет), TryFindResource (null), Resources["key"], Application.Current.Resources.
Словари: <ResourceDictionary Source="Файл.xaml"/>; объединение через MergedDictionaries (порядок: поздние переопределяют ранние). Подключение при запуске в App.xaml и на лету в коде.
Файл словаря в другой сборке: pack://application:,,,/Asm;component/Файл.xaml или относительный /Asm;component/....
Ресурсы бывают любые типы: кисти, стили, шаблоны, геометрии, строки (sys:String), числа (sys:Double), конвертеры.
Темы: стиль по умолчанию пользовательского элемента лежит в словаре generic.xaml в папке Themes (гл. 18).
*/

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfTest.Demos
{
    public partial class ResourcesDemo : UserControl
    {
        private bool themeLoaded;

        public ResourcesDemo()
        {
            InitializeComponent();
            // Ресурс уровня приложения (виден во всех окнах); убираем в Unloaded
            Application.Current.Resources["appGreeting"] = "Привет из Application.Resources";
            Unloaded += (s, e) => Application.Current.Resources.Remove("appGreeting");
        }

        private void OnChange(object sender, RoutedEventArgs e)
        {
            // SolidColorBrush из ресурса может быть заморожен (Freezable); заменяем ресурс целиком
            Resources["accent"] = new SolidColorBrush(Colors.DarkOrchid);
            info.Text = "Resources[\"accent\"] заменён. DynamicResource обновился, StaticResource — нет.";
        }

        private void OnUnshared(object sender, RoutedEventArgs e)
        {
            var a = FindResource("unshared");
            var b = FindResource("unshared");
            info.Text = "ReferenceEquals(a, b) = " + ReferenceEquals(a, b) + "  (для x:Shared=False всегда False)";
        }

        private void OnAppResource(object sender, RoutedEventArgs e)
        {
            info.Text = "FindResource: " + FindResource("appGreeting") + "; TryFindResource(\"nope\") = " + (TryFindResource("nope") ?? "null");
        }

        private void OnTheme(object sender, RoutedEventArgs e)
        {
            if (themeLoaded) return;
            themeLoaded = true;
            // Словарь можно загрузить из отдельного XAML-файла по pack URI и подключить в любой момент
            var dict = new ResourceDictionary { Source = new System.Uri("/WpfTest;component/Demos/Ch10/ThemeDictionary.xaml", System.UriKind.Relative) };
            Resources.MergedDictionaries.Add(dict);
            info.Text = "ThemeDictionary.xaml подключён — стиль themedButton начал действовать.";
        }
    }
}
