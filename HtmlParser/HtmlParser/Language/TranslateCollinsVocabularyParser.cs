using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using HtmlParser.Language.Containers;
using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;

namespace HtmlParser.Language
{
    public class TranslateCollinsVocabularyParser : LanguageParser, ILanguageParser
    {
        public TranslateCollinsVocabularyParser(Parameters parameters)
            : base(parameters.Order, parameters.WordType)
        { }

        public void Parse(IList<string> lines)
        {
            
            using (var sw = File.CreateText("notFound.txt"))
            {
                var temp = lines.Where(l => !string.IsNullOrWhiteSpace(l))
                    .Select(i => i.Replace("|", "").Trim())
                    .Distinct()
                    .SelectMany(l => Parse(l.Trim()));

                //var list = temp.ToArray();
                
                using (var sw2 = File.CreateText("out.txt"))
                {
                    foreach (var item in temp)
                    {
                        item.Write(sw2);
                        sw2.Flush();
                    }
                }
            }
        }

        private IList<CollinsItem> Parse(string de)
        {
            Console.WriteLine(de);

           
            var factoryCollins = new CollinsTranslationContainerFactory(de, _type, false);
            var words = factoryCollins.GetWords();



            Thread.Sleep(500);
            return words.Count == 0 ? words :  new List<CollinsItem> {
                words.FirstOrDefault()
            };
        }
    }
}