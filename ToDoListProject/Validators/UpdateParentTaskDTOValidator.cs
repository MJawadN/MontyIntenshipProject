using FluentValidation;
using ToDoListProject.DTO;

namespace ToDoListProject.Validators
{
    public class UpdateParentTaskDTOValidator : AbstractValidator<UpdateParentTaskDTO>
    {
        public UpdateParentTaskDTOValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("A valid task ID must be provided.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            RuleFor(x => x.DueDate)
                .Must(d => d != default)
                .WithMessage("Due date must be a valid date in 'YYYY-MM-DD' format (e.g., 2025-08-22).");

            RuleFor(x => x.Priority)
                .IsInEnum().WithMessage("Invalid priority value.");

            RuleFor(x => x.ParentTaskId)
                .GreaterThan(0).WithMessage("ParentTaskId must be greater than 0 if provided.")
                .When(x => x.ParentTaskId.HasValue);
        }
    }
}
