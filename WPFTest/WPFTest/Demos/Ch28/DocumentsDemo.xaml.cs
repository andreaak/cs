/*
КОНСПЕКТ. Гл. 28-29. Документы и печать

Два типа:
- Потоковые (FlowDocument): содержимое перетекает под размер (колонки, страницы); ColumnWidth, ColumnGap, PagePadding, IsOptimalParagraphEnabled, TextAlignment, Background. Блоки: Paragraph, Section, List (ListItem, MarkerStyle), Table (Columns, TableRowGroup, TableRow, TableCell, ColumnSpan/RowSpan), BlockUIContainer (элемент управления), Figure, Floater (плавающие блоки). Строчные (Inline): Run, Span, Bold, Italic, Underline, Hyperlink, LineBreak, InlineUIContainer, AnchoredBlock. Блоки нельзя помещать в Inlines.
- Фиксированные (FixedDocument) - точное положение, формат XPS.
Просмотр: FlowDocumentReader (несколько режимов просмотра; поиск, масштаб), FlowDocumentPageViewer, FlowDocumentScrollViewer, DocumentViewer (для фиксированных/XPS, поиск, печать, масштаб), RichTextBox/ TextBlock / Label (Document).
Редактирование: RichTextBox (Document, Selection, IsReadOnly, IsDocumentEnabled для ссылок; EditingCommands; TextRange(start,end): Text, Save/Load в DataFormats.Rtf/Xaml/Text/XamlPackage). TextPointer, TextSelection.
Сохранение/загрузка: XamlWriter.Save, XamlReader.Load; XPS: new XpsDocument(имя, FileAccess.Read) и GetFixedDocumentSequence() - документ для DocumentViewer.
Печать (System.Printing, System.Windows.Controls.PrintDialog): ShowDialog(), PrintDocument(DocumentPaginator, описание), PrintVisual(visual, описание), PrintTicket (параметры печати), PrintQueue/LocalPrintServer (список принтеров), PageRangeSelection, PrintableAreaWidth/Height.
DocumentPaginator: GetPage(n), IsPageCountValid, PageCount, PageSize - для собственной разбивки. IDocumentPaginatorSource.DocumentPaginator у FlowDocument.
Typography - типографские возможности OpenType (в основном для потоковых документов, гл. 6).
*/

using System;
using System.IO;
using System.IO.Packaging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Xps.Packaging;
using System.Windows.Xps.Serialization;
using Microsoft.Win32;

namespace WpfTest.Demos
{
    /// <summary>Главы 28–29: потоковые и фиксированные документы, редактирование, печать.</summary>
    public partial class DocumentsDemo : UserControl
    {
        public DocumentsDemo()
        {
            InitializeComponent();
            fixedViewer.Document = BuildFixedDocument();
        }

        // FixedDocument: точное положение элементов на странице (как PDF)
        private static FixedDocument BuildFixedDocument()
        {
            var fixedDoc = new FixedDocument();
            for (int n = 1; n <= 2; n++)
            {
                var page = new FixedPage { Width = 816, Height = 1056 }; // 8.5x11 дюймов при 96 dpi
                var title = new TextBlock { Text = "Фиксированная страница " + n, FontSize = 32, FontWeight = FontWeights.Bold };
                FixedPage.SetLeft(title, 96); FixedPage.SetTop(title, 96);
                var box = new System.Windows.Shapes.Rectangle { Width = 300, Height = 200, Fill = Brushes.LightSteelBlue, Stroke = Brushes.Black };
                FixedPage.SetLeft(box, 96); FixedPage.SetTop(box, 200);
                page.Children.Add(title);
                page.Children.Add(box);
                var content = new PageContent();
                ((IAddChild)content).AddChild(page);
                fixedDoc.Pages.Add(content);
            }
            return fixedDoc;
        }

        private void OnPrint(object sender, RoutedEventArgs e)
        {
            var dlg = new PrintDialog();
            if (dlg.ShowDialog() == true)
                dlg.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Демо WPF");
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "XAML|*.xaml", FileName = "document.xaml" };
            if (dlg.ShowDialog() != true) return;
            using (var fs = File.Create(dlg.FileName)) XamlWriter.Save(doc, fs); // документ сериализуется в XAML как объект
        }

        private void OnToXps(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "XPS|*.xps", FileName = "document.xps" };
            if (dlg.ShowDialog() != true) return;
            using (var xps = new XpsDocument(dlg.FileName, FileAccess.ReadWrite))
            {
                var writer = XpsDocument.CreateXpsDocumentWriter(xps);
                writer.Write(((IDocumentPaginatorSource)doc).DocumentPaginator);
            }
        }

        private void OnInnerClick(object sender, RoutedEventArgs e) { MessageBox.Show("Обычная кнопка внутри FlowDocument работает."); }
    }
}
