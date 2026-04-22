using FluentValidation;
using SmartTicketAnalyzer.DTOs;

namespace SmartTicketAnalyzer.Validation
{
    /// <summary>
    /// Validator for the TicketRequestDto class, ensuring that the description field is not empty and meets length requirements.
    /// </summary>
    public class TicketRequestDtoValidator : AbstractValidator<TicketRequestDto>
    {
        public TicketRequestDtoValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters long.")
                .MaximumLength(1000).WithMessage("Description must be no more than 1000 characters long.");
        }
    }
}
