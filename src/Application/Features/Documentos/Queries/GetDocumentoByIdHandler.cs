using Application.Common.DTOs;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documentos.Queries;


// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class GetDocumentoByIdHandler : IRequestHandler<GetDocumentoByIdQuery, DocumentoDto>
{
    private readonly IApplicationDbContext _context;

    public GetDocumentoByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<DocumentoDto> Handle(GetDocumentoByIdQuery request, CancellationToken cancellationToken)
        => await _context.Documentos
            .AsNoTracking()
            .Where(d => d.Id == request.Id)
            .Select(d => new DocumentoDto(
                d.Id,
                d.Titulo,
                d.Autor,
                d.RutaArchivo,
                d.IdCategoria,
                d.Categoria.Nombre,
                d.IdUsuario,
                d.FechaSubida,
                d.Estado
            ))
            .FirstOrDefaultAsync(cancellationToken)
           ?? throw new NotFoundException(nameof(Documento), request.Id);
}