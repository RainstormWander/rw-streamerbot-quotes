using System.IO;
using Newtonsoft.Json;

namespace QuotePageGenerator
{
    public class PageBuilder
    {
        const string templatePath = @"C:\Users\RainstormWander\source\repos\rw-streamerbot-quotes\templates\index-template.html";

        public string BuildPage(IEnumerable<Quote> quotes)
        {
            string template = File.ReadAllText(templatePath);

            var quoteData = new List<object>();

            foreach (var quote in quotes)
            {
                quoteData.Add(new
                {
                    Display = QuoteFormatter.FormatDisplay(quote),
                    quote.QuoteeUsername
                });
            }

            string json = JsonConvert.SerializeObject(quoteData);

            return template.Replace("__QUOTES_DATA_PLACEHOLDER__", json);
        }
    }
}