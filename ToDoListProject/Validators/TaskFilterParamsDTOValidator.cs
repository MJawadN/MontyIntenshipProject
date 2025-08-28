using FluentValidation;
using ToDoListProject.DTO;

namespace ToDoListProject.Validators
{
    public class TaskFilterParamsDTOValidator : AbstractValidator<TaskFilterParamsDTO>
    {
        public TaskFilterParamsDTOValidator()
        {
            RuleFor(x => x.DueDate)
                .Must(date => true)
                .WithMessage("Due date must be in the correct format, e.g., '2025-08-22'.");

            RuleFor(x => x.Priority)
                .IsInEnum()
                .When(x => x.Priority.HasValue)
                .WithMessage("Invalid priority value.");

            RuleFor(x => x.SortingType)
                .IsInEnum()
                .WithMessage("Invalid sorting type.");
        }
    }
}
