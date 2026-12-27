using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;
using HtmlParser.Language.Model;

namespace HtmlParser.Language
{
    public class GetDeRuAIDescParser : LanguageParser, ILanguageParser
    {
        private bool break_;
        private Language lang;
        private AIProvider ai;

        private readonly bool withPreposition;

        public GetDeRuAIDescParser(bool order, WordType type, string lang, bool withPreposition = false)
            : base(order, type)
        {
            this.withPreposition = withPreposition;
            this.lang = lang.GetLanguage();
            ai = new AIProvider();
        }

        public void Parse(IList<string> lines)
        {
            if (withPreposition && _type == WordType.Verb)
            {
                ParseVerbsWithPreposition(lines);
                return;
            }

            var temp = lines.Where(l => !string.IsNullOrEmpty(l)).Distinct();//.Distinct();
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

        /// <summary>
        /// Input lines (tab separated): verb [sich] preposition,
        /// e.g. "abgrenzen\tsich\tvon" or "abbuchen\t\tvon".
        /// Writes the GPT description of the verb used with that preposition.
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

                    item.Description = ai.GetVerbPrepDescription(item.Verb, item.Sich, item.Prap);

                    if (string.IsNullOrEmpty(item.Description))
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

        private WordClass Parse(string de)
        {
            Console.WriteLine(de);

            Stopwatch sw = new Stopwatch();
            sw.Start();

            WordClass word = null;
            switch (_type)
            {
                case WordType.Verb:
                    word = SetVerbDescription(de);
                    break;
                case WordType.Adv:
                case WordType.Adj:
                case WordType.Subst:
                case WordType.Konj:
                case WordType.Prep:
                case WordType.Pron:
                    word = SetDescription(de, _type);
                    break;
                case WordType.Complex:
                    word = SetTranslation(de);
                    break;
                default:

                    break;
            }

            sw.Stop();
            if (sw.Elapsed > TimeSpan.FromMinutes(3))
            {
                break_ = true;
                Console.WriteLine("Timeout");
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

        private string last = "";

        private Verb SetVerbDescription(string de)
        {
            de = de.Replace("|", "");
            var i = de.Split(new[] { /*" ",*/ '\t' }/*, StringSplitOptions.RemoveEmptyEntries*/);
            
            de = i[0];

            if (string.IsNullOrEmpty(de))
            {
                de = last;
            }
            else
            {
                last = de;
            }

            var verb = new Verb
            {
                De = de,
                WrdClass = "verb"
            };

            if (i.Length > 1)
            {
                verb.VerbClass = i[1].Replace("{", "").Replace("}", "");
                if(verb.VerbClass == "refl")
                {
                    de = "sich " + de;
                }
            }

            

            verb.GptDescription = ai.GetGptDescription(de, WordType.Verb, lang, verb.VerbClass);

            return verb;
        }

        private WordClass SetDescription(string de, WordType type)
        {
            var word = new WordClass
            {
                De = de,
                WrdClass = type.GetDEStringType()
            };

            word.GptDescription = ai.GetGptDescription(de, type, lang);

            return word;
        }

        private WordClass SetTranslation(string de)
        {
            return new WordClass
            {
                De = de,
                WrdClass = "complex",
                GptDescription = ai.GetTranslationWithInfo(de)
            };
        }
    }
}