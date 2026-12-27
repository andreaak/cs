using HtmlParser.Language.Containers;
using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;
using HtmlParser.Language.Model;
using OpenQA.Selenium.BiDi;
using OpenQA.Selenium.BiDi.Script;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HtmlParser.Language
{
    public class TranslateEnRuParser : LanguageParser, ILanguageParser
    {
        private readonly Parameters _parameters;
        private AIProvider _ai;

        public TranslateEnRuParser(Parameters parameters)
            : base(parameters.Order, parameters.WordType)
        {
            _parameters = parameters;
            _ai = new AIProvider();
        }

        public void Parse(IList<string> lines)
        {
            var temp = SelectManyUntilError(lines.Where(l => !string.IsNullOrEmpty(l)).Distinct(),
                l => Parse(l.Trim()));

            var list = _order ?
                temp.OrderBy(l => l.De) :
                temp;

            using (var sw = File.CreateText("out.txt"))
            {
                foreach (var item in list)
                {
                    item.Write(sw);
                    sw.Flush();
                }
            }
        }

        private IList<WordClass> Parse(string input)
        {
            var i = input.Split(new[] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
            var de = i[0];

            Console.WriteLine(de);

            var factory = new PonsEnTranslationContainerFactory(de, _type);
            var words = factory.GetWords();

            if (words[0].Found)
            {
                if (_parameters.SetLevel || _parameters.AddDescription || _parameters.AddOtherTranslation)
                {
                    var model = words[0].De.GetEnLevelAndSounds(_type);
                    if (_parameters.SetLevel)
                    {
                        foreach (var w in words)
                        {
                            w.Level = model.Level;
                        }
                    }

                    if (_parameters.AddDescription)
                    {
                        foreach (var w in words)
                        {
                            w.Description = model.Description;
                        }
                    }

                    if (_parameters.AddOtherTranslation && !string.IsNullOrEmpty(model.Translation))
                    {
                        foreach (var w in words)
                        {
                            w.Ru += $" ## (---): {model.Translation} -!-"; ;
                        }
                    }

                    if (!string.IsNullOrEmpty(model.SoundUs))
                    {
                        factory.UploadSound(model.SoundUs);
                    }

                    if (_parameters.AddQuantity)
                    {
                        var factoryCollins = new CollinsTranslationContainerFactory(de, _type, false);
                        var words2 = factoryCollins.GetWords();
                        if (words2.Any())
                        {
                            foreach (var w in words)
                            {
                                w.Quantity = words2.First().Quantity;
                            }
                        }
                    }
                }

                if (_parameters.GetPreposition)
                {

                }

                if (_parameters.AddWBDescription)
                {

                }

                
            }

            if (_parameters.GetExample)
            {
                foreach (var word in words)
                {
                    word.Example = _ai.GetExample(word.De, _type, _type == WordType.Verb ? (word as Verb)?.VerbClass : "", Language.English);
                }
            }

            if (_parameters.AddAIDescription)
            {
                foreach (var word in words)
                {
                    word.GptDescription = _ai.GetGptDescription(word.De, _type, Language.English);
                }
            }
            return words;
        }
    }
}