# Smart Ticket Analyzer

A .NET 10 Web API application that automatically analyzes, categorizes, and prioritizes unstructured IT support tickets using Large Language Models (LLMs).

## Project Overview

This REST API connects to the Groq API (Meta Llama 3) to process chaotic user complaints and fetch:
- The ticket's **Category** (e.g., Internet, Hardware, Account)
- The calculated **Priority** (low, medium, high)
- A short, concise **Summary** of the issue

All processed tickets are then safely stored in a local SQL Server database for future tracking.

## Technologies Used

- .NET 10 / C# 14
- ASP.NET Core Web API
- Entity Framework Core (Code-First)
- SQL Server
- FluentValidation (Defensive Programming)
- Polly (Resilience & Retry Pattern)
- Groq API (Llama-3.1-8b-instant model)

## Features

- **POST endpoint** to submit a raw ticket description and get it analyzed by AI.
- **GET endpoint** to retrieve saved ticket data from the database.
- **Data Sanitization:** Custom JSON sanitizer to prevent application crashes when the AI hallucinates markdown wrappers.
- **Resilient Network Calls:** Uses Polly to automatically retry the AI request with exponential backoff if the external API drops the connection.
- **Input Validation:** Rejects invalid or empty data before making costly AI API calls.

## API Endpoints

### 1. Submit a Ticket
`POST /api/Tickets`

#### Example Request:
```json
{
  "description": "I am at the airport and my phone has no internet connection. I need to download my boarding pass immediately or I will miss my flight!"
}
```

#### Sample Response:
```json
{
  "id": 1,
  "originalDescription": "I am at the airport and my phone has no internet connection! I need to download my boarding pass immediately or I will miss my flight!",
  "category": "Internet/Connectivity",
  "priority": "high",
  "summary": "Customer at the airport cannot access the internet to download their boarding pass."
}
```

### 2. Get Ticket by ID
`GET /api/Tickets/{id}`

Returns the processed ticket details from the SQL database.

### Error Handling

- `400 Bad Request` – If the provided description is too short or empty (handled by FluentValidation):

```json
[
  {
    "propertyName": "Description",
    "errorMessage": "Description must be at least 10 characters long."
  }
]
```

- `500 Internal Server Error` – If the AI service is completely unavailable after all retry attempts.

## Testing

The application includes fully integrated **Swagger UI** for easy manual testing of all endpoints and viewing the API schema.

## How to Run

1. Make sure **.NET 10 SDK** and **SQL Server** are installed.
2. Clone the repository:
```bash
git clone https://github.com/KonradMrugala/Smart-Ticket-Analyzer.git
```
3. Navigate to the project directory:
```bash
cd SmartTicketAnalyzer
```
4. Set up your AI Key:
   Open `appsettings.json` and replace `"YOUR_GROQ_API_KEY_HERE"` with your free API key from console.groq.com.
5. Apply database migrations:
```bash
dotnet ef database update
```
6. Run the app:
```bash
dotnet run
```

The application will start on `https://localhost:<port>`. Navigate to `https://localhost:<port>/swagger` to test the API.

## License
This project is licensed under the MIT License - see the LICENSE file for details.
