using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Commands;



// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class RevocarRolHandler : IRequestHandler<RevocarRolCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public RevocarRolHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(RevocarRolCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Roles)   // solo roles activos (HasQueryFilter)
            .FirstOrDefaultAsync(u => u.Id == request.IdUsuario, cancellationToken)
            ?? throw new NotFoundException(nameof(Usuario), request.IdUsuario);

        usuario.RevocarRol(request.IdRol);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}