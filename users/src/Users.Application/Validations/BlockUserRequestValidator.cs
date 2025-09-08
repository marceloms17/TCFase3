using FluentValidation;
using System;

namespace Users.Application.Validations
{
    public class BlockUserRequestValidator : AbstractValidator<(Guid Id, bool EnableBlocking)>
    {
        public BlockUserRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().NotNull()
                .WithMessage("O ID do usuário é obrigatório.");
        }
    }
}
