using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using HtmlParser.Language;
using HtmlParser.Language.Containers;
using HtmlParser.Language.HTMLClients;

namespace HtmlParser
{
    class Program
    {
        static void Main(string[] args)
        {

            string file = "list.txt";
            var lines = File.ReadLines(file);
            var parser = GetParser(lines.First());
            try
            {
                parser.Parse(lines.Skip(1).ToArray());
                Console.WriteLine("Done");
            }
            catch (Exception e)
            {
                // Catching here lets the parsers' using blocks flush what is already written.
                Console.WriteLine(e);
                Console.WriteLine("Stopped because of an error");
            }

            Console.ReadLine();

       }

        private static ILanguageParser GetParser(string line)
        {

            var parameters = ParametersProvider.Parse(line);

            switch (parameters.Action)
            {
                //case "rude": 
                //    return new TranslateRuDeParser(parameters.Order, parameters.WordType);
                case "deru": 
                    return new TranslateDeRuParser(parameters);
                case "deruverbpref":
                    return new TranslateDeRuVerbPrefixParser(parameters);
                case "deverbform":
                    return new DeVerbFormParser();
                case "example":
                    return new GetDeRuExampleParser(parameters.Order, parameters.WordType, parameters.Lang, parameters.GetPreposition);
                case "gpt_desc":
                    return new GetDeRuAIDescParser(parameters.Order, parameters.WordType, parameters.Lang, parameters.GetPreposition);
                case "delevel":
                    return new GetDeLevelParser(parameters.Order, parameters.WordType);
                case "dwds":
                    return new TranslateDWDSVocabularyParser(parameters);
                case "dicleo":
                    return new TranslateDicLeoParser(parameters);
                case "dewb":
                    return new GetDeWortBedeutungParser(parameters);


                case "derulist": 
                    return new TranslateDeRuVocabularyCornelseParser(parameters.Order);
                case "deruverb": 
                    return new TranslateDeRuVerbFormsParser();
                case "deverbprapparser":
                    return new TranslateDeVerbPraposParser(parameters);
                case "rudepair": 
                    return new TranslateRuDePairParser(parameters.Order, parameters.WordType);
                case "deruverbfile":
                    return new TranslateDeRuVerbFilesParser();
                case "deruverbfilesetlevel":
                    return new TranslateDeRuVerbFilesSetLevel();
                case "deruverbfilereparse":
                    return new TranslateDeRuVerbFilesReparser();
                case "gpt_audio":
                    return new GenerateAIDescriptionParser(parameters.Order, parameters.WordType, parameters.Lang);


                case "enru": 
                    return new TranslateEnRuParser(parameters);
                case "enlevel":
                    return new GetEnLevelParser(parameters.Order, parameters.WordType);
                case "enruverb":
                    return new TranslateEnRuIrregVerbFormsParser();
                case "enrulist":
                    return new TranslateEnRuVocabularyParser(parameters);
                case "enruphrasal":
                    return new TranslateEnRuPhrasalVerbParser(parameters);
                case "enrulistsimple":
                    return new TranslateEnRuVocabularySimpleParser(parameters);
                case "collins":
                    return new TranslateCollinsVocabularyParser(parameters);

                default:
                    throw new Exception("wrong parameter");
            }
        }

        public static long Fibonacci(int n)
        {
            if (n < 0)
                throw new ArgumentException("n должно быть неотрицательным");

            return Enumerable
                .Range(0, n)
                .Aggregate(
                    (a: 0L, b: 1L),
                    (acc, i) =>
                    {
                        Console.WriteLine(acc);
                        Console.WriteLine(i);
                        return (acc.b, acc.a + acc.b);
                    }
                        
                       
                ).a;
        }

        public static long Fibonacci2(int n)
        {
            if (n < 0)
                throw new ArgumentException("n должно быть неотрицательным");

            if (n <= 1)
                return n;

            long a = 0;
            long b = 1;

            for (int i = 2; i <= n; i++)
            {
                long c = a + b;
                a = b;
                b = c;
            }

            return b;
        }
    }




}
