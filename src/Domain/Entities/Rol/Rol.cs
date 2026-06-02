namespace Domain.Entities;

/// <summary>
/// Catálogo de roles del sistema (Administrador, Docente, Estudiante).
/// Mapea a tabla 'Roles'. Fluent API: Id -> IdRol, Nombre -> NombreRol.
/// </summary>
public sealed class Rol
{
    private Rol() { }

    public Rol(string nombre)
    {
        Nombre = Validar(nombre);
        Estado = true;
    }

    public int Id { get; private set; }
    public string Nombre { get; private set; } = null!;
    public bool Estado { get; private set; }

    public void Actualizar(string nombre) => Nombre = Validar(nombre);
    public void Activar() => Estado = true;
    public void Desactivar() => Estado = false;

    private static string Validar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del rol es obligatorio.", nameof(nombre));

        var v = nombre.Trim();
        if (v.Length > 50)
            throw new ArgumentException("El nombre del rol no puede superar los 50 caracteres.", nameof(nombre));

        return v;
    }
}
