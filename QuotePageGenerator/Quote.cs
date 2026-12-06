namespace QuotePageGenerator
{
    public class Quote
    {
        // Properties: captured at time of chat message //
        public string? CommandExecutorUsername { get; set; }
        public string? CommandExecutorUserId { get; set; }
        public string? MessageRawInput { get; set; }
        public DateTimeOffset MessageTimestamp { get; set; }
        public string? GameCategory { get; set; }

        // Properties: derived from captured properties //
        public string? QuoteeUsername { get; set; }
        public string? ModeratorUsername { get; set; }
        public string? QuoteText { get; set; }

        // Properties: remaining quote document fields //
        public int? QuoteId { get; set; }
    }
}