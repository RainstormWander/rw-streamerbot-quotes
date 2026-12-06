using System;
using System.IO;
using System.Collections.Generic;

namespace QuotePageGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            var quoteRepository = new QuoteRepository();
            var listOfQuoteObjects = quoteRepository.ReturnListOfQuoteObjects();
            
            string outputDirectory = @"C:\Users\RainstormWander\source\repos\rw-streamerbot-quotes\moose-chronicles";
            Directory.CreateDirectory(outputDirectory);   
            
            new GeneratorAllQuotes().GenerateAllQuotes(listOfQuoteObjects, outputDirectory);
            
            Console.WriteLine($"Generated index page for {listOfQuoteObjects.Count} quotes in {outputDirectory}");
        }
    }
}