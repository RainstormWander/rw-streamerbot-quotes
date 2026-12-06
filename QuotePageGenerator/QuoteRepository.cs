using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace QuotePageGenerator
{
    public class QuoteRepository
    {
        // - - - Global Variables - - - //
        const string pathToQuotesDocumentGlobal = @"C:\Users\RainstormWander\source\repos\rw-streamerbot-quotes\quotes-custom.json";

        // - - - Methods - - - //

        // Purpose: retrieve custom-quotes.json content and deserialize into list of Quote objects
        public List<Quote> ReturnListOfQuoteObjects(string quotesDocumentTextContent)
        {
            string quotesDocumentTextContent = File.ReadAllText(pathToQuotesDocumentGlobal);
            List<Quote> quotesDocumentAsListOfQuoteObjects = JsonConvert.DeserializeObject<List<Quote>>(quotesDocumentTextContent);
            return quotesDocumentAsListOfQuoteObjects;
        }
    }
}