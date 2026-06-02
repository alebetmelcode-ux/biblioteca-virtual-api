using Domain.Entities;

namespace Application.Common.Interfaces;

public interface ITokenService
{
    string GenerarToken(Usuario usuario);
}