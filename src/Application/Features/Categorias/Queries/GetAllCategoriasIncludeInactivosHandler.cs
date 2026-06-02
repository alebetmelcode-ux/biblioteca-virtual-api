using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categorias.Queries;

public sealed class GetAllCategoriasIncludeInactivosHandler : IRequestHandler<GetAllCategoriasIncludeInactivosQuery, List<CategoriaDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCategoriasIncludeInactivosHandler(IApplicationDbContext context)
        => _context = context;

    public async Task<List<CategoriaDto>> Handle(GetAllCategoriasIncludeInactivosQuery request, CancellationToken cancellationToken)
    {
        return await _context.Categorias
            .IgnoreQueryFilters()
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaDto(c.Id, c.Nombre, c.Estado))
            .ToListAsync(cancellationToken);
    }
}