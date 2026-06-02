using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("IdRol")
            .UseIdentityColumn();

        builder.Property(x => x.Nombre)
            .HasColumnName("NombreRol")
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(x => x.Estado)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Nombre)
            .IsUnique()
            .HasDatabaseName("UQ_Roles_NombreRol");

        // Soft Delete: las consultas cotidianas solo ven registros activos.
        builder.HasQueryFilter(x => x.Estado == true);
    }
}