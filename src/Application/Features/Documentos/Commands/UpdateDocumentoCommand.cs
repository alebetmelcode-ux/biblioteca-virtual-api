using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Documentos.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public sealed record UpdateDocumentoCommand(
    int Id,
    string Titulo,
    string? Autor,
    int IdCategoria
) : IRequest<Unit>;

