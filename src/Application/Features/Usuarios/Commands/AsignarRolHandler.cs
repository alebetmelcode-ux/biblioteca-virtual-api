using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Commands;


// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class AsignarRolHandler : IRequestHandler<AsignarRolCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public AsignarRolHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(AsignarRolCommand request, CancellationToken cancellationToken)
    {
        // IgnoreQueryFilters: carga _roles con activos E inactivos para que
        // Usuario.AsignarRol() pueda reactivar una asignación revocada
        // sin violar la PK compuesta (IdUsuario, IdRol).
        // El filtro manual 'u.Estado == true' garantiza que el usuario esté activo.
        var usuario = await _context.Usuarios
            .IgnoreQueryFilters()
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == request.IdUsuario && u.Estado, cancellationToken)
            ?? throw new NotFoundException(nameof(Usuario), request.IdUsuario);

        // Verifica que el rol exista y esté activo
        var rolExiste = await _context.Roles
            .AnyAsync(r => r.Id == request.IdRol, cancellationToken);
        if (!rolExiste)
            throw new NotFoundException(nameof(Rol), request.IdRol);

        usuario.AsignarRol(request.IdRol);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
