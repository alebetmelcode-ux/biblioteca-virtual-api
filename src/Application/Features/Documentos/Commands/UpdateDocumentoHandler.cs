using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Documentos.Commands;


// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class UpdateDocumentoHandler : IRequestHandler<UpdateDocumentoCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateDocumentoHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateDocumentoCommand request, CancellationToken cancellationToken)
    {
        var documento = await _context.Documentos.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Documento), request.Id);

        documento.Actualizar(request.IdCategoria, request.Titulo, request.Autor);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}