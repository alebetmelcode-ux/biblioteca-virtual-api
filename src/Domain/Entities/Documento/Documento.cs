namespace Domain.Entities;

/// <summary>
/// Raíz de agregado Documento. Referencia Categoria y Usuario por FK.
/// Mapea a tabla 'Documentos'. Fluent API: Id -> IdDocumento.
/// RutaArchivo = ruta relativa en disco (wwwroot/documentos/).
/// Solo el Administrador puede subir — regla de PERMISOS en API, no en dominio.
/// </summary>
public sealed class Documento
{
    private Documento() { }

    public Documento(int idCategoria, int idUsuario, string titulo, string rutaArchivo, string? autor = null)
    {
        if (idCategoria <= 0)
            throw new ArgumentException("La categoría es obligatoria.", nameof(idCategoria));
        if (idUsuario <= 0)
            throw new ArgumentException("El usuario es obligatorio.", nameof(idUsuario));

        IdCategoria = idCategoria;
        IdUsuario = idUsuario;
        Titulo = ValidarTitulo(titulo);
        RutaArchivo = ValidarRuta(rutaArchivo);
        Autor = ValidarAutor(autor);
        Estado = true;
        FechaSubida = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Titulo { get; private set; } = null!;
    public string? Autor { get; private set; }
    public string RutaArchivo { get; private set; } = null!;
    public int IdCategoria { get; private set; }
    public int IdUsuario { get; private set; }
    public DateTime FechaSubida { get; private set; }
    public bool Estado { get; private set; }

    // Navegaciones (Fluent API)
    public Categoria Categoria { get; private set; } = null!;
    public Usuario Usuario { get; private set; } = null!;

    // ── Comportamiento ────────────────────────────────────────────────────────

    /// <summary>Actualiza metadatos del documento.</summary>
    public void Actualizar(int idCategoria, string titulo, string? autor)
    {
        if (idCategoria <= 0)
            throw new ArgumentException("La categoría es obligatoria.", nameof(idCategoria));

        IdCategoria = idCategoria;
        Titulo = ValidarTitulo(titulo);
        Autor = ValidarAutor(autor);
    }

    /// <summary>Reemplaza el archivo físico (re-upload del PDF).</summary>
    public void CambiarArchivo(string rutaArchivo)
        => RutaArchivo = ValidarRuta(rutaArchivo);

    public void Activar() => Estado = true;
    public void Desactivar() => Estado = false;

    // ── Validaciones privadas ─────────────────────────────────────────────────

    private static string ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título es obligatorio.", nameof(titulo));
        var v = titulo.Trim();
        if (v.Length > 200)
            throw new ArgumentException("El título no puede superar los 200 caracteres.", nameof(titulo));
        return v;
    }

    private static string ValidarRuta(string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
            throw new ArgumentException("La ruta del archivo es obligatoria.", nameof(ruta));
        var v = ruta.Trim();
        if (v.Length > 500)
            throw new ArgumentException("La ruta no puede superar los 500 caracteres.", nameof(ruta));
        return v;
    }

    private static string? ValidarAutor(string? autor)
    {
        var v = string.IsNullOrWhiteSpace(autor) ? null : autor.Trim();
        if (v is { Length: > 150 })
            throw new ArgumentException("El autor no puede superar los 150 caracteres.", nameof(autor));
        return v;
    }
}