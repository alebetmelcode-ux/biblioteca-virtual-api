using Application.Common.DTOs;
using MediatR;

namespace Application.Features.Documentos.Queries;

public sealed record GetAllDocumentosIncludeInactivosQuery : IRequest<List<DocumentoDto>>;