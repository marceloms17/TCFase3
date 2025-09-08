using FluentValidation;
using Users.Application.DTOs;

namespace Users.Application.Validations
{
    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().NotNull()
                .WithMessage("O ID é obrigatório.");

            RuleFor(x => x.FirstName)
                .NotEmpty().NotNull()
                .WithMessage("O campo Nome é obrigatório.");

            RuleFor(x => x.LastName)
                .NotEmpty().NotNull()
                .WithMessage("O campo Sobrenome é obrigatório.");

            RuleFor(x => x.NickName)
                .NotEmpty().NotNull()
                .WithMessage("O campo NickName é obrigatório.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().NotNull()
                .WithMessage("O campo Telefone é obrigatório.");
        }
    }
}
