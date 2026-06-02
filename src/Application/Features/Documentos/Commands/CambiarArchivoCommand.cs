using MediatR;

namespace Application.Features.Documentos.Commands;

public sealed record CambiarArchivoCommand(int Id, string NuevaRutaArchivo) : IRequest;