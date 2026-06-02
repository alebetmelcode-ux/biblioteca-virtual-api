using Application.Common.DTOs;
using Application.Features.Usuarios.Commands;
using Application.Features.Usuarios.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
public sealed class UsuariosController : BaseController
{
    public UsuariosController(ISender sender) : base(sender) { }

    [HttpGet]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(typeof(List<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var usuarios = await Sender.Send(new GetAllUsuariosQuery(), ct);
        return Ok(usuarios);
    }

    [HttpGet("todos")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(typeof(List<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTodos(CancellationToken ct)
    {
        var usuarios = await Sender.Send(new GetAllUsuariosIncludeInactivosQuery(), ct);
        return Ok(usuarios);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var usuario = await Sender.Send(new GetUsuarioByIdQuery(id), ct);
        return Ok(usuario);
    }

    [HttpPost]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateUsuarioCommand command, CancellationToken ct)
    {
        var id = await Sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateUsuarioCommand command, CancellationToken ct)
    {
        await Sender.Send(command with { Id = id }, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await Sender.Send(new DeleteUsuarioCommand(id), ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/activar")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activar(int id, CancellationToken ct)
    {
        await Sender.Send(new ActivarUsuarioCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/roles")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AsignarRol(int id, [FromBody] AsignarRolRequest request, CancellationToken ct)
    {
        await Sender.Send(new AsignarRolCommand(id, request.IdRol), ct);
        return NoContent();
    }

    [HttpDelete("{id:int}/roles/{idRol:int}")]
    [Authorize(Policy = "SoloAdministrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevocarRol(int id, int idRol, CancellationToken ct)
    {
        await Sender.Send(new RevocarRolCommand(id, idRol), ct);
        return NoContent();
    }

    [HttpPut("{id:int}/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarPassword(int id, CambiarPasswordCommand command, CancellationToken ct)
    {
        await Sender.Send(command with { IdUsuario = id }, ct);
        return NoContent();
    }
}

public sealed record AsignarRolRequest(int IdRol);