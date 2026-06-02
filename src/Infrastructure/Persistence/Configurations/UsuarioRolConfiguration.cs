using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("UsuarioRol");

        // PK compuesta — evita asignar el mismo rol dos veces al mismo usuario.
        builder.HasKey(x => new { x.IdUsuario, x.IdRol });

        builder.Property(x => x.FechaAsignacion)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(x => x.Estado)
            .IsRequired()
            .HasDefaultValue(true);

        // Relación N:M — UsuarioRol -> Usuario
        // ⚠️ El repositorio que gestione AsignarRol/RevocarRol debe llamar
        //    .IgnoreQueryFilters() al cargar Usuario.Roles para ver
        //    las asignaciones revocadas (Estado = false) y poder reactivarlas.
        builder.HasOne(x => x.Usuario)
            .WithMany(x => x.Roles)
            .HasForeignKey(x => x.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación N:M — UsuarioRol -> Rol
        // Rol no expone colección de UsuarioRol (no la necesita en este dominio).
        builder.HasOne(x => x.Rol)
            .WithMany()
            .HasForeignKey(x => x.IdRol)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft Delete sobre entidad de unión.
        builder.HasQueryFilter(x => x.Estado == true);
    }
}