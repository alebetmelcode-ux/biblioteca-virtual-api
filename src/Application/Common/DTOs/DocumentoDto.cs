namespace Application.Common.DTOs;

public sealed record DocumentoDto(
    int Id,
    string Titulo,
    string? Autor,
    string RutaArchivo,
    int IdCategoria,
    string NombreCategoria,
    int IdUsuario,
    DateTime FechaSubida,
    bool Estado
);