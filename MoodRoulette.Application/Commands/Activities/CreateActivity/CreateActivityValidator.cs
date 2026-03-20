using FluentValidation;

namespace MoodRoulette.Application.Commands.Activities.CreateActivity;

public class CreateActivityValidator : AbstractValidator<CreateActivityCommand>
{
    public CreateActivityValidator()
    {
        RuleFor(a => a.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(a => a.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(a => a.Category)
            .NotEmpty().WithMessage("Category is required");

        RuleFor(a => a.DurationMinutes)
            .NotEmpty().WithMessage("DurationMinutes is required")
            .GreaterThan(0).WithMessage("DurationMinutes must be greater than 0");

        RuleFor(a => a.MoodIds)
            .NotEmpty().WithMessage("Moods is required");
    }
}