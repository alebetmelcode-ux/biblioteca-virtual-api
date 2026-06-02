namespace Domain.Entities;

/// <summary>
/// Entidad de unión N:M entre Usuario y Rol con payload (FechaAsignacion, Estado).
/// Constructor 'internal': solo el agregado Usuario puede crear asignaciones (DDD).
/// PK compuesta (IdUsuario, IdRol) — Fluent API.
/// Revocar rol = Estado false (Soft Delete).
/// Re-asignar rol revocado = Reactivar() en vez de INSERT (evita violación de PK).
/// </summary>
public sealed class UsuarioRol
{
    private UsuarioRol() { }

    internal UsuarioRol(Usuario usuario, int idRol)
    {
        Usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));
        if (idRol <= 0)
            throw new ArgumentException("El rol asignado no es válido.", nameof(idRol));

        IdRol = idRol;
        FechaAsignacion = DateTime.UtcNow;
        Estado = true;
    }

    public int IdUsuario { get; private set; }
    public int IdRol { get; private set; }
    public DateTime FechaAsignacion { get; private set; }
    public bool Estado { get; private set; }

    // Navegaciones (Fluent API)
    public Usuario Usuario { get; private set; } = null!;
    public Rol Rol { get; private set; } = null!;

    internal void Revocar() => Estado = false;

    internal void Reactivar()
    {
        Estado = true;
        FechaAsignacion = DateTime.UtcNow;
    }
}