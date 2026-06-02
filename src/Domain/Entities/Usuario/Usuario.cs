namespace Domain.Entities;

/// <summary>
/// Raíz de agregado Usuario. Gestiona sus asignaciones de rol (N:M via UsuarioRol).
/// Mapea a tabla 'Usuarios'. Fluent API: Id -> IdUsuario.
/// 'Password' recibe el hash ya calculado — el hashing vive en Application (BCrypt/Argon2).
/// </summary>
public sealed class Usuario
{
    private readonly List<UsuarioRol> _roles = new();

    private Usuario() { }

    public Usuario(string nombre, string email, string passwordHash)
    {
        Nombre = ValidarNombre(nombre);
        Email = ValidarEmail(email);
        Password = ValidarPassword(passwordHash);
        Estado = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Nombre { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Password { get; private set; } = null!;
    public bool Estado { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    /// <summary>Asignaciones de rol activas e inactivas. Solo lectura desde fuera del agregado.</summary>
    public IReadOnlyCollection<UsuarioRol> Roles => _roles.AsReadOnly();

    // ── Comportamiento ────────────────────────────────────────────────────────

    public void Actualizar(string nombre, string email)
    {
        Nombre = ValidarNombre(nombre);
        Email = ValidarEmail(email);
    }

    /// <summary>Recibe el nuevo hash ya calculado en Application.</summary>
    public void CambiarPassword(string passwordHash)
        => Password = ValidarPassword(passwordHash);

    /// <summary>
    /// Asigna un rol. Si ya existe una asignación revocada, la reactiva.
    /// ⚠️ El repositorio debe cargar _roles con IgnoreQueryFilters()
    /// para exponer filas con Estado = false antes de llamar a este método.
    /// </summary>
    public void AsignarRol(int idRol)
    {
        if (idRol <= 0)
            throw new ArgumentException("El rol asignado no es válido.", nameof(idRol));

        var existente = _roles.FirstOrDefault(r => r.IdRol == idRol);
        if (existente is null)
            _roles.Add(new UsuarioRol(this, idRol));
        else
            existente.Reactivar();
    }

    /// <summary>Revoca un rol activo (Soft Delete en UsuarioRol).</summary>
    public void RevocarRol(int idRol)
    {
        var asignacion = _roles.FirstOrDefault(r => r.IdRol == idRol && r.Estado);
        asignacion?.Revocar();
    }

    public void Activar() => Estado = true;
    public void Desactivar() => Estado = false;

    // ── Validaciones privadas ─────────────────────────────────────────────────

    private static string ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
        var v = nombre.Trim();
        if (v.Length > 120)
            throw new ArgumentException("El nombre no puede superar los 120 caracteres.", nameof(nombre));
        return v;
    }

    private static string ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email es obligatorio.", nameof(email));
        var v = email.Trim();
        if (v.Length > 120)
            throw new ArgumentException("El email no puede superar los 120 caracteres.", nameof(email));
        if (!v.Contains('@') || !v.Contains('.'))
            throw new ArgumentException("El formato del email no es válido.", nameof(email));
        return v;
    }

    private static string ValidarPassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El password es obligatorio.", nameof(passwordHash));
        if (passwordHash.Length > 255)
            throw new ArgumentException("El hash del password excede el tamaño permitido.", nameof(passwordHash));
        return passwordHash;
    }
}