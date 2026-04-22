namespace SmartTicketAnalyzer.Services
{
    /// <summary>
    /// The JsonSanitizer class provides a method to clean and extract valid JSON from a string that may contain extraneous characters or formatting issues.
    /// This is particularly useful when dealing with responses from LLMs that may include additional text or markdown around the JSON output.
    /// </summary>
    public static class JsonSanitizer
    {
        public static string SanitizeJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return String.Empty;

            // Find the first and last curly braces to extract only the JSON object.
            int startIndex = json.IndexOf('{');
            int endIndex = json.LastIndexOf('}');

            if (startIndex != -1 && endIndex != -1 && endIndex > startIndex)
                return json.Substring(startIndex, endIndex - startIndex + 1);

            return json; // Return the original string if it doesn't contain valid JSON structure.
        }
    }
}
