/*
КОНСПЕКТ. Гл. 27. Трёхмерная графика

Viewport3D (FrameworkElement) - окно в 3D-мир; Camera, Children (Visual3D: ModelVisual3D, ContainerUIElement3D, UIElement3D). IsHitTestVisible; ClipToBounds.
Система координат: к двум осям 2D добавляется ось Z.
Камеры: PerspectiveCamera (Position, LookDirection, UpDirection, FieldOfView, NearPlaneDistance, FarPlaneDistance), OrthographicCamera (Width), MatrixCamera.
Свет: AmbientLight (рассеянный), DirectionalLight (Direction, как солнце), PointLight (Position, Range, затухание), SpotLight. Без света модели чёрные.
Модель: Model3DGroup, GeometryModel3D (Geometry + Material + BackMaterial + Transform).
MeshGeometry3D: Positions (вершины), TriangleIndices (тройки индексов, порядок против часовой стрелки = лицевая сторона), Normals (для освещения), TextureCoordinates (0..1). Каждая грань с разными нормалями - отдельные вершины.
Материалы: DiffuseMaterial (рассеянное, Brush), SpecularMaterial (блик, SpecularPower), EmissiveMaterial (светится), MaterialGroup (слои).
Трансформации: Transform3DGroup, RotateTransform3D (AxisAngleRotation3D: Axis, Angle), TranslateTransform3D, ScaleTransform3D; порядок важен.
Анимация: DoubleAnimation на Angle, Position камеры и т.п.
Hit-testing: VisualTreeHelper.HitTest(viewport, point) -> RayMeshGeometry3DHitTestResult (ModelHit, MeshHit, PointHit).
Интерактив: Viewport2DVisual3D (2D-элементы на 3D-поверхности), UIElement3D.
Вращение модели мышью (Trackball) в WPF не встроено - готовые решения во внешних библиотеках (в книге упомянут Trackball).
*/

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace WpfTest.Demos
{
    public partial class Graphics3DDemo : UserControl
    {
        public Graphics3DDemo() { InitializeComponent(); }

        private void OnSpin(object sender, RoutedEventArgs e)
        {
            if (spin.IsChecked == true)
            {
                var anim = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(6)) { RepeatBehavior = RepeatBehavior.Forever };
                rotY.BeginAnimation(System.Windows.Media.Media3D.AxisAngleRotation3D.AngleProperty, anim);
            }
            else
            {
                // Остановить анимацию, сохранив текущее значение
                var current = rotY.Angle;
                rotY.BeginAnimation(System.Windows.Media.Media3D.AxisAngleRotation3D.AngleProperty, null);
                rotY.Angle = current;
            }
        }
    }
}
