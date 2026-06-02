using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Commands;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Roles.Where(r => r.Estado))
                .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(
                u => u.Email == request.Email && u.Estado,
                cancellationToken)
            ?? throw new UnauthorizedAccessException("Credenciales invalidas.");

        if (!_passwordHasher.Verify(request.Password, usuario.Password))
            throw new UnauthorizedAccessException("Credenciales invalidas.");

        return _tokenService.GenerarToken(usuario);
    }
}
