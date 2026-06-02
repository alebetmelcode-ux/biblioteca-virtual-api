using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class CambiarPasswordHandler : IRequestHandler<CambiarPasswordCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _hasher;

    public CambiarPasswordHandler(IApplicationDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<Unit> Handle(CambiarPasswordCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios.FindAsync([request.IdUsuario], cancellationToken)
            ?? throw new NotFoundException(nameof(Usuario), request.IdUsuario);

        if (!_hasher.Verify(request.PasswordActual, usuario.Password))
            throw new ArgumentException("El password actual no es correcto.");

        var nuevoHash = _hasher.Hash(request.NuevoPassword);
        usuario.CambiarPassword(nuevoHash);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
