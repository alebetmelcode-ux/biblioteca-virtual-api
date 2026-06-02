using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Roles.Commands;

public sealed class CreateRolHandler : IRequestHandler<CreateRolCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateRolHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateRolCommand request, CancellationToken cancellationToken)
    {
        var rol = new Rol(request.Nombre);
        _context.Roles.Add(rol);
        await _context.SaveChangesAsync(cancellationToken);
        return rol.Id;
    }
}
