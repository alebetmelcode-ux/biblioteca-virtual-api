namespace Application.Common.Exceptions;

/// <summary>
/// Se lanza cuando una entidad no es encontrada por su Id.
/// La capa de API la traduce a HTTP 404.
/// </summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string entidad, object clave)
        : base($"'{entidad}' con Id '{clave}' no fue encontrado.") { }
}