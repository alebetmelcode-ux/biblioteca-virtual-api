using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documentos.Queries;


// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class GetAllDocumentosHandler : IRequestHandler<GetAllDocumentosQuery, List<DocumentoDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllDocumentosHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<DocumentoDto>> Handle(GetAllDocumentosQuery request, CancellationToken cancellationToken)
        => await _context.Documentos
            .AsNoTracking()
            .Select(d => new DocumentoDto(
                d.Id,
                d.Titulo,
                d.Autor,
                d.RutaArchivo,
                d.IdCategoria,
                d.Categoria.Nombre,   // JOIN a Categorias — EF traduce a SQL
                d.IdUsuario,
                d.FechaSubida,
                d.Estado
            ))
            .ToListAsync(cancellationToken);
}