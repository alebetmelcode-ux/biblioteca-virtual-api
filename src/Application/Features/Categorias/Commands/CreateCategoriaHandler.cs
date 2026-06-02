using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Categorias.Commands;

public sealed class CreateCategoriaHandler : IRequestHandler<CreateCategoriaCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateCategoriaHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateCategoriaCommand request, CancellationToken cancellationToken)
    {
        var categoria = new Categoria(request.Nombre);
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync(cancellationToken);
        return categoria.Id;
    }
}