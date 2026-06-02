using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categorias.Commands;

public sealed class DeleteCategoriaHandler : IRequestHandler<DeleteCategoriaCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteCategoriaHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(DeleteCategoriaCommand request, CancellationToken cancellationToken)
    {
        var categoria = await _context.Categorias.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Categoria), request.Id);

        categoria.Desactivar();
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}