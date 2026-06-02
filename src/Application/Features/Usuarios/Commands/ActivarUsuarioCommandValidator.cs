using FluentValidation;

namespace Application.Features.Usuarios.Commands;

public sealed class ActivarUsuarioCommandValidator : AbstractValidator<ActivarUsuarioCommand>
{
    public ActivarUsuarioCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del usuario no es válido.");
    }
}