/*
КОНСПЕКТ. Гл. 15-16. Анимация

Анимация изменяет значение свойства зависимости по времени. Класс анимации существует для типа свойства: DoubleAnimation, ColorAnimation, PointAnimation, ThicknessAnimation, ObjectAnimationUsingKeyFrames и т.д. Свойство анимации-значений: From, To, By; Duration, BeginTime, SpeedRatio, AccelerationRatio/DecelerationRatio, AutoReverse (обратный ход; общая длительность удваивается), RepeatBehavior (Forever, число, время), FillBehavior (HoldEnd / Stop).
Запуск в коде: element.BeginAnimation(Property, анимация); BeginAnimation(Property, null) снимает анимацию. После остановки значение возвращается к базовому (чтобы зафиксировать - установить его вручную).
Storyboard: набор анимаций с Storyboard.TargetName/TargetProperty (путь вида (Canvas.Left), (UIElement.RenderTransform).(ScaleTransform.ScaleX)). Запускается Begin(контейнер, true) (управляемая раскадровка), затем Pause/Resume/Stop/Seek/SetSpeedRatio/Remove. Раскадровка в XAML: EventTrigger -> BeginStoryboard (Name для управления: PauseStoryboard, ResumeStoryboard, StopStoryboard, SeekStoryboard).
События: Completed, CurrentStateInvalidated, CurrentTimeInvalidated.
Ключевые кадры: ...UsingKeyFrames; кадры Linear, Discrete, Spline (KeySpline), Easing; KeyTime (Uniform, Paced, TimeSpan, Percent).
Easing: функции BackEase, BounceEase, CircleEase, CubicEase, ElasticEase, ExponentialEase, PowerEase, QuadraticEase, QuarticEase, QuinticEase, SineEase, EasingMode EaseIn/EaseOut/EaseInOut.
Покадровая анимация: CompositionTarget.Rendering - событие перед каждым кадром (обязательно отписываться). Таймеры - DispatcherTimer.
Производительность: Timeline.DesiredFrameRate ограничивает частоту кадров анимации.
*/

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace WpfTest.Demos
{
    /// <summary>Главы 15–16: раскадровки, ключевые кадры, easing, анимация из кода, покадровая анимация.</summary>
    public partial class AnimationDemo : UserControl
    {
        private Storyboard slide;
        private double t;

        public AnimationDemo()
        {
            InitializeComponent();
            slide = (Storyboard)Resources["slide"];
            Unloaded += (s, e) => CompositionTarget.Rendering -= OnRendering; // чтобы не течь
        }

        // isControllable=true — иначе Pause/Resume/Stop выбросят исключение
        private void OnBegin(object sender, RoutedEventArgs e) { slide.Begin(this, true); }
        private void OnPause(object sender, RoutedEventArgs e) { slide.Pause(this); }
        private void OnResume(object sender, RoutedEventArgs e) { slide.Resume(this); }
        private void OnStop(object sender, RoutedEventArgs e) { slide.Stop(this); }
        private void OnSpeedChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (slide != null) try { slide.SetSpeedRatio(this, e.NewValue); } catch (InvalidOperationException) { /* ещё не запущена */ }
        }

        private void OnKeyFrames(object sender, RoutedEventArgs e)
        {
            var anim = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromSeconds(3) };
            anim.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
            anim.KeyFrames.Add(new EasingDoubleKeyFrame(250, KeyTime.FromPercent(0.4), new ElasticEase { Oscillations = 2 }));
            anim.KeyFrames.Add(new DiscreteDoubleKeyFrame(100, KeyTime.FromPercent(0.7)));
            anim.KeyFrames.Add(new SplineDoubleKeyFrame(350, KeyTime.FromPercent(1), new KeySpline(0, 1, 1, 0)));
            kf.BeginAnimation(Canvas.LeftProperty, anim);
        }

        private void OnCodeAnim(object sender, RoutedEventArgs e)
        {
            var anim = new DoubleAnimation(40, 400, TimeSpan.FromSeconds(1.5))
            {
                AutoReverse = true,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };
            grow.BeginAnimation(FrameworkElement.WidthProperty, anim);
        }

        private void OnFrameOn(object sender, RoutedEventArgs e) { CompositionTarget.Rendering += OnRendering; }
        private void OnFrameOff(object sender, RoutedEventArgs e) { CompositionTarget.Rendering -= OnRendering; }

        // Вызывается перед каждым кадром отрисовки (~60 раз в секунду)
        private void OnRendering(object sender, EventArgs e)
        {
            t += 0.05;
            Canvas.SetLeft(ball, 200 + 180 * Math.Sin(t));
            Canvas.SetTop(ball, 20 + 15 * Math.Cos(t * 2));
        }
    }
}
