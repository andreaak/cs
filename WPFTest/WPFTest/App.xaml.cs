using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using WpfTest.Infrastructure;

namespace WpfTest
{
    /// <summary>
    /// Запуск с ключом --selftest создаёт каждое демо в окне, пишет результат в selftest.txt
    /// (рядом с exe) и завершается. Удобно для быстрой проверки, что все XAML-файлы загружаются.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            if (e.Args.Contains("--selftest"))
                Dispatcher.BeginInvoke(new Action(SelfTest), DispatcherPriority.ApplicationIdle);
        }

        private void SelfTest()
        {
            var report = new StringBuilder();
            foreach (var info in DemoCatalog.All)
            {
                try
                {
                    var w = new Window { Width = 800, Height = 600, Content = Activator.CreateInstance(info.Type), ShowInTaskbar = false };
                    w.Show();
                    w.UpdateLayout();
                    w.Dispatcher.Invoke(new Action(() => { }), DispatcherPriority.ApplicationIdle);
                    w.Close();
                    report.AppendLine("OK    " + info.Title);
                }
                catch (Exception ex)
                {
                    report.AppendLine("FAIL  " + info.Title + ": " + ex);
                }
            }
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "selftest.txt"), report.ToString());
            Shutdown();
        }
    }
}
