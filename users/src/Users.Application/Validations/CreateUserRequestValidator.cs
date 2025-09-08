using FluentValidation;
using Users.Application.DTOs;

namespace Users.Application.Validations
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().NotNull()
                .WithMessage("O campo Nome é obrigatório.");

            RuleFor(x => x.LastName)
                .NotEmpty().NotNull()
                .WithMessage("O campo Sobrenome é obrigatório.");

            RuleFor(x => x.Email)
                .NotEmpty().NotNull()
                .EmailAddress()
                .WithMessage("O campo Email é obrigatório e deve ser um email válido.");

            RuleFor(x => x.UserName)
                .NotEmpty().NotNull()
                .WithMessage("O campo UserName é obrigatório.");

            RuleFor(x => x.NickName)
                .NotEmpty().NotNull()
                .WithMessage("O campo NickName é obrigatório.");

            RuleFor(x => x.Password)
                .NotEmpty().NotNull()
                .MinimumLength(6)
                .WithMessage("A senha deve ter pelo menos 6 caracteres.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().NotNull()
                .WithMessage("O campo Telefone é obrigatório.");

            RuleFor(x => x.Birthdate)
                .NotEmpty().NotNull()
                .LessThan(DateTime.Now.AddYears(-13))
                .WithMessage("Você deve ter pelo menos 13 anos para se registrar.");

            RuleFor(x => x.Address)
                .NotNull()
                .WithMessage("O endereço é obrigatório.");

            When(x => x.Address != null, () =>
            {
                RuleFor(x => x.Address.Street)
                    .NotEmpty().NotNull()
                    .WithMessage("A rua é obrigatória.");

                RuleFor(x => x.Address.Number)
                    .NotEmpty().NotNull()
                    .WithMessage("O número é obrigatório.");

                RuleFor(x => x.Address.City)
                    .NotEmpty().NotNull()
                    .WithMessage("A cidade é obrigatória.");

                RuleFor(x => x.Address.State)
                    .NotEmpty().NotNull()
                    .WithMessage("O estado é obrigatório.");

                RuleFor(x => x.Address.Country)
                    .NotEmpty().NotNull()
                    .WithMessage("O país é obrigatório.");

                RuleFor(x => x.Address.ZipCode)
                    .NotEmpty().NotNull()
                    .WithMessage("O CEP é obrigatório.");
            });
        }
    }
}
