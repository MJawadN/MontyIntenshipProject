using FluentValidation;
using ToDoListProject.DTO;

namespace ToDoListProject.Validators
{
    public class TokenResponseDTOValidator : AbstractValidator<TokenResponseDTO>
    {
        public TokenResponseDTOValidator()
        {
            RuleFor(x => x.AccessToken)
                .NotEmpty().WithMessage("Access token is required.")
                .MinimumLength(10).WithMessage("Access token must be at least 10 characters.");

            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token is required.")
                .MinimumLength(10).WithMessage("Refresh token must be at least 10 characters.");
        }
    }
}
