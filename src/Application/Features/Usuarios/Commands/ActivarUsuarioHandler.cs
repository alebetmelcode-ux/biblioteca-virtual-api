using Application.Common.Exceptions;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Commands;

public sealed class ActivarUsuarioHandler : IRequestHandler<ActivarUsuarioCommand>
{
    private readonly IApplicationDbContext _context;

    public ActivarUsuarioHandler(IApplicationDbContext context)
        => _context = context;

    public async Task Handle(ActivarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Usuario", request.Id);

        usuario.Activar();
        await _context.SaveChangesAsync(cancellationToken);
    }
}