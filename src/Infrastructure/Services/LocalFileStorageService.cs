using Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

/// <summary>
/// Guarda PDFs en wwwroot/documentos/{guid}.pdf.
/// Para escalar a nube (Azure Blob, S3) basta reemplazar esta clase
/// sin tocar Application ni Domain.
/// </summary>
public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _carpetaBase;
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(IWebHostEnvironment env, ILogger<LocalFileStorageService> logger)
    {
        _logger = logger;
        _carpetaBase = Path.Combine(env.WebRootPath, "documentos");
        Directory.CreateDirectory(_carpetaBase); // crea la carpeta si no existe
    }

    public async Task<string> GuardarPdfAsync(Stream stream, string nombreOriginal, CancellationToken ct)
    {
        var extension = Path.GetExtension(nombreOriginal).ToLowerInvariant();
        var nombreUnico = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(_carpetaBase, nombreUnico);

        await using var fileStream = new FileStream(rutaFisica, FileMode.Create, FileAccess.Write);
        await stream.CopyToAsync(fileStream, ct);

        _logger.LogInformation("Archivo guardado: {Ruta}", rutaFisica);
        return $"/documentos/{nombreUnico}"; // ruta relativa que va a la BD
    }

    public void Eliminar(string rutaRelativa)
    {
        // Convierte la ruta relativa (/documentos/abc.pdf) a física
        var nombreArchivo = Path.GetFileName(rutaRelativa);
        var rutaFisica = Path.Combine(_carpetaBase, nombreArchivo);

        if (File.Exists(rutaFisica))
        {
            File.Delete(rutaFisica);
            _logger.LogInformation("Archivo eliminado: {Ruta}", rutaFisica);
        }
    }
}