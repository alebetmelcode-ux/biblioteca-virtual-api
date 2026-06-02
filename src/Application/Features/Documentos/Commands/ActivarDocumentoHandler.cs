using Application.Common.Exceptions;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documentos.Commands;

public sealed class ActivarDocumentoHandler : IRequestHandler<ActivarDocumentoCommand>
{
    private readonly IApplicationDbContext _context;

    public ActivarDocumentoHandler(IApplicationDbContext context)
        => _context = context;

    public async Task Handle(ActivarDocumentoCommand request, CancellationToken cancellationToken)
    {
        var documento = await _context.Documentos
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Documento", request.Id);

        documento.Activar();
        await _context.SaveChangesAsync(cancellationToken);
    }
}