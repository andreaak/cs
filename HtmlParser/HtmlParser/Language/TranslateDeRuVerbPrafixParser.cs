using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HtmlParser.Language.Containers;
using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;
using HtmlParser.Language.Model;

namespace HtmlParser.Language
{
    public class TranslateDeRuVerbPrefixParser : LanguageParser, ILanguageParser
    {
        private bool isCanceled;
        
        private static string[] prefixes =
        {
            "auseinander",
            "gegenüber", "wiederauf", "zufrieden",
            "entgegen", "gefangen", "herunter", "hinunter", "nachver", "vergegen", "vernach", "zusammen",
            "hierher", "hinüber", "vervoll", "vorlieb", "vorüber", "zurecht", "überein",
            "benach", "bereit", "berück", "fertig", "heraus", "herein", "hervor", "hinauf", "hinaus", "hinein", "hinter", "einver", "leicht", 
            "mitver", "nieder", "schwer", "streng", "verein", "vorbei", "voraus", "vorweg", "weiter", "wieder", "wunder", "zurück",
            "aufbe", "beauf", "beein", "beibe", "befür", "bevor", "bemit", "durch", "heran", "herum", "hinzu", "krumm", "offen", "rüber", 
            "statt", "unter", "veran", "verab", "verei", "verun", "voran", "vorbe", "wider", "zuvor",
            "abbe", "anzu", "bean", "beab", "beur", "bezu", "dazu", "dort", "dran", "fehl", "fest", "fort", "frei", "heim", "hoch", 
            "miss", "nach", "nahe", "raus", "rein", "rück", "teil", "voll", "wahr", "wohl", "übel", "über", "umbe",
            "auf", "aus", "bei", "dar", "ein", "emp", "ent", "her", "hin", "los", "mal", "mit", "not", "ran", "ver", "vor", "weg", "zer",
            "ab", "an", "be", "de", "er", "ge", "in", "um", "un", "zu", "re"
        };

        private static string[] selectPrefixes =
        {
            "auseinander",
            "gegenüber", "wiederauf", "zufrieden",
            "entgegen", "gefangen", "herunter", "hinunter", "nachver", "vergegen", "vernach", "zusammen",
            "hierher", "hinüber", "vervoll", "vorlieb", "vorüber", "zurecht", "überein",
            "benach", "bereit", "berück", "fertig", "heraus", "herein", "hervor", "hinauf", "hinaus", "hinein", "hinter", "einver", "leicht",
            "mitver", "nieder", "schwer", "streng", "verein", "vorbei", "voraus", "vorweg", "weiter", "wieder", "wunder", "zurück",
            "aufbe", "beauf", "beein", "beibe", "befür", "bevor", "bemit", "durch", "heran", "herum", "hinzu", "krumm", "offen", "rüber",
            "statt", "unter", "veran", "verab", "verei", "verun", "voran", "vorbe", "wider", "zuvor",
            "abbe", "anzu", "bean", "beab", "beur", "bezu", "dazu", "dort", "dran", "fehl", "fest", "fort", "frei", "heim", "hoch",
            "miss", "nach", "nahe", "raus", "rein", "rück", "teil", "voll", "wahr", "wohl", "übel", "über", "umbe",
            "auf", "aus", "bei", "dar", "ein", "emp", "ent", "her", "hin", "los", "mal", "mit", "not", "ran", "ver", "vor", "weg", "zer",
            "ab", "an", "be", "de", "er", "ge", "in", "um", "un", "zu", "re"
        };

        private Parameters parameters;
        private AIProvider ai;

        public TranslateDeRuVerbPrefixParser(Parameters parameters)
            : base(parameters.Order, parameters.WordType)
        {
            this.parameters = parameters;
            ai = new AIProvider();
        }

        public void Parse(IList<string> lines)
        {
            var existing = GetExistingVerbs();

            using (var sw = File.CreateText("notFound.txt"))
            {
                var temp = lines.Where(l => !string.IsNullOrWhiteSpace(l.Trim()))
                    .Select(l => l.Replace("|", ""))
                    .Distinct();


                temp = _order ?
                    temp.OrderBy(l => l).ToArray() :
                    temp.ToArray();


                var t = temp.Select(l => l.Trim().Split(new []{" "}, StringSplitOptions.None)[0]).Distinct().ToArray();

                var newItems = t.Where(w => !existing.Any(w.EndsWith)).ToArray();
                var withPref = newItems.Where(i => prefixes.Any(i.StartsWith)).ToArray();
                var noPref = newItems.Where(i => !prefixes.Any(i.StartsWith)).ToArray();
                var withPref2 = withPref.Where(i => !noPref.Any(i.EndsWith)).ToArray();

                using (var sw2 = File.CreateText("out.txt"))
                {
                    foreach (var line  in noPref.Concat(withPref2).OrderBy(i => i))
                    {
                        var words = Parse(line.Trim(), sw);
                        foreach (var word in words)
                        {
                            word.Write(sw2);
                            sw2.Flush();
                        }

                        if (isCanceled)
                        {
                            return;
                        }
                    }
                }

                //var list = noPref.Concat(withPref2).OrderBy(i => i).SelectMany(l => Parse(l.Trim(), sw)).ToArray();

                //using (var sw2 = File.CreateText("out.txt"))
                //{
                //    foreach (var item in list)
                //    {
                //        item.Write(sw2);
                //    }
                //}
            }
        }

        private IList<string> GetExistingVerbs()
        {
            var names = Directory.GetFiles(Constants.VerbFolder).Select(f => f.Replace(Constants.VerbFolder + "\\verb_", "").Replace(".xml", "").DeNormalize()).ToArray();
            //return names;
            return new List<string>();
        }

        private IList<WordClass> Parse(string line, StreamWriter notFoundSw)
        {
            var deBase = line.Trim();
            Console.WriteLine(deBase);
            if (IsIgnoreItem(deBase))
            {
                return new List<WordClass>();
            }

            var list = new List<WordClass>();

            var baseWords = GetWords(deBase);
            if (baseWords.Any(w => w.Found))
            {
                baseWords.First().WrdClass += " $$1";
                deBase.SetLevel(baseWords); 
            }

            foreach (var prefix in selectPrefixes)
            {
                var de = prefix + deBase;
                Console.WriteLine(de);

                var words = GetWords(de);
                if (words.Any(w => w.Found))
                {
                    de.SetLevel(words);
                    list.AddRange(words);
                }
            }

            var ordered = list.OrderBy(w => w.De).ToList();
            ordered.InsertRange(0, baseWords);
            return ordered;
        }

        private IList<WordClass> GetWords(string de)
        {
            var factory = new PonsDeTranslationContainerFactory(de, _type);
            var words = factory.GetWords();

            string sound = null;
            if (!words[0].Found && parameters.AddOtherTranslation)
            {
                var factory3 = new VerbformenRuSprjazhenieTranslationContainerFactory(words[0].De, _type.ToString().ToLower());
                var deNew = factory3.GetDe();
                if (deNew.Replace("·", "").ToLower() == de)
                {
                    var tr = factory3.GetTranslation();
                    if (!string.IsNullOrEmpty(tr))
                    {
                        if (_type == WordType.Subst)
                        {
                            var value = new Substantiv
                            {
                                Artikle = factory3.GetArtikel(),
                            };

                            words[0] = value;
                        }

                        words[0].Ru = tr;

                        if (_type == WordType.Verb)
                        {
                            deNew = deNew.Replace("·", "|");
                        }

                        words[0].De = deNew;
                        words[0].WrdClass = _type.ToString().ToLower();
                        words[0].Found = true;
                        words[0].Level = factory3.GetLevel();
                    }
                    sound = factory3.GetSound();
                }
                else
                {
                    Console.WriteLine($"Not found {de}");
                }
            }
            else
            {
                var sounds = new List<string>();

                foreach (var word in words)
                {
                    var factory3 = new VerbformenRuSprjazhenieTranslationContainerFactory(word.De, word.WrdClass);
                    if (parameters.AddOtherTranslation)
                    {
                        var ru = factory3.GetTranslation();
                        word.Level = factory3.GetLevel();

                        if (word.Ru.IsOther(ru))
                        {
                            word.Ru += $"(---): {word.Ru.AnotherTranslation(ru)}-!-";
                        }
                    }
                    

                    sounds.Add(factory3.GetSound());
                }

                sound = sounds.FirstOrDefault(string.IsNullOrEmpty);
            }


            if (words[0].Found)
            {
                factory.UploadSound(sound);

                if (parameters.AddDescription)
                {
                    var factoryDwds = new DWDSTranslationContainerFactory(de, _type, true);
                    var dwds = factoryDwds.GetWords();
                    
                    int quantity = factoryDwds.GetQuantity();
                    
                    foreach (var word in words)
                    {
                        var res = dwds.FirstOrDefault(i => i.Type == word.WrdClass.GetDeType());
                        if (res != null)
                        {
                            word.Description = res.GetDescription();
                        }

                        word.Quantity = quantity;
                    }
                }


                if (parameters.AddAIDescription)
                {
                    foreach (var word in words)
                    {
                        word.GptDescription = ai.GetGptDescription(word.De, _type, Language.Deutsch, (word as Verb)?.VerbClass);
                    }
                }
                
                if (parameters.AddWBDescription)
                {
                    foreach (var word in words)
                    {
                        var factory2 = new WikiTranslationContainerFactory(de, _type);
                        var item = factory2.GetDe();
                        if (item != null)
                        {
                            word.WBDescription = item.GetDescription();
                        }
                    }
                }

                if (parameters.GetExample)
                {
                    foreach (var word in words)
                    {
                        word.Example = ai.GetExample(word.De, _type, _type == WordType.Verb ? (word as Verb)?.VerbClass : "", Language.Deutsch);
                    }
                }

                if (parameters.GetPreposition)
                {
                    var parser = new TranslateDicLeoParser(parameters);
                    parser.Parse(de, words);
                }
            }



            return words;
        }

        private bool IsIgnoreItem(string de)
        {
            return de.Contains("|") /*|| prefixes.Any(de.StartsWith)*/;
        }
    }

    public enum Language
    {
        Deutsch,
        English
    }
}