using HtmlAgilityPack;
using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Web;

namespace HtmlParser.Language.Containers
{
    public class CollinsTranslationContainerFactory
    {
        protected string HostUrl => "https://www.collinsdictionary.com/dictionary/english/";

        protected readonly string _word;
        protected readonly WordType _type;
        protected IList<CollinsItem> _containers;
        protected HtmlDocument _document;
        protected AIProvider _ai;
        private bool _translate;

        public CollinsTranslationContainerFactory(string de, WordType type, bool translate)
        {
            _word = de;
            _type = type;
            _translate = translate;
            _ai = new AIProvider();
        }

        public IList<CollinsItem> GetWords()
        {
            var trContainers = GetTranslationContainer();

            if (trContainers == null || trContainers.Count == 0)
            {
                Console.WriteLine($"Not found {_word}");
                return new List<CollinsItem>();
            }

            _containers = trContainers;
            return trContainers;
        }

        private IList<CollinsItem> GetTranslationContainer()
        {
            var document = GetHtmlDocument();
            if (document == null)
            {
                return null;
            }

            var list = new List<CollinsItem>();

            var mainNode = document.DocumentNode.SelectSingleNode(".//div[@class='dictionaries dictionary']");
            if (mainNode == null)
            {
                _document = null;
                return new List<CollinsItem>();
            }            
            
            var artikelNodes = mainNode.SelectNodes(".//div[@class='dictentry dictlink']");
            if (artikelNodes == null)
            {
                artikelNodes = mainNode.SelectNodes(".//div[@class='dictlink']");
                if (artikelNodes == null)
                {
                    return new List<CollinsItem>();
                }
            }

            foreach (var artikelNode in artikelNodes)
            {
                var nd = artikelNode.SelectNodes(".//div[@class='hom']/span[@class='gramGrp pos' or @class='gramGrp']");
                if(nd == null)
                {
                    continue;
                }


                foreach(var node in nd)
                {
                    string t = node?.InnerText.PonsNormalize();
                    if (string.IsNullOrEmpty(t))
                    {
                        continue;
                    }

                    var wt = t.GetEnType2();


                    if (wt == _type)
                    {
                        var quantity = artikelNode.SelectNodes("(.//span[@class='word-frequency-img'])[1]/span[contains(@class, 'roundRed')]");
                        list.Add(new CollinsItem
                        {
                            De = _word,
                            InnenItems = new List<CollinsItem>(),
                            Type = wt,
                            Quantity = quantity?.Count ?? 0
                        });
                    }
                }
                
                
                
            }

            return list;
        }

        private HtmlDocument GetHtmlDocument()
        {
            return _document ?? (_document = new HtmlReader().GetHtml(HostUrl + _word, htmlClient: new CollinsHtmlClient()));
        }
    }

    public class CollinsHtmlClient : BaseHtmlClient
    {
        public override string Host => "https://www.collinsdictionary.com/dictionary/english/";
    }
}