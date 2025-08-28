using FluentValidation;
using ToDoListProject.DTO;

namespace ToDoListProject.Validators
{
    public class AddSubTaskDTOValidator : AbstractValidator<AddSubTaskDTO>
    {
        public AddSubTaskDTOValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.Now).WithMessage("Due date must be in the future.");

            RuleFor(x => x.Priority)
                .IsInEnum().WithMessage("Invalid priority value.");

            RuleFor(x => x.ParentTaskId)
                .GreaterThan(0).WithMessage("ParentTaskId must be a valid, non-zero ID.");
        }
    }
}
