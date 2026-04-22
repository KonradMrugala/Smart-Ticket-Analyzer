using Polly;
using Polly.Retry;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SmartTicketAnalyzer.Services
{
    /// <summary>
    /// Service that integrates with Groq's Llama-3.1-8B-Instant model to analyze IT support tickets.
    /// </summary>
    public class GroqLlamaAnalyzerService : ILLMAnalyzerService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<GroqLlamaAnalyzerService> _logger;
        private readonly AsyncRetryPolicy<AiAnalysisResult?> _retryPolicy;

        public GroqLlamaAnalyzerService(HttpClient httpClient, IConfiguration configuration, ILogger<GroqLlamaAnalyzerService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            // Retrieve the API key from configuration.
            _apiKey = configuration["Groq:ApiKey"] ?? throw new ArgumentNullException("Groq API key is missing.");

            // Configure the HttpClient for Groq API.
            _httpClient.BaseAddress = new Uri("https://api.groq.com/openai/v1/chat/completions");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            // Set up a retry policy to handle transient errors when calling the Groq API.
            _retryPolicy = Policy<AiAnalysisResult?>
                .Handle<HttpRequestException>()
                .Or<JsonException>()
                .WaitAndRetryAsync(
                    retryCount: 2,
                    sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, timeSpan, retryCount, context) =>
                    {
                        _logger.LogWarning("Error occurred on attempt {RetryCount}. Retrying in {TimeSpan}s. Reason: {Message}", retryCount, timeSpan.TotalSeconds, outcome.Exception?.Message);
                    });
        }

        // Analyzes the given ticket description using Groq's Llama model and returns the analysis result.
        public async Task<AiAnalysisResult?> AnalyzeTicketAsync(string ticketDescription)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                // Construct the request body for the Groq API, including the system prompt and user message.
                var requestBody = new
                {
                    model = "llama-3.1-8b-instant",
                    messages = new[]
                    {
                        new { role = "system", content = "You are a strict JSON data extractor. Analyze the IT support ticket. Return only a valid JSON object with exactly three string keys: \"Category\", \"Priority\" (must be: low/medium/high), and \"Summary\". Do not write any other text or markdown." },
                        new { role = "user", content = ticketDescription }
                    },
                    temperature = 0.1 // Low temperature for more deterministic output.
                };

                // Serialize the request body to JSON and create the StringContent for the HTTP request.
                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                // Send the request to the Groq API and ensure a successful response.
                var response = await _httpClient.PostAsync("", content);
                response.EnsureSuccessStatusCode();

                // Read the response content as a string and parse the JSON to extract the relevant information.
                var responseContent = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(responseContent);
                var jsonResponse = jsonDoc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (string.IsNullOrWhiteSpace(jsonResponse))
                    return null;

                // Sanitize the JSON response to ensure it is well-formed before deserialization.
                var cleanJson = JsonSanitizer.SanitizeJson(jsonResponse);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                // Deserialize the sanitized JSON into an AiAnalysisResult object and return it.
                return JsonSerializer.Deserialize<AiAnalysisResult>(cleanJson, options);
            });
        }
    }
}
