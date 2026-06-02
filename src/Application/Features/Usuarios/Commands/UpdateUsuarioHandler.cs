using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Usuarios.Commands;

// ── Handler ───────────────────────────────────────────────────────────────────
public sealed class UpdateUsuarioHandler : IRequestHandler<UpdateUsuarioCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateUsuarioHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Usuario), request.Id);

        usuario.Actualizar(request.Nombre, request.Email);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
