using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HtmlParser.Language
{
    public class CollinsItem
    {
        public string De { get; set; }
        public string Index { get; set; }
        public string Definition { get; set; }
        public string Example { get; set; }
        public string OtherData { get; set; }
        public WordType Type { get; set; }
        public IList<CollinsItem> InnenItems { get; set; } = new List<CollinsItem>();

        public int Quantity { get; set; }

        public virtual void Write(StreamWriter sw)
        {
            sw.WriteLine(InnenItems.Any() ? InnenItems[0].Type.ToString().ToLowerInvariant() : Type.GetEnStringType());
            sw.WriteLine("");
            sw.WriteLine(De);
            sw.WriteLine("");
            sw.WriteLine("");
            sw.WriteLine("");//Level
            sw.WriteLine("");//Example

            var description = GetDescription();
            sw.WriteLine(description);
            sw.WriteLine("");//Prep
            sw.WriteLine("");//GptDescription
            sw.WriteLine("");//WBDescription
            sw.WriteLine(Quantity);
            sw.WriteLine("");
        }

        public string GetDescription()
        {
            IList<string> res = new List<string>();

            foreach (var itm in InnenItems)
            {
                res.Add(GetDescription1(itm));
            }

            return ((string.IsNullOrEmpty(OtherData) ? "" : $"/{OtherData}/ ## ") + string.Join(" ## ", res)).Trim();
        }

        private string GetDescription1(CollinsItem item)
        {
            IList<string> res = new List<string>();

            var st = $"{item.Index} {item.Definition} {GetExample(item.Example)}".Replace("  ", " ").Trim();

            foreach (var itm in item.InnenItems)
            {
                res.Add($"{itm.Index} {itm.Definition} {GetExample(itm.Example)}".Replace("  ", " ").Trim());
            }

            return st + (res.Any() ? " # " + string.Join(" # ", res) : "" );
        }

        private string GetExample(string example)
        {
            return string.IsNullOrEmpty(example) ? string.Empty : "$$[Ex]: " + example;
        }
    }

}