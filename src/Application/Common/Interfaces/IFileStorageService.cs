namespace Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> GuardarPdfAsync(Stream stream, string nombreOriginal, CancellationToken ct);
    void Eliminar(string rutaRelativa);
}