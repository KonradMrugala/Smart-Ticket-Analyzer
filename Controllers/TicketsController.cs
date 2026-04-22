using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SmartTicketAnalyzer.Data;
using SmartTicketAnalyzer.DTOs;
using SmartTicketAnalyzer.Entities;
using SmartTicketAnalyzer.Services;

namespace SmartTicketAnalyzer.Controllers
{
    /// <summary>
    /// API controller for handling ticket creation and analysis.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly ILLMAnalyzerService _aiService;
        private readonly IValidator<TicketRequestDto> _validator;

        public TicketsController(AppDbContext dbContext, ILLMAnalyzerService aiService, IValidator<TicketRequestDto> validator)
        {
            _dbContext = dbContext;
            _aiService = aiService;
            _validator = validator;
        }

        // This endpoint is for testing and demonstration purposes to retrieve a ticket by ID.
        [HttpGet]
        public async Task<IActionResult> GetTicket(int id)
        {
            var ticket = await _dbContext.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound(); // Return 404 if the ticket is not found.

            // Map the ticket entity to a response DTO.
            var response = new TicketResponseDto
            {
                Id = ticket.Id,
                OriginalDescription = ticket.OriginalDescription,
                Category = ticket.Category,
                Priority = ticket.Priority,
                Summary = ticket.Summary
            };

            return Ok(response); // Return the ticket details with a 200 OK status.
        }

        // This endpoint creates a new ticket based on the provided description and analyzes it using the AI service.
        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] TicketRequestDto request)
        {
            // Validate the incoming request using FluentValidation.
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            // Analyze the ticket description using the AI service to determine category, priority, and summary.
            var analysisResult = await _aiService.AnalyzeTicketAsync(request.Description);

            // If the AI analysis fails, return a 500 Internal Server Error with an appropriate message.
            if (analysisResult == null)
                return StatusCode(500, "AI analysis failed.");

            // Create a new ticket entity and populate it with the original description and AI analysis results.
            var ticket = new Ticket
            {
                OriginalDescription = request.Description,
                Category = analysisResult.Category,
                Priority = analysisResult.Priority,
                Summary = analysisResult.Summary,
                CreatedDate = DateTime.UtcNow
            };

            // Save the new ticket to the database.
            _dbContext.Tickets.Add(ticket);
            await _dbContext.SaveChangesAsync();

            // Map the created ticket to a response DTO to return to the client.
            var response = new TicketResponseDto
            {
                Id = ticket.Id,
                OriginalDescription = request.Description,
                Category = analysisResult.Category,
                Priority = analysisResult.Priority,
                Summary = analysisResult.Summary
            };

            // Return a 201 Created response with the location of the newly created ticket and its details.
            return CreatedAtAction(nameof(CreateTicket), new { id = ticket.Id }, response);
        }
    }
}
