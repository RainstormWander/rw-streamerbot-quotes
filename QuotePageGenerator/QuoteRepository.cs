using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace QuotePageGenerator
{
    public class QuoteRepository
    {

        // - - - Methods - - - //

        // Purpose: retrieve custom-quotes.json content and deserialize into list of Quote objects
        public List<Quote> ReturnListOfQuoteObjects()
        {
            const string PathToQuotesDocumentGlobal = @"C:\Users\RainstormWander\source\repos\rw-streamerbot-quotes\quotes-custom.json";
            string quotesDocumentTextContent = File.ReadAllText(PathToQuotesDocumentGlobal);
            List<Quote> listOfQuoteObjects = JsonConvert.DeserializeObject<List<Quote>>(quotesDocumentTextContent) ?? throw new InvalidOperationException("Quotes file deserialized to null.");
            return listOfQuoteObjects;
        }
    }
}