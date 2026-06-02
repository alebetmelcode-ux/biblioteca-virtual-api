using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Roles.Queries;

public sealed class GetAllRolesHandler : IRequestHandler<GetAllRolesQuery, List<RolDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRolesHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<RolDto>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
        => await _context.Roles
            .AsNoTracking()
            .Select(r => new RolDto(r.Id, r.Nombre, r.Estado))
            .ToListAsync(cancellationToken);
}
