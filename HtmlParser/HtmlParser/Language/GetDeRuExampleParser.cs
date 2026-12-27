using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;
using HtmlParser.Language.Model;

namespace HtmlParser.Language
{
    public class GetDeRuExampleParser : LanguageParser, ILanguageParser
    {
        private bool break_;
        private Language lang;
        private AIProvider ai;



        private readonly bool withPreposition;

        public GetDeRuExampleParser(bool order, WordType type, string lang, bool withPreposition = false)
            : base(order, type)
        {
            this.withPreposition = withPreposition;
            this.lang = lang.GetLanguage();
            ai = new AIProvider();
        }

        public void Parse(IList<string> lines)
        {
            if (withPreposition)
            {
                ParseVerbsWithPreposition(lines);
                return;
            }

            var temp = lines.Where(l => !string.IsNullOrEmpty(l)).Distinct();
            var list = _order ?
                temp.OrderBy(l => l).ToArray() :
                temp.ToArray();

            using (var sw = File.CreateText("out.txt"))
            {
                foreach (var line in list)
                {
                    var item = Parse(line);
                    item.Write(sw);
                    sw.Flush();
                    if (break_)
                    {
                        break;
                    }
                }
            }
        }

        private WordClass Parse(string de)
        {
            Console.WriteLine(de);

            Stopwatch sw = new Stopwatch();
            sw.Start();

            WordClass word = null;
            if (_type == WordType.Verb)
            {
                word = SetVerbExample(de);
                if (word != null)
                {
                    word.WrdClass = _type.ToString().ToLower();
                }
            }
            else
            {
                word = new WordClass
                {
                    De = de,
                    WrdClass = _type.ToString().ToLower()
                };

                string ex = ai.GetExample(de, _type, lang: lang);
                word.Example = ex;
            }

            sw.Stop();
            if (sw.Elapsed > TimeSpan.FromMinutes(3))
            {
                break_ = true;
            }

            if (word != null)
            {
                return word;
            }


            var wordNotFound = new WordClass
            {
                De = de
            };

            sw.Stop();
            return wordNotFound;
        }

        /// <summary>
        /// Input lines (tab separated): verb [sich] preposition,
        /// e.g. "abgrenzen\tsich\tvon" or "abbuchen\t\tvon".
        /// </summary>
        private void ParseVerbsWithPreposition(IList<string> lines)
        {
            var temp = lines.Where(l => !string.IsNullOrWhiteSpace(l)).Distinct();
            var list = _order ?
                temp.OrderBy(l => l).ToArray() :
                temp.ToArray();

            using (var sw = File.CreateText("out.txt"))
            using (var swError = File.CreateText("notFound.txt"))
            {
                foreach (var line in list)
                {
                    Console.WriteLine(line);

                    var item = ParseVerbPrepLine(line);
                    if (item == null)
                    {
                        swError.WriteLine(line);
                        swError.Flush();
                        continue;
                    }

                    try
                    {
                        item.Example = ai.GetVerbPrepExample(item.Verb, item.Sich, item.Prap);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        swError.WriteLine(line);
                        break;
                    }

                    if (string.IsNullOrEmpty(item.Example))
                    {
                        swError.WriteLine(line);
                        swError.Flush();
                    }

                    item.Write(sw);
                    sw.Flush();
                }
            }
        }

        private static VerbPrapItem ParseVerbPrepLine(string line)
        {
            var parts = line.Replace("|", "").Split('\t')
                .Select(p => p.Trim())
                .ToArray();

            // Fallback for lines separated by spaces instead of tabs.
            if (parts.Length == 1)
            {
                parts = parts[0].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            }

            var verb = parts[0];
            var rest = parts.Skip(1).Where(p => p.Length > 0).ToList();

            var item = new VerbPrapItem { Verb = verb };

            if (rest.Count > 0 && rest[0].Equals("sich", StringComparison.OrdinalIgnoreCase))
            {
                item.Sich = true;
                rest.RemoveAt(0);
            }

            if (string.IsNullOrEmpty(verb) || rest.Count == 0)
            {
                return null;
            }

            item.Prap = rest[0];
            return item;
        }

        private Verb SetVerbExample(string de)
        {
            de = de.Replace("|", "");
            var i = de.Split(new[] {"\t" }, StringSplitOptions.RemoveEmptyEntries);
            de = i[0];

            var verb = new Verb
            {
                De = i[0],

            };

            if (i.Length > 1)
            {
                verb.VerbClass = i[1].Replace("{", "").Replace("}", "");
            }

            try
            {
                string ex = ai.GetExample(de, WordType.Verb, verb.VerbClass, lang: lang);
                verb.Example = ex;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                break_ = true;
                return null;
            }

            return verb;
        }
    }
}