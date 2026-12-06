using System.Text;
using System.Collections.Generic;
using System.IO;

namespace QuotePageGenerator
{
    public class GeneratorAllQuotes
    {
        // - - - Methods - - - //

        // purpose: build one html page that lists every quote, and save that to an output directory
        // we pass in the list of the quotes, and also the location of the output directory (i.e. where finished page should be written)
        public void GenerateAllQuotes(List<Quote> quotes, string outputDirectory)
        {
            // create new mutable stringbuilder variable
            var stringBuilder = new StringBuilder();
            // append basic head information, along with very static of body
            stringBuilder.Append("<!DOCTYPE html>\n<html>\n<head>\n  <meta charset=\"utf-8\">\n  <title>All Quotes</title>\n</head>\n<body>\n  <h1>All Quotes</h1>\n<ul>\n");

            // iterate over each quote in the quote list
            // var will infer the object type, i.e. Quote, when we pass in the List<Quote> parameter
            foreach (var quote in quotes)
            {
                // call the method to format each quote as a string; i.e. same format as currently displays in chat using Streamerbot
                var formattedQuote = QuoteFormatter.FormatDisplay(quote);
                // wrap that string in an html list item and append it
                // use WebUtility.HtmlEncode to escape characters, to quotes with HTML-relevant characters wont break the page or inject HTML
                stringBuilder.Append($"<li>{System.Net.WebUtility.HtmlEncode(formattedQuote)}</li>\n");
            }

            // append some basic html to close list, body, and the entire html doc
            stringBuilder.Append("</ul>\n</body>\n</html>\n");

            // build the full path to the output folder; i.e. output directory + index.html
            string indexPagePath = Path.Combine(outputDirectory, "index.html");
            // stringBuilder.ToString() copies the mutable buffer we've just made (i.e. our stringBuilder object) into a new immutable string
            // after that we write that String to the path we've just created
            File.WriteAllText(indexPagePath, stringBuilder.ToString());
        }
    }
}