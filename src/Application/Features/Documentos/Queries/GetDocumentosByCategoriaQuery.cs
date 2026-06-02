using Application.Common.DTOs;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documentos.Queries;

// ── Query ────────────────────────────────────────────────────────────────────
public sealed record GetDocumentosByCategoriaQuery(int IdCategoria) : IRequest<List<DocumentoDto>>;
