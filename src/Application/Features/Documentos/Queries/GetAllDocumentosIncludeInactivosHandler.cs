using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documentos.Queries;

public sealed class GetAllDocumentosIncludeInactivosHandler : IRequestHandler<GetAllDocumentosIncludeInactivosQuery, List<DocumentoDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllDocumentosIncludeInactivosHandler(IApplicationDbContext context)
        => _context = context;

    public async Task<List<DocumentoDto>> Handle(GetAllDocumentosIncludeInactivosQuery request, CancellationToken cancellationToken)
    {
        return await _context.Documentos
            .IgnoreQueryFilters()
            .Include(d => d.Categoria)
            .OrderByDescending(d => d.FechaSubida)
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
}