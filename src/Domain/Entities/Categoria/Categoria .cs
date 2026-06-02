namespace Domain.Entities;

/// <summary>
/// Catálogo de categorías para clasificar documentos.
/// Mapea a tabla 'Categorias'. Fluent API: Id -> IdCategoria, Nombre -> NombreCategoria.
/// Solo el Administrador puede crearla — regla de PERMISOS en API, no en dominio.
/// </summary>
public sealed class Categoria
{
    private Categoria() { }

    public Categoria(string nombre)
    {
        Nombre = Validar(nombre);
        Estado = true;
    }

    public int Id { get; private set; }
    public string Nombre { get; private set; } = null!;
    public bool Estado { get; private set; }

    // Navegación inversa (Fluent API)
    public IReadOnlyCollection<Documento> Documentos => _documentos.AsReadOnly();
    private readonly List<Documento> _documentos = new();

    public void Actualizar(string nombre) => Nombre = Validar(nombre);
    public void Activar() => Estado = true;
    public void Desactivar() => Estado = false;

    private static string Validar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la categoría es obligatorio.", nameof(nombre));

        var v = nombre.Trim();
        if (v.Length > 120)
            throw new ArgumentException("El nombre no puede superar los 120 caracteres.", nameof(nombre));

        return v;
    }
}
