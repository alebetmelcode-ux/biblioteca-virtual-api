using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Roles.Queries;

public sealed class GetAllRolesIncludeInactivosHandler : IRequestHandler<GetAllRolesIncludeInactivosQuery, List<RolDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRolesIncludeInactivosHandler(IApplicationDbContext context)
        => _context = context;

    public async Task<List<RolDto>> Handle(GetAllRolesIncludeInactivosQuery request, CancellationToken cancellationToken)
    {
        return await _context.Roles
            .IgnoreQueryFilters()
            .OrderBy(r => r.Nombre)
            .Select(r => new RolDto(r.Id, r.Nombre, r.Estado))
            .ToListAsync(cancellationToken);
    }
}