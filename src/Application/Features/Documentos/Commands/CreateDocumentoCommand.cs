using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Documentos.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
// RutaArchivo: la API guarda el PDF en wwwroot/documentos/ y envía la ruta aquí.
public sealed record CreateDocumentoCommand(
    string Titulo,
    string? Autor,
    string RutaArchivo,
    int IdCategoria,
    int IdUsuario
) : IRequest<int>;
