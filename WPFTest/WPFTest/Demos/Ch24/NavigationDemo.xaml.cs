/*
КОНСПЕКТ. Гл. 24. Страницы и навигация

Page - содержимое для хоста навигации: NavigationWindow (окно с кнопками), Frame (в любом контейнере), браузер (XBAP), Page.Title, ShowsNavigationUI, KeepAlive (сохранять состояние страницы в журнале; иначе создаётся заново), NavigationService.
Навигация: Navigate(Uri/объект); Source = "Page.xaml"; Hyperlink NavigateUri="Page2.xaml" (также "#фрагмент" и параметры в URI); GoBack/GoForward/Refresh/StopLoading; CanGoBack/CanGoForward; свойство NavigationService (доступно после Loaded). Навигация на объект: любой объект-содержимое.
События NavigationService: Navigating (Cancel), Navigated, NavigationProgress, NavigationFailed, NavigationStopped, LoadCompleted, FragmentNavigation.
Журнал: Journal (BackStack, ForwardStack, RemoveBackEntry), JournalOwnership ("OwnsJournal" - у Frame собственный журнал), собственные данные состояния - CustomContentState и JournalEntry.
Передача данных: через конструктор страницы, свойства, Application.Properties, Navigate(uri, state); возврат данных - PageFunction<T> (Return, OnReturn, RemoveFromJournal).
Команды: NavigationCommands.BrowseBack/BrowseForward/Refresh.
Приложения XBAP (браузер): ограниченные права (Internet zone), Page как корень, не Window; ClickOnce развёртывание; WebBrowser - встроенный браузер (Navigate, NavigateToString, ObjectForScripting).
Frame.NavigationUIVisibility Visible/Hidden/Automatic.
*/

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Navigation;

namespace WpfTest.Demos
{
    /// <summary>Страница, умеющая переходить на другие страницы и передавать данные (глава 24).</summary>
    public class DemoPage : Page
    {
        private readonly int number;
        private readonly TextBox note = new TextBox { Margin = new Thickness(0, 6, 0, 0) };

        public DemoPage(int number)
        {
            this.number = number;
            Title = "Страница " + number;
            KeepAlive = false; // для true состояние страницы сохранялось бы при возврате
            var panel = new StackPanel { Margin = new Thickness(12) };
            panel.Children.Add(new TextBlock { Text = "Страница " + number, FontSize = 22 });
            panel.Children.Add(new TextBlock { Text = "Введи текст и перейди дальше — вернувшись, увидишь, что пусто (KeepAlive=false).", TextWrapping = TextWrapping.Wrap });
            panel.Children.Add(note);

            var link = new Hyperlink(new Run("Перейти на страницу " + (number + 1)));
            link.Click += (s, e) => NavigationService.Navigate(new DemoPage(number + 1));
            panel.Children.Add(new TextBlock(link) { Margin = new Thickness(0, 8, 0, 0) });

            var back = new Hyperlink(new Run("GoBack()"));
            back.Click += (s, e) => { if (NavigationService.CanGoBack) NavigationService.GoBack(); };
            panel.Children.Add(new TextBlock(back));
            Content = panel;
        }
    }

    public partial class NavigationDemo : UserControl
    {
        public NavigationDemo()
        {
            InitializeComponent();
            frame.Navigate(new DemoPage(1));
        }

        private void OnHome(object sender, RoutedEventArgs e) { frame.Navigate(new DemoPage(1)); }
        private void OnObject(object sender, RoutedEventArgs e) { frame.Navigate("Строка тоже может быть содержимым Frame"); }

        private void OnNavigated(object sender, NavigationEventArgs e)
        {
            status.Text = "Navigated: " + e.Content + "; CanGoBack=" + frame.CanGoBack + "; CanGoForward=" + frame.CanGoForward;
        }
    }
}
