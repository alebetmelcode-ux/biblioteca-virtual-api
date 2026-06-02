using Application.Common.Interfaces;

namespace Infrastructure.Services;

/// <summary>
/// Implementación de IPasswordHasher usando BCrypt.
/// NuGet requerido: BCrypt.Net-Next
/// </summary>
public sealed class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)
        => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

    public bool Verify(string password, string hash)
        => BCrypt.Net.BCrypt.Verify(password, hash);
}