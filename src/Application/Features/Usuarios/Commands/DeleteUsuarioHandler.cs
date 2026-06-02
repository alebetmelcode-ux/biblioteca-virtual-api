using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Usuarios.Commands;



// ── Handler (Soft Delete) ─────────────────────────────────────────────────────
public sealed class DeleteUsuarioHandler : IRequestHandler<DeleteUsuarioCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteUsuarioHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(DeleteUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Usuario), request.Id);

        usuario.Desactivar();
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}