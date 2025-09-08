using FluentValidation;

namespace Users.Application.Validations
{
    public class GetUserByNickNameRequestValidator : AbstractValidator<string>
    {
        public GetUserByNickNameRequestValidator()
        {
            RuleFor(x => x)
                .NotEmpty().NotNull()
                .WithMessage("O nickname é obrigatório.");
        }
    }
}
