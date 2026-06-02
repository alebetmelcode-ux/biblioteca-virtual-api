using Application.Common.DTOs;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categorias.Queries;


public sealed class GetCategoriaByIdHandler : IRequestHandler<GetCategoriaByIdQuery, CategoriaDto>
{
    private readonly IApplicationDbContext _context;

    public GetCategoriaByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<CategoriaDto> Handle(GetCategoriaByIdQuery request, CancellationToken cancellationToken)
        => await _context.Categorias
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CategoriaDto(c.Id, c.Nombre, c.Estado))
            .FirstOrDefaultAsync(cancellationToken)
           ?? throw new NotFoundException(nameof(Categoria), request.Id);
}
