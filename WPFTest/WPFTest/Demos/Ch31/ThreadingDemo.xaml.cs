/*
КОНСПЕКТ. Гл. 31. Многопоточность

Многопоточность - одновременное выполнение нескольких фрагментов кода; цель - отзывчивый интерфейс, не "замораживающийся" при долгой работе.
Модель "аренды потоков" (thread rental): задумывалась как доступ к UI из любого потока с группами объектов под общей блокировкой (контекстом); от неё отказались.
Сейчас - однопоточный апартамент (STA), как в Windows Forms. Элементы WPF обладают потоковой родственностью (thread affinity): поток-создатель владеет ими, другие потоки напрямую с ними работать не могут. Такие объекты наследуются от DispatcherObject (проверка потока: CheckAccess()/VerifyAccess()). Обычно всё приложение работает в одном потоке; отдельные потоки для разных окон допустимы, но встречаются редко.
Диспетчер (System.Windows.Threading.Dispatcher): владеет потоком приложения и очередью элементов работы, выполняет их по одному; создаётся при создании первого DispatcherObject в потоке (несколько потоков -> несколько диспетчеров); Dispatcher.CurrentDispatcher; у диспетчера есть события о необработанных исключениях и завершении.
Обращение к элементу (например TextBox) из чужого потока вызывает исключение через VerifyAccess(). Исправление: получить диспетчер объекта и вызвать BeginInvoke(DispatcherPriority.Normal, ...) - асинхронно передаёт код в поток диспетчера. Invoke() - то же, но вызывающий поток ждёт выполнения. Всё, выполняемое в потоке диспетчера, занимает его - интерфейс замирает, поэтому долгую работу выполняют в фоновом потоке.
BackgroundWorker (с .NET 2.0, годится и для WPF): для одной асинхронной задачи от начала до конца; события хода выполнения (ReportProgress/ProgressChanged) и отмены (CancelAsync); детали многопоточности скрыты. Для задач, живущих всё время работы приложения или взаимодействующих с ним, нужны другие средства (потоки Thread).
Вне книги, но использовано в демо: DispatcherTimer, Task + TaskScheduler.FromCurrentSynchronizationContext, Thread.Sleep для блокировки.
*/

using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace WpfTest.Demos
{
    public partial class ThreadingDemo : UserControl
    {
        private DispatcherTimer timer;

        public ThreadingDemo()
        {
            InitializeComponent();
            Unloaded += (s, e) => { if (timer != null) timer.Stop(); };
        }

        private void Print(string s)
        {
            log.AppendText(string.Format("[поток {0}] {1}{2}", Thread.CurrentThread.ManagedThreadId, s, Environment.NewLine));
        }

        private void OnBlock(object sender, RoutedEventArgs e)
        {
            Print("Блокирую UI-поток на 3 секунды — окно не отвечает");
            Thread.Sleep(3000);
            Print("Готово");
        }

        // BackgroundWorker сам маршалит ProgressChanged/RunWorkerCompleted в UI-поток
        private void OnBackground(object sender, RoutedEventArgs e)
        {
            var worker = new BackgroundWorker { WorkerReportsProgress = true };
            worker.DoWork += (s, a) =>
            {
                for (int i = 1; i <= 100; i++) { Thread.Sleep(20); ((BackgroundWorker)s).ReportProgress(i); }
            };
            worker.ProgressChanged += (s, a) => progress.Value = a.ProgressPercentage;
            worker.RunWorkerCompleted += (s, a) => Print("BackgroundWorker завершён");
            Print("BackgroundWorker запущен");
            worker.RunWorkerAsync();
        }

        private void OnThreadDispatcher(object sender, RoutedEventArgs e)
        {
            Print("Запуск потока вручную");
            new Thread(() =>
            {
                for (int i = 1; i <= 100; i++)
                {
                    Thread.Sleep(20);
                    var value = i;
                    // Асинхронная отправка в очередь UI-потока
                    Dispatcher.BeginInvoke(new Action(() => progress.Value = value));
                }
                Dispatcher.BeginInvoke(new Action(() => Print("Поток закончил, лог пишется в UI-потоке")));
            }) { IsBackground = true }.Start();
        }

        private void OnWrongThread(object sender, RoutedEventArgs e)
        {
            var t = new Thread(() =>
            {
                try { progress.Value = 50; }
                catch (InvalidOperationException ex)
                {
                    var msg = ex.Message;
                    Dispatcher.BeginInvoke(new Action(() => Print("Ожидаемая ошибка: " + msg)));
                }
            });
            t.Start();
        }

        private void OnTimer(object sender, RoutedEventArgs e)
        {
            if (timer != null) timer.Stop();
            var n = 0;
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            timer.Tick += (s, a) => { progress.Value = (n += 5); if (n >= 100) { timer.Stop(); Print("DispatcherTimer остановлен (тики — в UI-потоке)"); } };
            progress.Value = 0;
            timer.Start();
        }

        private void OnTask(object sender, RoutedEventArgs e)
        {
            var ui = TaskScheduler.FromCurrentSynchronizationContext();
            Print("Task запущена");
            Task.Factory.StartNew(() => { Thread.Sleep(1500); return DateTime.Now.ToLongTimeString(); })
                .ContinueWith(t => Print("Продолжение выполнено в UI-потоке, результат: " + t.Result), ui);
        }
    }
}
