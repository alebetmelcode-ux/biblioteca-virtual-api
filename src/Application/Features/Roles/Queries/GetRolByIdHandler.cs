using Application.Common.DTOs;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Roles.Queries;

public sealed class GetRolByIdHandler : IRequestHandler<GetRolByIdQuery, RolDto>
{
    private readonly IApplicationDbContext _context;

    public GetRolByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<RolDto> Handle(GetRolByIdQuery request, CancellationToken cancellationToken)
        => await _context.Roles
            .AsNoTracking()
            .Where(r => r.Id == request.Id)
            .Select(r => new RolDto(r.Id, r.Nombre, r.Estado))
            .FirstOrDefaultAsync(cancellationToken)
           ?? throw new NotFoundException(nameof(Rol), request.Id);
}