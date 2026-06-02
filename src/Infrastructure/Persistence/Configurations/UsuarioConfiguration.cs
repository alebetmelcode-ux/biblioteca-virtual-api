using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("IdUsuario")
            .UseIdentityColumn();

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(120)
            .IsUnicode(false);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(120)
            .IsUnicode(false);

        builder.Property(x => x.Password)
            .IsRequired()
            .HasMaxLength(255)
            .IsUnicode(false);

        builder.Property(x => x.Estado)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.FechaCreacion)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("UQ_Usuarios_Email");

        // Colección de roles respaldada por el campo privado '_roles'.
        // EF Core la descubre por convención de nombre, pero se configura
        // explícitamente para garantizar el acceso por campo (DDD encapsulación).
        builder.Navigation(x => x.Roles)
            .HasField("_roles")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // La relación HasMany/WithOne se configura en UsuarioRolConfiguration.

        builder.HasQueryFilter(x => x.Estado == true);
    }
}