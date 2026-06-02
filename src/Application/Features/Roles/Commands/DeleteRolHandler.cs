using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Roles.Commands;

public sealed class DeleteRolHandler : IRequestHandler<DeleteRolCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteRolHandler(IApplicationDbContext context) => _context = context;

    public async Task<Unit> Handle(DeleteRolCommand request, CancellationToken cancellationToken)
    {
        var rol = await _context.Roles.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Rol), request.Id);

        rol.Desactivar();
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}