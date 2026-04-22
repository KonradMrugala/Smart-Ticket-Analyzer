namespace SmartTicketAnalyzer.DTOs
{
    public class TicketResponseDto
    {
        public int Id { get; set; }
        public string OriginalDescription { get; set; } = string.Empty;

        // AI analysis results.
        public string? Category { get; set; }
        public string? Priority { get; set; }
        public string? Summary { get; set; }
    }
}
