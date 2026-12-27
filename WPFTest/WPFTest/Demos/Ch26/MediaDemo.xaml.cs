/*
КОНСПЕКТ. Гл. 26. Звук и видео

Три уровня:
1. SystemSounds (Asterisk, Beep, Exclamation, Hand, Question).Play() - системные звуки.
2. SoundPlayer (System.Media): только WAV, Load/Play/PlayLooping/Stop; источник - файл, URL, поток (в WPF - ресурс) ; SoundPlayerAction как действие в триггере.
3. MediaPlayer (код, без элемента интерфейса; Open(uri), Play/Pause/Stop, Volume, Balance, SpeedRatio, Position, NaturalDuration, HasVideo; события MediaOpened/Ended/Failed; рисование через VideoDrawing + DrawingContext) и MediaElement (элемент интерфейса).
MediaElement: Source, LoadedBehavior (Play по умолчанию; Manual - управление через Play/Pause/Stop), UnloadedBehavior, Stretch, StretchDirection, Position, NaturalDuration, SpeedRatio, Volume, DownloadProgress, BufferingProgress. События MediaOpened, MediaEnded, MediaFailed.
MediaTimeline + Storyboard (MediaElement управляется раскадровкой: синхронизация звука и анимации): Storyboard.TargetName у MediaTimeline; управление MediaElement в триггерах: BeginStoryboard.
Форматы: MediaElement поддерживает форматы проигрывателя Windows Media; реальная поддержка зависит от установленных кодеков. Для видео важны Stretch и StretchDirection.
Видео как кисть: VideoDrawing в DrawingBrush; эффекты и преобразования к MediaElement применимы.
Аудио, встроенное в сборку как двоичный ресурс, нужно получить потоком (гл. 7) и передать в SoundPlayer.Stream. В конце главы - краткий обзор синтеза и распознавания речи (SpeechSynthesizer).
*/

using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Microsoft.Win32;

namespace WpfTest.Demos
{
    public partial class MediaDemo : UserControl
    {
        private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };

        public MediaDemo()
        {
            InitializeComponent();
            timer.Tick += (s, e) =>
            {
                if (media.NaturalDuration.HasTimeSpan && !position.IsMouseCaptureWithin)
                    position.Value = media.Position.TotalSeconds;
            };
            Unloaded += (s, e) => { timer.Stop(); media.Close(); };
        }

        private void OnBeep(object sender, RoutedEventArgs e) { SystemSounds.Asterisk.Play(); }
        private void OnExclamation(object sender, RoutedEventArgs e) { SystemSounds.Exclamation.Play(); }

        // Генерируем синус 440 Гц в памяти как WAV и играем через SoundPlayer (WAV-аудио без файлов)
        private void OnWav(object sender, RoutedEventArgs e)
        {
            const int rate = 22050;
            var samples = new short[rate / 2];
            for (int i = 0; i < samples.Length; i++) samples[i] = (short)(8000 * Math.Sin(2 * Math.PI * 440 * i / rate));
            var ms = new MemoryStream();
            var w = new BinaryWriter(ms);
            w.Write(new[] { 'R', 'I', 'F', 'F' }); w.Write(36 + samples.Length * 2);
            w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' }); w.Write(16); w.Write((short)1); w.Write((short)1);
            w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
            w.Write(new[] { 'd', 'a', 't', 'a' }); w.Write(samples.Length * 2);
            foreach (var s in samples) w.Write(s);
            ms.Position = 0;
            new SoundPlayer(ms).Play();
        }

        private void OnOpen(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Медиа|*.mp3;*.wav;*.wma;*.wmv;*.mp4;*.avi|Все файлы|*.*" };
            if (dlg.ShowDialog() != true) return;
            media.Source = new Uri(dlg.FileName);
            media.Play();
            timer.Start();
            info.Text = dlg.FileName;
        }

        private void OnPlay(object sender, RoutedEventArgs e) { media.Play(); }
        private void OnPause(object sender, RoutedEventArgs e) { media.Pause(); }
        private void OnStop(object sender, RoutedEventArgs e) { media.Stop(); position.Value = 0; }

        private void OnOpened(object sender, RoutedEventArgs e)
        {
            position.IsEnabled = media.NaturalDuration.HasTimeSpan;
            if (position.IsEnabled) position.Maximum = media.NaturalDuration.TimeSpan.TotalSeconds;
            info.Text += string.Format("  [{0}x{1}, {2}]", media.NaturalVideoWidth, media.NaturalVideoHeight, media.NaturalDuration);
        }

        private void OnEnded(object sender, RoutedEventArgs e) { media.Stop(); position.Value = 0; }
        private void OnFailed(object sender, ExceptionRoutedEventArgs e) { info.Text = "Ошибка: " + e.ErrorException.Message; }
        private void OnSeek(object sender, DragCompletedEventArgs e) { media.Position = TimeSpan.FromSeconds(position.Value); }
    }
}
