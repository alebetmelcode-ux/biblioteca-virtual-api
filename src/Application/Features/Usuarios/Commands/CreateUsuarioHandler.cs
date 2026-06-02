using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class CreateUsuarioHandler : IRequestHandler<CreateUsuarioCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _hasher;

    public CreateUsuarioHandler(IApplicationDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<int> Handle(CreateUsuarioCommand request, CancellationToken cancellationToken)
    {
        var passwordHash = _hasher.Hash(request.Password);
        var usuario = new Usuario(request.Nombre, request.Email, passwordHash);

        foreach (var rolId in request.RolesIds)
            usuario.AsignarRol(rolId);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);
        return usuario.Id;
    }
}