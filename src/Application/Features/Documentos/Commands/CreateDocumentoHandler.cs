using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Documentos.Commands;

// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class CreateDocumentoHandler : IRequestHandler<CreateDocumentoCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateDocumentoHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateDocumentoCommand request, CancellationToken cancellationToken)
    {
        var documento = new Documento(
            request.IdCategoria,
            request.IdUsuario,
            request.Titulo,
            request.RutaArchivo,
            request.Autor
        );

        _context.Documentos.Add(documento);
        await _context.SaveChangesAsync(cancellationToken);
        return documento.Id;
    }
}
