using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

/// <summary>
/// Controlador base compartido.
/// Centraliza ISender (MediatR) y el helper para leer el Id del usuario del JWT.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected readonly ISender Sender;

    protected BaseController(ISender sender) => Sender = sender;

    /// <summary>
    /// Extrae el IdUsuario desde el claim 'sub' del JWT.
    /// Lanza UnauthorizedAccessException si el token no contiene el claim.
    /// </summary>
    protected int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (claim is null || !int.TryParse(claim, out var id))
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        return id;
    }
}