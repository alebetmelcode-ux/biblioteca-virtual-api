using Application.Common.DTOs;
using Application.Common.Interfaces;
using Application.Features.Documentos.Commands;
using Application.Features.Documentos.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
public sealed class DocumentosController : BaseController
{
    private readonly IFileStorageService _fileStorage;
    private const long MaxFileSizeBytes = 52_428_800;
    private const string TipoMimePdf = "application/pdf";

    public DocumentosController(ISender sender, IFileStorageService fileStorage)
        : base(sender)
        => _fileStorage = fileStorage;

    [HttpGet]
    [ProducesResponseType(typeof(List<DocumentoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var documentos = await Sender.Send(new GetAllDocumentosQuery(), ct);
        return Ok(documentos);
    }

    [HttpGet("todos")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(typeof(List<DocumentoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTodos(CancellationToken ct)
    {
        var documentos = await Sender.Send(new GetAllDocumentosIncludeInactivosQuery(), ct);
        return Ok(documentos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DocumentoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var documento = await Sender.Send(new GetDocumentoByIdQuery(id), ct);
        return Ok(documento);
    }

    [HttpGet("categoria/{idCategoria:int}")]
    [ProducesResponseType(typeof(List<DocumentoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCategoria(int idCategoria, CancellationToken ct)
    {
        var documentos = await Sender.Send(new GetDocumentosByCategoriaQuery(idCategoria), ct);
        return Ok(documentos);
    }

    [HttpPost]
    [Authorize(Policy = "SoloAdministrador")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromForm] CreateDocumentoRequest request,
        IFormFile archivoPdf,
        CancellationToken ct)
    {
        var validacion = ValidarPdf(archivoPdf);
        if (validacion is not null) return BadRequest(validacion);

        await using var stream = archivoPdf.OpenReadStream();
        var rutaArchivo = await _fileStorage.GuardarPdfAsync(stream, archivoPdf.FileName, ct);

        var command = new CreateDocumentoCommand(
            request.Titulo,
            request.Autor,
            rutaArchivo,
            request.IdCategoria,
            GetCurrentUserId()
        );

        var id = await Sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "SoloAdministrador")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] UpdateDocumentoRequest request,
        IFormFile? archivoPdf,
        CancellationToken ct)
    {
        var metadataCommand = new UpdateDocumentoCommand(
            id,
            request.Titulo,
            request.Autor,
            request.IdCategoria
        );
        await Sender.Send(metadataCommand, ct);

        if (archivoPdf is not null)
        {
            var validacion = ValidarPdf(archivoPdf);
            if (validacion is not null) return BadRequest(validacion);

            await using var stream = archivoPdf.OpenReadStream();
            var nuevaRuta = await _fileStorage.GuardarPdfAsync(stream, archivoPdf.FileName, ct);

            var docActual = await Sender.Send(new GetDocumentoByIdQuery(id), ct);
            _fileStorage.Eliminar(docActual.RutaArchivo);

            await Sender.Send(new CambiarArchivoCommand(id, nuevaRuta), ct);
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await Sender.Send(new DeleteDocumentoCommand(id), ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/activar")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activar(int id, CancellationToken ct)
    {
        await Sender.Send(new ActivarDocumentoCommand(id), ct);
        return NoContent();
    }

    private static string? ValidarPdf(IFormFile archivo)
    {
        if (archivo is null || archivo.Length == 0)
            return "El archivo PDF es obligatorio.";
        if (archivo.Length > MaxFileSizeBytes)
            return "El archivo no puede superar los 50 MB.";
        if (!archivo.ContentType.Equals(TipoMimePdf, StringComparison.OrdinalIgnoreCase)
            && !Path.GetExtension(archivo.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            return "Solo se permiten archivos en formato PDF.";
        return null;
    }
}

public sealed record CreateDocumentoRequest(string Titulo, string? Autor, int IdCategoria);
public sealed record UpdateDocumentoRequest(string Titulo, string? Autor, int IdCategoria);