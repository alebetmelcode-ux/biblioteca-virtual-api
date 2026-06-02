using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Queries;


// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class GetAllUsuariosHandler : IRequestHandler<GetAllUsuariosQuery, List<UsuarioDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsuariosHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<UsuarioDto>> Handle(GetAllUsuariosQuery request, CancellationToken cancellationToken)
        => await _context.Usuarios
            .AsNoTracking()
            .Select(u => new UsuarioDto(
                u.Id,
                u.Nombre,
                u.Email,
                u.Estado,
                u.FechaCreacion,
                u.Roles.Select(ur => ur.Rol.Nombre).ToList()  // proyección directa a SQL (roles activos por HasQueryFilter)
            ))
            .ToListAsync(cancellationToken);
}
