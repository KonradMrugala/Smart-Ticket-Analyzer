namespace SmartTicketAnalyzer.Services
{
    /// <summary>
    /// This record represents the structured data extracted by the AI model.
    /// </summary>
    public record AiAnalysisResult(
        string Category,
        string Priority,
        string Summary
    );

    /// <summary>
    /// This interface defines the contract for communicating with the LLM.
    /// </summary>
    public interface ILLMAnalyzerService
    {
        Task<AiAnalysisResult?> AnalyzeTicketAsync(string ticketDescription);
    }
}
