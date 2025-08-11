using System.Diagnostics;

namespace BackEyes.Services
{
    public class WebService : IWebService
    {
        private readonly HttpClient client = new();

        public async Task<string> ExtractTextFromSourceAsync(string url)
        {
            var linkExists = await LinkExistAsync(url); 

            if (!linkExists)
            {
                return string.Empty;
            }

            var source = await GetPageSourceAsync(url);
            var article = ExtractArticle(source);
            var text = ExtractPlainText(article);

            return text;
        }

        private async Task<bool> LinkExistAsync(string link)
        {
            try
            {
                var response = await client.GetAsync(link);
                return response.IsSuccessStatusCode; 
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Link retrieve error: {ex.Message}");
                return false;
            }
        }

        private async Task<string> GetPageSourceAsync(string urL)
        {
            try
            {
                var source = await client.GetStringAsync(urL);
                return source;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Getting page source error: {ex.Message}");
                return string.Empty;
            }
        }

        private string ExtractArticle(string source)
        {
            var result = string.Empty;
            
            var lines = source.Split(Environment.NewLine);
            var found = false; 

            foreach(var line in lines)
            {
                if (line.Contains("<article>"))
                {
                    found = true; 
                }

                if (found)
                {
                    result = result + Environment.NewLine + line;
                }

                if (line.Contains("</article>"))
                {
                    break;
                }
            }

            return result; 
        }

        private string ExtractPlainText(string source)
        {
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(source);

            var articleNode = doc.DocumentNode.SelectSingleNode("//article");
            return articleNode?.InnerText ?? string.Empty;
        }
    }
}
