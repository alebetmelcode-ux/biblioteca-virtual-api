using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documentos.Queries;


// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class GetDocumentosByCategoriaHandler
    : IRequestHandler<GetDocumentosByCategoriaQuery, List<DocumentoDto>>
{
    private readonly IApplicationDbContext _context;

    public GetDocumentosByCategoriaHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<DocumentoDto>> Handle(
        GetDocumentosByCategoriaQuery request,
        CancellationToken cancellationToken)
        => await _context.Documentos
            .AsNoTracking()
            .Where(d => d.IdCategoria == request.IdCategoria)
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
            .ToListAsync(cancellationToken);
}