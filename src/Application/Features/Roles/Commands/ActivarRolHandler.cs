using Application.Common.Exceptions;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Roles.Commands;

public sealed class ActivarRolHandler : IRequestHandler<ActivarRolCommand>
{
    private readonly IApplicationDbContext _context;

    public ActivarRolHandler(IApplicationDbContext context)
        => _context = context;

    public async Task Handle(ActivarRolCommand request, CancellationToken cancellationToken)
    {
        var rol = await _context.Roles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Rol", request.Id);

        rol.Activar();
        await _context.SaveChangesAsync(cancellationToken);
    }
}