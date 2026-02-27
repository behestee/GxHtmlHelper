using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;


namespace GxHtmlTools
{
    public class HtmlHelper
    {
        public string ExtractInnerText(string html)
        {
            if (string.IsNullOrEmpty(html))
                return string.Empty;

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var text = doc.DocumentNode.InnerText;

            // Optional cleanup (recommended)
            text = WebUtility.HtmlDecode(text);
            text = Regex.Replace(text, @"\s+", " ").Trim();

            return text;
        }
    }
}
