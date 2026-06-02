using Application.Common.Interfaces;
using MediatR;

namespace Application.Features.Documentos.Commands;

public sealed class CambiarArchivoCommandHandler : IRequestHandler<CambiarArchivoCommand>
{
    private readonly IApplicationDbContext _context;

    public CambiarArchivoCommandHandler(IApplicationDbContext context)
        => _context = context;

    public async Task Handle(CambiarArchivoCommand request, CancellationToken cancellationToken)
    {
        var documento = await _context.Documentos.FindAsync(
            new object[] { request.Id }, cancellationToken)
            ?? throw new KeyNotFoundException($"Documento {request.Id} no encontrado.");

        documento.CambiarArchivo(request.NuevaRutaArchivo);

        await _context.SaveChangesAsync(cancellationToken);
    }
}