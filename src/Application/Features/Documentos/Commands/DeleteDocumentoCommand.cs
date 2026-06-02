using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Documentos.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public sealed record DeleteDocumentoCommand(int Id) : IRequest<Unit>;

