using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using HtmlAgilityPack;
using HtmlParser.Language.Containers;
using HtmlParser.Language.HTMLClients;
using HtmlParser.Language.Model;

namespace HtmlParser.Language.Extensions
{
    public class SiteLangModel
    {
        public string Level { get; set; }
        public string Description { get; set; }
        public string Translation { get; set; }
        public string Example { get; set; }
        public string SoundEn { get; set; }
        public string SoundUs { get; set; }
    }


    public static class SiteExtensions
    {
        public static string[] Artikles = { "der ", "die ", "das ", "der(die) " };


        public static (string, string) GetLevelAndSound(this string word, string wordClass)
        {
            var factory = new VerbformenRuSprjazhenieTranslationContainerFactory(word, wordClass);

            string level = factory.GetLevel();
            string sound = factory.GetSound();

            return (level, sound);
        }


        public static (string, string) SetLevel(this string de, IEnumerable<WordClass> words)
        {
            if (!words.Any())
            {
                return ("", "");
            }

            var (level, sound) = ("", "");
            foreach (var w in words)
            {
                (level, sound) = GetLevelAndSound(w.De, w.WrdClass);
                w.Level = level;
            }

            return (level, sound);
        }

        public static SiteLangModel GetEnLevelAndSounds(this string word, WordType wordClass)
        {
            var factory = new DictionaryCambridgeOrgTranslationContainerFactory(word, wordClass.ToString().ToLower());

            string level = factory.GetLevel();
            string desc = factory.GetDescription();
            string soundEn = factory.GetSoundEn();
            string soundUs = factory.GetSoundUs();
            string translation = factory.GetTranslation();

            return new SiteLangModel
            {
                Level = level,
                Description = desc,
                Translation = translation,
                SoundEn = soundEn,
                SoundUs = soundUs
            };
        }

        public static SiteLangModel SetEnLevel(this string de, IEnumerable<WordClass> words)
        {
            if (!words.Any())
            {
                return new SiteLangModel();
            }

            SiteLangModel res = null;
            foreach (var w in words)
            {
                var model = GetEnLevelAndSounds(de, w.WrdClass.GetEnType());
                if (res == null)
                {
                    res = model;
                }
                w.Level = model.Level;
                w.Description = model.Description;
            }

            return res;
        }

        public static WordType GetType(this string wordClass, Language lang)
        {
            switch (lang)
            {
                case Language.English:
                    return wordClass.GetEnType();
                case Language.Deutsch:
                    return wordClass.GetDeType();
                default:
                    throw new Exception("Type is not defined");
            }
        }

        public static WordType GetDeType(this string wordClass)
        {
            wordClass = wordClass?.ToLower();
            switch (wordClass)
            {
                case "subst":
                    return WordType.Subst;
                case "adj":
                    return WordType.Adj;
                case "verb":
                    return WordType.Verb;
                case "adv":
                    return WordType.Adv;
                case "präp":
                    return WordType.Prep;
                case "konj":
                    return WordType.Konj;
                case "complex":
                    return WordType.Complex;
                default:
                    return WordType.None;
            }
        }

        public static WordType GetDWDSWordType(this string value)
        {
            var type = value.ToLowerInvariant();

            switch (type)
            {
                case string s when s.Contains("substantiv"):
                    return WordType.Subst;
                case string s when s.StartsWith("verb"):
                    return WordType.Verb;
                case string s when s.Contains("adjektiv"):
                    return WordType.Adj;
                case string s when s.StartsWith("konjunktion"):
                    return WordType.Konj;
                case string s when s.StartsWith("adverb"):
                    return WordType.Adv;
                case string s when s.Contains("präposition"):
                    return WordType.Prep;
                case string s when s.Contains("pronomen"):
                    return WordType.Pron;

                default:
                    return WordType.All;
            }
        }

        public static Language GetLanguage(this string lang)
        {
            switch (lang)
            {
                case "en":
                    return Language.English;
                case "de":
                    return Language.Deutsch;
                default:
                    throw new ArgumentException("Language is not supported");
            }
        }

        public static string GetDEStringType(this WordType wordClass)
        {
            switch (wordClass)
            {
                case WordType.Subst:
                    return "subst";
                case WordType.Adj:
                    return "adj";
                case WordType.Verb:
                    return "verb";
                case WordType.Adv:  
                    return "adv";
                case WordType.Prep:
                    return "präp";
                case WordType.Konj:
                    return "konj";
                default:
                    return "";
            }
        }

        public static WordType GetEnType(this string wordClass)
        {
            wordClass = wordClass?.ToLower();
            switch (wordClass)
            {
                case "n":
                case "subst":
                case "noun":
                case "noun acronym for":
                    return WordType.Subst;
                case "adj":case "adjective":
                    return WordType.Adj;
                case "verb":
                case "vb":
                case "verb intransitive":
                case "verb transitive, verb intransitive":
                case "verb transitive":
                case "intransitive verb":
                case "transitive verb":
                    return WordType.Verb;
                case "adv":
                    return WordType.Adv;
                case "prep":
                case "präp":
                    return WordType.Prep;
                case "konj":
                case "conj":
                    return WordType.Konj;
                default:
                    return WordType.None;
            }
        }


        public static WordType GetEnType2(this string wordClass)
        {
            wordClass = wordClass?.ToLower();
            
            
            
            switch (wordClass)
            {
                case string s when s.Contains("substantiv") || s.Contains("noun"):
                    return WordType.Subst;
                case string s when s.StartsWith("verb"):
                    return WordType.Verb;
                case string s when s.Contains("adjective"):
                    return WordType.Adj;
                case string s when s.StartsWith("conjunction"):
                    return WordType.Konj;
                case string s when s.StartsWith("adverb"):
                    return WordType.Adv;
                case string s when s.Contains("preposition"):
                    return WordType.Prep;
                case string s when s.Contains("pronoun"):
                    return WordType.Pron;
                default:
                    return WordType.None;
            }
        }

        public static string GetEnStringType(this WordType wordClass)
        {
            switch (wordClass)
            {
                case WordType.Subst:
                    return "noun";
                case WordType.Adj:
                    return "adj";
                case WordType.Verb:
                    return "verb";
                case WordType.Adv:
                    return "adv";
                case WordType.Prep:
                    return "prap";
                case WordType.Konj:
                    return "konj";
                default:
                    return "";
            }
        }

        public static string GetExampleType(this WordType type)
        {
            switch (type)
            {
                case WordType.Verb:
                    return "глагол";
                case WordType.Subst:
                    return "существительное";
                case WordType.Adv:
                    return "наречие";
                case WordType.Adj:
                    return "прилагательное";
                case WordType.Konj:
                    return "союз";
                case WordType.Prep:
                    return "предлог";
                case WordType.Pron:
                    return "местоимение";

                case WordType.None:
                    return "";
                case WordType.Complex:
                    return "с фразой";

                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public static string GetSubType(this string subType)
        {
            switch (subType?.ToLower())
            {
                case "intr":
                    return "intransitiv";
                case "trans":
                    return "transitiv";
                case "refl":
                    return "reflexiv";

                default:
                    return subType;
            }
        }

        public static void UploadSound(this string hostUrl, string word, string ext, string parentPath, bool rewrite = true)
        {
            try
            {
                var normalized = word.Normalizee();
                string folder = parentPath + "\\" + (normalized.StartsWith("!") ? normalized.Substring(0, 2) : normalized.Substring(0, 1));
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string path = $"{folder}\\{word.Normalizee()}.{ext}";

                if (!File.Exists(path) || rewrite)
                {
                    //Console.WriteLine($"Upload sound {hostUrl}");

                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(hostUrl);
                    if (hostUrl.Contains("www.verbformen"))
                    {
                        request.Headers["cookie"] = VerbformenRuSprjazhenieTranslationContainerFactory.Cookie;
                    }

                    HttpWebResponse resp = (HttpWebResponse)request.GetResponse();

                    if (resp.StatusCode == HttpStatusCode.OK)
                    {
                        using (Stream output = File.OpenWrite(path))
                        using (Stream input = resp.GetResponseStream())
                        {
                            if (input != null)
                            {
                                input.CopyTo(output);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public static IList<string> GetNextValues(this HtmlNode row)
        {
            var list = new List<string>();

            var node = row.ParentNode.ParentNode;
            while (node.NextSibling != null)
            {
                list.Add(node.NextSibling.InnerText.RemoveNewLine().Trim());

                node = node.NextSibling;
            }

            return list;
        }

        public static string RemoveArtikles(this string de)
        {
            foreach (var art in Artikles)
            {
                de = de.Replace(art, "").Trim();
            }

            return de;
        }

        public static string RemoveArtikles2(this string de)
        {
            foreach (var art in Artikles)
            {
                de = de.Replace(art.Trim(), "").Trim();
            }

            return de;
        }

        public static string GetArtikel(this string de)
        {
            foreach (var art in Artikles)
            {
                if (de.StartsWith(art))
                {
                    return art.Trim();
                }
            }

            return "";
        }
    }
}
