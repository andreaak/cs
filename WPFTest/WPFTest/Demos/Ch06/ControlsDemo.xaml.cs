/*
КОНСПЕКТ. Гл. 6. Элементы управления

Иерархия: UIElement -> FrameworkElement -> Control. Control добавляет Foreground, Background, BorderBrush, BorderThickness, Padding, шрифты (FontFamily, FontSize, FontStyle, FontWeight, FontStretch), TabIndex, IsTabStop, Template.
Элементы содержимого (ContentControl, одно Content любого типа): Label (мнемоника _X, Target), Button, CheckBox (IsThreeState), RadioButton (GroupName), ToggleButton, RepeatButton, ToolTip, Frame, GroupBox, Expander, ScrollViewer, Window.
Элементы с заголовком (HeaderedContentControl): GroupBox, Expander (IsExpanded).
Текст: TextBlock (не Control; Inlines: Run, Bold, Italic, Underline, Hyperlink, LineBreak; TextWrapping, TextTrimming, TextAlignment), TextBox (AcceptsReturn, MaxLength, SpellCheck.IsEnabled, SelectAll), PasswordBox (Password, PasswordChar - символ-заменитель), RichTextBox (FlowDocument).
Списки (ItemsControl): ListBox (SelectionMode Single/Multiple/Extended), ComboBox (IsEditable, IsDropDownOpen), TabControl (TabStripPlacement), TreeView, ListView, DataGrid, Menu. ItemsSource или Items - вместе нельзя.
Диапазоны (RangeBase: Minimum, Maximum, Value): Slider (TickFrequency, IsSnapToTickEnabled), ProgressBar (IsIndeterminate), ScrollBar.
Даты: Calendar (SelectionMode, DisplayDateStart/End), DatePicker.
Прочее: Border (CornerRadius), Viewbox, Image, Separator, Popup.
Кисти и курсоры: Background/Foreground принимают любую Brush; Cursor="Hand" и Cursors.*, ForceCursor. Шрифты: можно задавать список через запятую, системные шрифты в SystemFonts.
*/

using System.Windows.Controls;

namespace WpfTest.Demos
{
    public partial class ControlsDemo : UserControl
    {
        public ControlsDemo() { InitializeComponent(); }
    }
}
