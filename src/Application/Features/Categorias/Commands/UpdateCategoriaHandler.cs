using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Categorias.Commands;

public sealed class UpdateCategoriaHandler : IRequestHandler<UpdateCategoriaCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateCategoriaHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateCategoriaCommand request, CancellationToken cancellationToken)
    {
        var categoria = await _context.Categorias.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Categoria), request.Id);

        categoria.Actualizar(request.Nombre);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}