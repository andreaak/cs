/*
КОНСПЕКТ. Гл. 7. Класс Application

Каждое приложение WPF представлено одним объектом Application (Application.Current); Main() создаёт его и вызывает Run() (можно передать главное окно); App.xaml - определение приложения. Application отслеживает все открытые окна.
StartupUri указывает стартовое окно; без него окно создаётся в OnStartup.
События Application (табл. 7.2): Startup (после Run(), перед показом главного окна; StartupEventArgs), Exit (последнее событие, отменить остановку нельзя; можно задать целочисленный код выхода Run()), SessionEnding (выход из системы или выключение; ReasonSessionEnding, Cancel), Activated/Deactivated (переключение на окна приложения и с них), DispatcherUnhandledException (необработанное исключение в главном потоке; Handled=true допустим, только если приложение осталось в корректном состоянии). Обрабатывать можно подпиской (в т.ч. атрибутом в App.xaml) или переопределением защищённых методов (OnStartup и др.).
ShutdownMode (табл. 7.1): OnLastWindowClose (по умолчанию; MainWindow остаётся ссылаться на закрытое окно), OnMainWindowClose (традиционный: пока открыто главное окно; остальные окна закрываются автоматически), OnExplicitShutdown (до вызова Application.Shutdown()). Application.Shutdown() завершает приложение немедленно при любом режиме.
Application.Current доступен из любого места кода: Application.Current.MainWindow даёт простейшее взаимодействие между окнами (приведение к своему типу окна). Application.Resources - ресурсы уровня приложения.
Ресурсы сборки: Build Action Resource (встраивается в сборку) или Content (файл рядом, Copy to Output). Pack URI: pack://application:,,,/Путь (текущая сборка) и pack://application:,,,/Asm;component/Путь (другая сборка); относительные URI допустимы внутри XAML. Application.GetResourceStream, LoadComponent.
Экран заставки: SplashScreen (Build Action SplashScreen).
Локализация: LocBaml, Uid-атрибуты, ресурсы-спутники.
Системные параметры: SystemColors, SystemFonts, SystemParameters.
*/

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace WpfTest.Demos
{
    /// <summary>Класс Application: свойства, окна, необработанные исключения, pack URI (глава 7).</summary>
    public partial class ApplicationDemo : UserControl
    {
        public ApplicationDemo()
        {
            InitializeComponent();
            var app = Application.Current;
            info.Text = "Application.Current : " + app.GetType().FullName + Environment.NewLine +
                        "ShutdownMode        : " + app.ShutdownMode + Environment.NewLine +
                        "MainWindow          : " + app.MainWindow.Title + Environment.NewLine +
                        "Dispatcher thread   : " + app.Dispatcher.Thread.ManagedThreadId;

            // Подписка на необработанные исключения всего приложения; снимаем при выгрузке демо
            DispatcherUnhandledExceptionEventHandler h = (s, args) =>
            {
                Print("Перехвачено на уровне Application: " + args.Exception.Message);
                args.Handled = true; // приложение не падает
            };
            app.DispatcherUnhandledException += h;
            Unloaded += (s, args) => app.DispatcherUnhandledException -= h;
        }

        private void Print(string s) { output.AppendText(s + Environment.NewLine); }

        private void OnSetProp(object sender, RoutedEventArgs e)
        {
            var props = Application.Current.Properties;
            props["counter"] = (props.Contains("counter") ? (int)props["counter"] : 0) + 1;
            Print("Application.Properties[\"counter\"] = " + props["counter"] + " (общий словарь для всех окон)");
        }

        private void OnOpenWindow(object sender, RoutedEventArgs e)
        {
            foreach (Window w in Application.Current.Windows) Print("Window: " + w.GetType().Name + " \"" + w.Title + "\"");
        }

        private void OnThrow(object sender, RoutedEventArgs e)
        {
            // Бросаем из отложенного вызова, чтобы исключение дошло до диспетчера
            Dispatcher.BeginInvoke(new Action(() => { throw new InvalidOperationException("тестовое исключение"); }));
        }

        private void OnPack(object sender, RoutedEventArgs e)
        {
            var uri = new Uri("pack://application:,,,/WpfTest;component/MainWindow.xaml");
            Print("Скомпилированный в BAML ресурс: " + uri);
            Print("Он также доступен как относительный: /MainWindow.xaml (Application.LoadComponent / Frame.Source)");
        }

        private void OnThemeColors(object sender, RoutedEventArgs e)
        {
            Print("SystemColors.ControlBrush       : " + SystemColors.ControlBrush);
            Print("SystemParameters.PrimaryScreen  : " + SystemParameters.PrimaryScreenWidth + "x" + SystemParameters.PrimaryScreenHeight);
            Print("SystemParameters.WorkArea       : " + SystemParameters.WorkArea);
            Print("SystemFonts.MessageFontFamily   : " + SystemFonts.MessageFontFamily);
        }
    }
}
