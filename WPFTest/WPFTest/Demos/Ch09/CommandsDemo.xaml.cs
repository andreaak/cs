/*
КОНСПЕКТ. Гл. 9. Команды

Команда (ICommand: Execute, CanExecute, CanExecuteChanged) инкапсулирует действие, которое может быть доступно или нет. Источник команды (Button, MenuItem, жест) -> Command + CommandParameter + CommandTarget.
RoutedCommand/RoutedUICommand: исполняют маршрутизируемые события PreviewCanExecute/CanExecute и PreviewExecuted/Executed. Маршрут идёт от CommandTarget (по умолчанию - элемент с фокусом) вверх по дереву до CommandBinding.
CommandBinding(Command, Executed, CanExecute) размещается в CommandBindings любого элемента-предка. e.CanExecute = true/false включает/отключает все источники; перепроверка - автоматически (CommandManager.InvalidateRequerySuggested для принудительной).
Библиотека команд (статические классы со свойствами-командами): ApplicationCommands (New, Open, Save, Print, Cut, Copy, Paste, Undo, Redo и др.), NavigationCommands, EditingCommands, MediaCommands, ComponentCommands.
Встроенные элементы (TextBox, RichTextBox) уже обрабатывают Cut/Copy/Paste/Undo. Для обработчиков команд элементов в панелях инструментов задавайте CommandTarget, иначе фокус ушёл на кнопку и команда не найдёт обработчик.
Жесты: InputBindings элемента (KeyBinding), коллекция RoutedCommand.InputGestures у команды (KeyGesture).
Собственная команда: static readonly RoutedUICommand (Text, Name, OwnerType, жесты).
Текст команды: свойство Text у RoutedUICommand (напр. {x:Static ApplicationCommands.New}); в книге также разделы "Ограничения команд WPF", "Расширенные команды" (специальные команды, один источник для нескольких целей, CommandParameter, отслеживание и отмена).
Вызов в коде: command.Execute(parameter, target), command.CanExecute(...).
Реализовывать ICommand самому не нужно: RoutedCommand - единственный в WPF класс, реализующий ICommand (все команды - экземпляры RoutedCommand или производного RoutedUICommand со свойством Text). Он не содержит прикладной логики, а лишь представляет команду и добавляет туннелирование/всплытие, поднимая запрос к подходящему обработчику вверх по иерархии элементов.
*/

using System;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfTest.Demos
{
    public partial class CommandsDemo : UserControl
    {
        /// <summary>Собственная команда с жестом Ctrl+Shift+S (глава 9).</summary>
        public static readonly RoutedUICommand Shout = new RoutedUICommand(
            "Крикнуть", "Shout", typeof(CommandsDemo),
            new InputGestureCollection { new KeyGesture(Key.S, ModifierKeys.Control | ModifierKeys.Shift) });

        public CommandsDemo() { InitializeComponent(); }

        private void OnNewCanExecute(object sender, CanExecuteRoutedEventArgs e) { e.CanExecute = allow == null || allow.IsChecked == true; }
        private void OnNew(object sender, ExecutedRoutedEventArgs e) { log.AppendText("New выполнена, источник: " + e.Source.GetType().Name + Environment.NewLine); }

        private void OnShoutCanExecute(object sender, CanExecuteRoutedEventArgs e) { e.CanExecute = true; }
        private void OnShout(object sender, ExecutedRoutedEventArgs e)
        {
            log.AppendText("Shout! параметр=" + (e.Parameter ?? "<нет>") + Environment.NewLine);
        }
    }
}
