using FluentValidation;
using Games.Application.DTOs;

namespace Games.Application.Validations
{
    public class UpdateGameRequestValidator : AbstractValidator<UpdateGameRequest>
    {
        public UpdateGameRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().NotNull()
                .WithMessage("O ID do jogo é obrigatório.");

            RuleFor(x => x.Title)
                .NotEmpty().NotNull()
                .WithMessage("O título do jogo é obrigatório.");

            RuleFor(x => x.Description)
                .NotEmpty().NotNull()
                .WithMessage("A descrição do jogo é obrigatória.");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("O preço deve ser maior que zero.");

            // As propriedades ReleaseDate e GenreId não existem mais
            // Removidas as validações para elas
        }
    }
}
