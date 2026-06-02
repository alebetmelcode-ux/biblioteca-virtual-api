using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Roles.Commands;

public sealed class UpdateRolHandler : IRequestHandler<UpdateRolCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateRolHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(UpdateRolCommand request, CancellationToken cancellationToken)
    {
        var rol = await _context.Roles.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Rol), request.Id);

        rol.Actualizar(request.Nombre);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
