namespace QuotePageGenerator
{
    public static class QuoteFormatter
    {
        public static string FormatDisplay(Quote quote)
        {
            // same quote formatting logics as in quote-management.cs
            return $"Quote {quote.QuoteId}: {quote.QuoteText} - {quote.QuoteeUsername} | {quote.GameCategory} | {quote.MessageTimestamp.ToString("MMMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture)} | Added by {quote.ModeratorUsername}.";
        }
    }
}