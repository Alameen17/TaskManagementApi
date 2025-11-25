using FluentValidation;
using TaskManagementApi.Models;

namespace TaskManagementApi.Validators
{
    public class TaskValidator : AbstractValidator<CreateTaskRequest>
    {
        public TaskValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required")
                .MaximumLength(200)
                .WithMessage("Title must not exceed 200 characters")
                .MinimumLength(1)
                .WithMessage("Title must be at least 1 character");

            RuleFor(x => x.Description)
                .MaximumLength(2000)
                .WithMessage("Description must not exceed 2000 characters")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid task status");

            RuleFor(x => x.DueDateTime)
                .NotEmpty()
                .WithMessage("Due date/time is required")
                .Must(BeAValidDate)
                .WithMessage("Due date/time must be a valid date")
                .GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-5))
                .WithMessage("Due date/time cannot be in the past");
        }

        private bool BeAValidDate(DateTime date)
        {
            return date != default(DateTime) && date > DateTime.MinValue;
        }
    }
}