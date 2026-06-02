using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categorias.Queries;

public sealed class GetAllCategoriasHandler : IRequestHandler<GetAllCategoriasQuery, List<CategoriaDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCategoriasHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<CategoriaDto>> Handle(GetAllCategoriasQuery request, CancellationToken cancellationToken)
        => await _context.Categorias
            .AsNoTracking()
            .Select(c => new CategoriaDto(c.Id, c.Nombre, c.Estado))
            .ToListAsync(cancellationToken);
}
