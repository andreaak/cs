/*
КОНСПЕКТ. Гл. 13. Классы Geometry и Drawing

Geometry - описание формы без отрисовки (нет Fill/Stroke). Использование: Path.Data, UIElement.Clip, GeometryDrawing.Geometry.
Типы: LineGeometry, RectangleGeometry (RadiusX/Y), EllipseGeometry (Center, RadiusX/Y), GeometryGroup (FillRule EvenOdd/Nonzero), CombinedGeometry (GeometryCombineMode: Union, Intersect, Xor, Exclude), PathGeometry (Figures = PathFigure: StartPoint, IsClosed, IsFilled; Segments = LineSegment, ArcSegment, BezierSegment, QuadraticBezierSegment, PolyLineSegment, PolyBezierSegment), StreamGeometry (облегчённый, только для чтения эквивалент PathGeometry: экономит память, но созданный объект изменить нельзя).
Мини-язык путей (Path.Data="..."): M x,y (начало), L (линия), H/V, C (кубическая кривая Безье), S, Q, T, A (дуга), Z (замкнуть); строчные = относительные координаты; F0/F1 - FillRule.
Drawing - абстрактный класс рисунка (дополняет Geometry): GeometryDrawing (Geometry + Brush + Pen), ImageDrawing (ImageSource, Rect), VideoDrawing (Player, Rect; гл. 26). Отображение рисунка: DrawingImage (как Source у Image), DrawingBrush, DrawingVisual; Pen задаёт кисть и толщину контура.
DrawingContext (RenderOpen): DrawLine, DrawRectangle, DrawEllipse, DrawGeometry, DrawText (FormattedText), DrawImage, PushTransform/PushClip/PushOpacity/Pop.
Растровые и векторные картинки: Image + BitmapImage; DrawingImage масштабируется без потерь.
Классы Geometry наследуются от Freezable (через базовый класс Geometry).
*/

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfTest.Demos
{
    public partial class GeometryDrawingDemo : UserControl
    {
        public GeometryDrawingDemo()
        {
            InitializeComponent();
            mode.ItemsSource = Enum.GetValues(typeof(GeometryCombineMode));
            mode.SelectedIndex = 0;
            drawn.Source = BuildStar();
        }

        private void OnModeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (mode.SelectedItem == null) return;
            combined.Data = new CombinedGeometry(
                (GeometryCombineMode)mode.SelectedItem,
                new EllipseGeometry(new Point(50, 45), 35, 35),
                new EllipseGeometry(new Point(90, 45), 35, 35));
        }

        // StreamGeometry — лёгкая версия PathGeometry, заполняется через контекст; результат оборачиваем в DrawingImage
        private static ImageSource BuildStar()
        {
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                const double cx = 70, cy = 50, outer = 45, inner = 18;
                for (int i = 0; i < 10; i++)
                {
                    var r = i % 2 == 0 ? outer : inner;
                    var a = -Math.PI / 2 + i * Math.PI / 5;
                    var p = new Point(cx + r * Math.Cos(a), cy + r * Math.Sin(a));
                    if (i == 0) ctx.BeginFigure(p, true, true); else ctx.LineTo(p, true, false);
                }
            }
            geometry.Freeze();
            var drawing = new GeometryDrawing(Brushes.Orange, new Pen(Brushes.Brown, 2), geometry);
            var image = new DrawingImage(drawing);
            image.Freeze();
            return image;
        }
    }
}
