using FluentValidation;

namespace Users.Application.Validations
{
    public class GetUserByEmailRequestValidator : AbstractValidator<string>
    {
        public GetUserByEmailRequestValidator()
        {
            RuleFor(x => x)
                .NotEmpty().NotNull()
                .EmailAddress()
                .WithMessage("O email é obrigatório e deve ser um email válido.");
        }
    }
}
