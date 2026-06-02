using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Rol> Roles { get; }
    DbSet<Categoria> Categorias { get; }
    DbSet<Usuario> Usuarios { get; }
    DbSet<UsuarioRol> UsuarioRoles { get; }
    DbSet<Documento> Documentos { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
