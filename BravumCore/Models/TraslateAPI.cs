using System;
using System.Net;
using System.Web;

namespace BravumCore.Models
{
	public class TraslateAPI
	{
		public TraslateAPI()
		{

		}

        public string TranslateText(string text, string language)
        {
            var fromLanguage = "es";//Deutsch
            var url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={fromLanguage}&tl={language}&dt=t&q={HttpUtility.UrlEncode(text)}";
            var webClient = new WebClient
            {
                Encoding = System.Text.Encoding.UTF8
            };
            var result = webClient.DownloadString(url);
            try
            {
                result = result.Substring(4, result.IndexOf("\"", 4, StringComparison.Ordinal) - 4);
                return result;
            }
            catch
            {
                return "";
            }
        }
    }
}

