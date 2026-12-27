using System.Collections.Generic;
using WpfTest.Demos;

namespace WpfTest.Infrastructure
{
    /// <summary>
    /// Реестр демо. Чтобы добавить новое: создать UserControl в Demos\ChNN и добавить строку сюда.
    /// Файлы в Demos\ подхватываются csproj по маске.
    /// </summary>
    public static class DemoCatalog
    {
        public static readonly IList<DemoInfo> All = new List<DemoInfo>
        {
            new DemoInfo("Гл. 2 XAML", "Основы XAML", "Конвертеры типов, элементы свойств, расширения разметки, присоединённые свойства, XamlReader.", typeof(XamlBasicsDemo)),
            new DemoInfo("Гл. 3 Компоновка", "Контейнеры компоновки", "StackPanel, WrapPanel, DockPanel, Grid (Auto/*/SharedSizeGroup/GridSplitter/Span), UniformGrid, Canvas.", typeof(LayoutDemo)),
            new DemoInfo("Гл. 4 Свойства зависимости", "Собственное DependencyProperty", "Регистрация, значение по умолчанию, Validate/Coerce/Changed-колбэки, привязка и ClearValue.", typeof(DependencyPropertyDemo)),
            new DemoInfo("Гл. 5 События", "Маршрутизируемые события и ввод", "Туннелирование/всплытие, Handled, источник события, клавиатура, мышь, захват мыши.", typeof(RoutedEventsDemo)),
            new DemoInfo("Гл. 6 Элементы управления", "Каталог элементов управления", "Содержимое, контейнеры, текстовые, списки, диапазоны, календарь, вкладки, шрифты, курсоры.", typeof(ControlsDemo)),
            new DemoInfo("Гл. 7 Application", "Класс Application", "Application.Current, Properties, окна, необработанные исключения, pack URI, системные параметры.", typeof(ApplicationDemo)),
            new DemoInfo("Гл. 8 Привязка элементов", "Привязка элемент–элемент", "Режимы, UpdateSourceTrigger, конвертеры, MultiBinding, RelativeSource, FallbackValue, привязка из кода.", typeof(ElementBindingDemo)),
            new DemoInfo("Гл. 9 Команды", "Команды", "RoutedUICommand, CommandBinding, CanExecute, жесты, CommandParameter, встроенные команды.", typeof(CommandsDemo)),
            new DemoInfo("Гл. 10 Ресурсы", "Ресурсы", "StaticResource vs DynamicResource, x:Shared, ресурсы приложения и системы, MergedDictionaries на лету.", typeof(ResourcesDemo)),
            new DemoInfo("Гл. 11 Стили", "Стили, триггеры, поведения", "Неявные/именованные стили, BasedOn, Trigger/MultiTrigger/DataTrigger/EventTrigger, EventSetter, присоединённое поведение.", typeof(StylesTriggersDemo)),
            new DemoInfo("Гл. 12 Фигуры и кисти", "Фигуры, кисти, трансформации", "Shape-классы, градиенты, DrawingBrush, VisualBrush, RenderTransform, OpacityMask.", typeof(ShapesBrushesDemo)),
            new DemoInfo("Гл. 13 Geometry и Drawing", "Геометрия и рисунки", "Мини-язык Path, CombinedGeometry, DrawingImage, Clip, StreamGeometry.", typeof(GeometryDrawingDemo)),
            new DemoInfo("Гл. 14 Эффекты и Visual", "Эффекты, DrawingVisual, WriteableBitmap", "BlurEffect, DropShadowEffect, лёгкие визуальные объекты с hit-testing, попиксельный вывод.", typeof(EffectsVisualDemo)),
            new DemoInfo("Гл. 15–16 Анимация", "Анимация", "Storyboard, EventTrigger, easing, ключевые кадры, анимация из кода, покадровая (CompositionTarget.Rendering).", typeof(AnimationDemo)),
            new DemoInfo("Гл. 17 Шаблоны", "Шаблоны элементов управления", "ControlTemplate, TemplateBinding, ContentPresenter, триггеры шаблона, PART_*, визуальное дерево.", typeof(ControlTemplateDemo)),
            new DemoInfo("Гл. 18 Пользовательские элементы", "UserControl и своя панель", "NumericUpDown (DP + RoutedEvent + Coerce) и RadialPanel (MeasureOverride/ArrangeOverride).", typeof(CustomControlsDemo)),
            new DemoInfo("Гл. 19–20 Привязка данных", "Привязка к объектам и коллекциям", "INotifyPropertyChanged, ObservableCollection, DataTemplate, конвертеры, IDataErrorInfo, ValidationRule, шаблон ошибки.", typeof(DataBindingDemo)),
            new DemoInfo("Гл. 21 Представления данных", "ICollectionView", "Фильтрация, сортировка, группировка, текущий элемент и навигация по нему.", typeof(CollectionViewDemo)),
            new DemoInfo("Гл. 22 ListView, TreeView, DataGrid", "Списки, деревья, таблицы", "GridView с шаблонами ячеек, HierarchicalDataTemplate, DataGrid с разными типами колонок.", typeof(ListTreeGridDemo)),
            new DemoInfo("Гл. 23 Окна", "Окна и диалоги", "ShowDialog/DialogResult, Owner, непрямоугольные окна, DragMove, стандартные диалоги.", typeof(WindowsDemo)),
            new DemoInfo("Гл. 24 Страницы и навигация", "Page, Frame, журнал", "Навигация между страницами, журнал назад/вперёд, KeepAlive, NavigationCommands.", typeof(NavigationDemo)),
            new DemoInfo("Гл. 25 Меню и панели", "Меню, панели инструментов, строка состояния", "Menu, ContextMenu, ToolBarTray, StatusBar, команды, редактор RichTextBox.", typeof(MenusToolbarsDemo)),
            new DemoInfo("Гл. 26 Звук и видео", "Звук и видео", "SystemSounds, SoundPlayer (WAV из памяти), MediaElement с управлением и позицией.", typeof(MediaDemo)),
            new DemoInfo("Гл. 27 3D-графика", "Viewport3D", "Камера, свет, MeshGeometry3D, материалы, трансформации и анимация в 3D.", typeof(Graphics3DDemo)),
            new DemoInfo("Гл. 28–29 Документы и печать", "Документы", "FlowDocument, RichTextBox, FixedDocument, XPS, PrintDialog.", typeof(DocumentsDemo)),
            new DemoInfo("Гл. 30 Взаимодействие", "WindowsFormsHost", "Элементы Windows Forms внутри WPF (в XAML и из кода).", typeof(WinFormsInteropDemo)),
            new DemoInfo("Гл. 31 Многопоточность", "Dispatcher и потоки", "UI-поток, BackgroundWorker, Thread + Dispatcher, DispatcherTimer, Task с UI-планировщиком.", typeof(ThreadingDemo)),
        };
    }
}
