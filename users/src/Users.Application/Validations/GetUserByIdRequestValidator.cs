using FluentValidation;
using System;

namespace Users.Application.Validations
{
    public class GetUserByIdRequestValidator : AbstractValidator<Guid>
    {
        public GetUserByIdRequestValidator()
        {
            RuleFor(x => x)
                .NotEmpty().NotNull()
                .WithMessage("O ID do usuário é obrigatório.");
        }
    }
}
