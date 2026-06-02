using FluentValidation;

namespace Application.Features.Categorias.Commands;

public sealed class ActivarCategoriaCommandValidator : AbstractValidator<ActivarCategoriaCommand>
{
    public ActivarCategoriaCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id de la categoría no es válido.");
    }
}