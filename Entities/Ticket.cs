namespace SmartTicketAnalyzer.Entities
{
    public class Ticket
    {
        public int Id { get; set; }

        // The original description of the ticket provided by the user.
        public string OriginalDescription { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Information extracted by the AI model.
        public string? Category { get; set; }
        public string? Priority { get; set; }
        public string? Summary { get; set; }
    }
}
