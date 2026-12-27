/*
КОНСПЕКТ. Гл. 14. Эффекты и класс Visual

Эффекты (UIElement.Effect): BlurEffect (Radius, KernelType), DropShadowEffect (Color, BlurRadius, ShadowDepth, Direction, Opacity). Аппаратные эффекты - на основе шейдеров пикселей (Pixel Shader 2.0, ShaderEffect: свойство-регистр RegisterPixelShaderSamplerProperty). Программная отрисовка, если нет GPU.
BitmapEffect - наследие первой версии WPF: растровые эффекты реализованы в неуправляемом коде (нужно полное доверие, в XBAP нельзя), всегда рисуются программно без GPU (медленно), не поддерживают построителей текстур. Не путать с Effect.
Visual - базовый класс всего отображаемого: Visual -> UIElement -> FrameworkElement; DrawingVisual - лёгкий, без макета/событий/ввода (RenderOpen, DrawingContext).
Свой хост визуалов: наследник FrameworkElement с переопределением VisualChildrenCount и GetVisualChild(int); AddVisualChild/RemoveVisualChild.
Hit-testing: VisualTreeHelper.HitTest(visual, point) - один результат; перегрузка с HitTestResultCallback - все попадания; GeometryHitTestParameters - проверка областью.
Дерево визуалов: VisualTreeHelper.GetChildrenCount/GetChild/GetParent; LogicalTreeHelper для логического дерева.
Растровые картинки: BitmapSource -> BitmapImage (загрузка), WriteableBitmap (изменяемый; WritePixels, PixelFormats).
*/

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfTest.Demos
{
    /// <summary>Лёгкий визуальный элемент: хостит DrawingVisual-ы, без стоимости FrameworkElement (глава 14).</summary>
    public class VisualHost : FrameworkElement
    {
        private readonly List<DrawingVisual> visuals = new List<DrawingVisual>();

        public DrawingVisual Add(Rect rect, Brush brush, bool ellipse)
        {
            var v = new DrawingVisual();
            using (var dc = v.RenderOpen())
            {
                if (ellipse) dc.DrawEllipse(brush, new Pen(Brushes.Black, 1), new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2), rect.Width / 2, rect.Height / 2);
                else dc.DrawRectangle(brush, new Pen(Brushes.Black, 1), rect);
            }
            visuals.Add(v);
            AddVisualChild(v);
            AddLogicalChild(v);
            return v;
        }

        protected override int VisualChildrenCount { get { return visuals.Count; } }
        protected override Visual GetVisualChild(int index) { return visuals[index]; }

        public DrawingVisual HitTestVisual(Point p)
        {
            var result = VisualTreeHelper.HitTest(this, p);
            return result == null ? null : result.VisualHit as DrawingVisual;
        }
    }

    public partial class EffectsVisualDemo : UserControl
    {
        private readonly VisualHost host = new VisualHost();
        private readonly Dictionary<DrawingVisual, string> names = new Dictionary<DrawingVisual, string>();
        private readonly Random rnd = new Random();

        public EffectsVisualDemo()
        {
            InitializeComponent();
            names[host.Add(new Rect(20, 20, 80, 80), Brushes.Tomato, false)] = "красный квадрат";
            names[host.Add(new Rect(130, 30, 90, 90), Brushes.SteelBlue, true)] = "синий круг";
            names[host.Add(new Rect(250, 40, 100, 60), Brushes.Gold, false)] = "жёлтый прямоугольник";
            canvasHost.Child = host;
            host.MouseDown += OnHostMouseDown;
            OnRegen(null, null);
        }

        private void OnHostMouseDown(object sender, MouseButtonEventArgs e)
        {
            var v = host.HitTestVisual(e.GetPosition(host));
            hit.Text = v == null ? "Мимо" : "Попали в: " + names[v];
        }

        private void OnRegen(object sender, RoutedEventArgs e)
        {
            const int w = 256, h = 128;
            var wb = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
            var pixels = new byte[w * h * 4];
            double ox = rnd.NextDouble() * 10, oy = rnd.NextDouble() * 10;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var v = (Math.Sin((x + ox) / 12.0) + Math.Cos((y + oy) / 9.0) + 2) / 4;
                    var i = (y * w + x) * 4;
                    pixels[i] = (byte)(255 * v);            // B
                    pixels[i + 1] = (byte)(255 * (1 - v));  // G
                    pixels[i + 2] = (byte)(128 + 100 * v);  // R
                    pixels[i + 3] = 255;                    // A
                }
            wb.WritePixels(new Int32Rect(0, 0, w, h), pixels, w * 4, 0);
            bmp.Source = wb;
        }
    }
}
