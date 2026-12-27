using System;
using System.Collections.Generic;

namespace HtmlParser.Language.HTMLClients
{

    internal interface ILanguageParser
    {
        void Parse(IList<string> lines);
    }

    public class LanguageParser : HtmlReader
    {
       
        protected bool _order;
        protected WordType _type;

        public LanguageParser(bool order, WordType type)
        {
            _order = order;
            _type = type;
        }

        /// <summary>
        /// Lazy SelectMany that stops at the first failed line instead of throwing,
        /// so results collected before the failure still get written.
        /// </summary>
        protected static IEnumerable<TResult> SelectManyUntilError<TResult>(
            IEnumerable<string> lines, Func<string, IEnumerable<TResult>> parse)
        {
            foreach (var line in lines)
            {
                IEnumerable<TResult> items;
                try
                {
                    items = parse(line);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    Console.WriteLine($"Stopped on: {line}");
                    yield break;
                }

                foreach (var item in items)
                {
                    yield return item;
                }
            }
        }
    }
}