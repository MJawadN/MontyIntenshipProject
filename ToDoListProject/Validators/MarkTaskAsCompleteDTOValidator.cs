using FluentValidation;
using ToDoListProject.DTO;

namespace ToDoListProject.Validators
{
    public class MarkTaskAsCompleteDTOValidator : AbstractValidator<MarkTaskAsCompleteDTO>
    {
        public MarkTaskAsCompleteDTOValidator()
        {
            RuleFor(x => x.IsCompleted)
                .Equal(true).WithMessage("Task must be marked as completed.");
        }
    }
}
