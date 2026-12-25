using System.Net;
using System.Text.RegularExpressions;

namespace YoutubeBlog.Service.Extensions
{
    public static class HtmlExtensions
    {
        public static string ToPlainText(this string html, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(html))
                return "";

            var text = Regex.Replace(html, "<.*?>", " ");      // 1. etiketleri at
            text = WebUtility.HtmlDecode(text);                 // 2. &nbsp; gibi kodları çöz
            text = Regex.Replace(text, @"\s+", " ").Trim();     // 3. fazla boşlukları teke indir
            return text.Length > maxLength ? text.Substring(0, maxLength) + "..." : text;

        }
    }
}