using MediatR;

namespace Application.Features.Documentos.Commands;

public sealed record ActivarDocumentoCommand(int Id) : IRequest;