using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Net; 

namespace QuotePageGenerator
{
    public class PageBuilder
    {
        // - - - Methods - - - //

        public string BuildPage(string title, string heading, IEnumerable<Quote> quotes)
        {
            // create new mutable stringbuilder variable
            var stringBuilder = new StringBuilder();
            // append basic head information, along with very start of body
            stringBuilder.Append($"<!DOCTYPE html>\n<html>\n<head>\n  <meta charset=\"utf-8\">\n  <title>{WebUtility.HtmlEncode(title)}</title>\n</head>\n<body>\n  <h1>{WebUtility.HtmlEncode(heading)}</h1>\n<ul>\n");

            // iterate over each quote in the quote list (as passed in via IEnumerable<Quote> quotes parameter)
            // var will infer the object type, i.e. Quote, when we pass in the List<Quote> parameter
            foreach (var quote in quotes)
            {
                // call the method to format each quote as a string; i.e. same format as currently displays in chat using Streamerbot
                var formattedQuote = QuoteFormatter.FormatDisplay(quote);
                // wrap that string in an html list item and append it
                // use WebUtility.HtmlEncode to escape characters, to quotes with HTML-relevant characters wont break the page or inject HTML
                stringBuilder.Append($"<p><li>{WebUtility.HtmlEncode(formattedQuote)}</li></p>\n");
            }

            // append some basic html to close list, body, and the entire html doc
            stringBuilder.Append("</ul>\n</body>\n</html>\n");
            // return our mutable stringBuilder object after copying it into an immutable string objects
            return stringBuilder.ToString();
        }
    }

    public class GeneratorAllQuotes
    {
        public void GenerateAllQuotes(List<Quote> quotes, string outputDirectory)
        {
            var pageBuilder = new PageBuilder();
            // our html value, where we pass in the title, the heading, and the quotes list
            string allQuotesHtml = pageBuilder.BuildPage("The Moose Chronicles", "The Moose Chronicles", quotes);
            // path to our index page, i.e. page with all our quotes
            string indexPagePath = Path.Combine(outputDirectory, "index.html");
            // write all text to the path we've just built
            File.WriteAllText(indexPagePath, allQuotesHtml);
        }
    }
}
