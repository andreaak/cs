using HtmlParser.Language.Extensions;
using HtmlParser.Language.HTMLClients;
using System;
using System.Web.UI.WebControls.WebParts;

namespace HtmlParser.Language
{
    public class AIProvider
    {
        private GPT gpt;

        public AIProvider()
        {
            gpt = new GPT();
        }
        
        
        public string GetGptDescription(string de, WordType _type, Language lang, string verbClass = "")
        {
            switch (_type)
            {
                case WordType.Verb:
                    return GetVerbDescription(de, verbClass, lang);
                case WordType.Adv:
                    return GetAdverbDescription(de, lang);
                case WordType.Adj:
                    return GetAdjDescription(de, lang);
                case WordType.Subst:
                    return GetSubstDescription(de, lang);
                case WordType.Konj:
                    return GetKonjDescription(de, lang);
                case WordType.Prep:
                    return GetPrepDescription(de, lang);
                case WordType.Pron:
                    return GetPronDescription(de, lang);
                case WordType.Complex:
                    return SetComplexDescription(de);
                default:

                    break;
            }

            return "";
        }

        private string GetVerbDescription(string de, string verbClass, Language lang)
        {
            de = de.Replace("|", "");

            try
            {
                string request = AIPrompt.CreateVerb(de, lang, verbClass);

                var res = gpt.GetResponse(request);

                return res;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }

        private string GetAdverbDescription(string de, Language lang)
        {
            string part = "наречия";
            return GetGPTDescription(de, part, "adv", lang);
        }

        private string GetAdjDescription(string de, Language lang)
        {
            string part = "прилагательного";
            return GetGPTDescription(de, part, "adj", lang);
        }

        private string GetSubstDescription(string de, Language lang)
        {
            string part = "существительного";
            return GetGPTDescription(de, part, "subst", lang);
        }

        private string GetKonjDescription(string de, Language lang)
        {
            string part = "союза";
            return GetGPTDescription(de, part, "konj", lang);
        }

        private string GetPrepDescription(string de, Language lang)
        {
            string part = "предлога";
            return GetGPTDescription(de, part, "präp", lang);
        }
        private string GetPronDescription(string de, Language lang)
        {
            string part = "местоимения";
            return GetGPTDescription(de, part, "pron", lang);
        }

        private string SetComplexDescription(string de)
        {
            return GetTranslationWithInfo(de);
        }

        private string GetGPTDescription(string de, string part, string wordClass, Language lang)
        {
            try
            {
                string request = AIPrompt.Create(de, lang, part);
                var res = gpt.GetResponse(request);

                return res;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }

        }

        public string GetTranslationWithInfo(string de)
        {
            try
            {
                string request = $"перевод фразы {de} на русский с примерами, синонимами, антонимами";
                var res = gpt.GetResponse(request);

                return res;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }

        public string GetTranslation(string phrase)
        {
            if (string.IsNullOrEmpty(phrase))
            {
                return "";
            }
            try
            {
                string request =
                    $"переведи с немецкого языка текст {phrase}. Выдай только перевод в одну строку без лишней информации";

                var res = gpt.GetResponse(request);
                return res;

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }

        public string GetExample(string word, WordType wordType, string verbClass = "", Language lang = Language.Deutsch)
        {
            string request = AIPrompt.CreateExample(word, lang, wordType, verbClass);

            return gpt.GetResponse(request);
        }
    }
}
