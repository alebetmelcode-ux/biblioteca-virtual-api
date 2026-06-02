using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Documentos.Commands;



// ── Handler (Soft Delete) ─────────────────────────────────────────────────────
public sealed class DeleteDocumentoHandler : IRequestHandler<DeleteDocumentoCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteDocumentoHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(DeleteDocumentoCommand request, CancellationToken cancellationToken)
    {
        var documento = await _context.Documentos.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Documento), request.Id);

        documento.Desactivar();
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}