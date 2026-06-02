using Application.Common.DTOs;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documentos.Queries;

// ── Query ────────────────────────────────────────────────────────────────────
public sealed record GetDocumentoByIdQuery(int Id) : IRequest<DocumentoDto>;
