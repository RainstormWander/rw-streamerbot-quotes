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
            var pageBuilder = new PageBuilder();
            var listOfQuoteObjects = quoteRepository.ReturnListOfQuoteObjects();
                        
            string outputDirectory = @"C:\Users\RainstormWander\source\repos\rw-streamerbot-quotes\moose-chronicles";
            Directory.CreateDirectory(outputDirectory);

            string buildPageString = pageBuilder.BuildPage(listOfQuoteObjects);
            string indexPath = Path.Combine(outputDirectory, "index.html");
            File.WriteAllText(indexPath, buildPageString);
           
            Console.WriteLine($"Generated index page for {listOfQuoteObjects.Count} quotes in {outputDirectory}");
        }
    }
}