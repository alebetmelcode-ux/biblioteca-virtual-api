using Application.Common.Exceptions;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categorias.Commands;

public sealed class ActivarCategoriaHandler : IRequestHandler<ActivarCategoriaCommand>
{
    private readonly IApplicationDbContext _context;

    public ActivarCategoriaHandler(IApplicationDbContext context)
        => _context = context;

    public async Task Handle(ActivarCategoriaCommand request, CancellationToken cancellationToken)
    {
        var categoria = await _context.Categorias
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Categoría", request.Id);

        categoria.Activar();
        await _context.SaveChangesAsync(cancellationToken);
    }
}