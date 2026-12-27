/*
КОНСПЕКТ. Гл. 12. Фигуры, кисти и трансформации

Shape (FrameworkElement): Rectangle (RadiusX/Y), Ellipse, Line (X1,Y1,X2,Y2), Polyline/Polygon (Points), Path (Data - Geometry). Свойства: Fill, Stroke, StrokeThickness, StrokeDashArray/StrokeDashCap, StrokeStartLineCap/EndLineCap, StrokeLineJoin, Stretch (None, Fill, Uniform, UniformToFill).
Кисти (Brush): SolidColorBrush; LinearGradientBrush (StartPoint/EndPoint в относительных 0..1, GradientStops с Offset, SpreadMethod Pad/Reflect/Repeat); RadialGradientBrush (GradientOrigin, Center, RadiusX/Y); ImageBrush; DrawingBrush (Drawing, TileMode, Viewport, ViewportUnits, Viewbox); VisualBrush (Visual - живое отображение элемента); BitmapCacheBrush (новая в WPF 4) - рисует кэшированным содержимым Visual, как VisualBrush, но эффективнее, если содержимое не меняется.
Прозрачность: Opacity (элемента), Brush.Opacity, альфа-канал цвета; OpacityMask (кисть с альфа-каналом как маска).
Трансформации (Transform): TranslateTransform, ScaleTransform, RotateTransform, SkewTransform, MatrixTransform, TransformGroup (порядок применения важен).
- RenderTransform: после компоновки, не влияет на размеры и соседей; RenderTransformOrigin (0..1) - центр.
- LayoutTransform (свойство FrameworkElement): применяется до компоновки, поэтому влияет на размеры и расположение соседей.
Эффекты пикселей см. гл. 14.
Привязка к пикселям: SnapsToDevicePixels - линии и границы без размытия.
Цвета: RGB и scRGB (гл. 6), именованные цвета, запись #AARRGGBB.
*/

using System.Windows.Controls;

namespace WpfTest.Demos
{
    public partial class ShapesBrushesDemo : UserControl
    {
        public ShapesBrushesDemo() { InitializeComponent(); }
    }
}
