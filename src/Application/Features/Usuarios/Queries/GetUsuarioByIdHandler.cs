using Application.Common.DTOs;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Queries;


// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class GetUsuarioByIdHandler : IRequestHandler<GetUsuarioByIdQuery, UsuarioDto>
{
    private readonly IApplicationDbContext _context;

    public GetUsuarioByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<UsuarioDto> Handle(GetUsuarioByIdQuery request, CancellationToken cancellationToken)
        => await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == request.Id)
            .Select(u => new UsuarioDto(
                u.Id,
                u.Nombre,
                u.Email,
                u.Estado,
                u.FechaCreacion,
                u.Roles.Select(ur => ur.Rol.Nombre).ToList()
            ))
            .FirstOrDefaultAsync(cancellationToken)
           ?? throw new NotFoundException(nameof(Usuario), request.Id);
}