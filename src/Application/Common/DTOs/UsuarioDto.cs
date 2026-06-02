namespace Application.Common.DTOs;

public sealed record UsuarioDto(
    int Id,
    string Nombre,
    string Email,
    bool Estado,
    DateTime FechaCreacion,
    IReadOnlyList<string> Roles
);