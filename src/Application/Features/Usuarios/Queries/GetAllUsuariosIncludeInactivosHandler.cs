using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Queries;

public sealed class GetAllUsuariosIncludeInactivosHandler : IRequestHandler<GetAllUsuariosIncludeInactivosQuery, List<UsuarioDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsuariosIncludeInactivosHandler(IApplicationDbContext context)
        => _context = context;

    public async Task<List<UsuarioDto>> Handle(GetAllUsuariosIncludeInactivosQuery request, CancellationToken cancellationToken)
    {
        return await _context.Usuarios
            .IgnoreQueryFilters()
            .OrderBy(u => u.Nombre)
            .Select(u => new UsuarioDto(
                u.Id,
                u.Nombre,
                u.Email,
                u.Estado,
                u.FechaCreacion,
                u.Roles
                    .Where(r => r.Estado)
                    .Select(r => r.Rol.Nombre)
                    .ToList()
            ))
            .ToListAsync(cancellationToken);
    }
}