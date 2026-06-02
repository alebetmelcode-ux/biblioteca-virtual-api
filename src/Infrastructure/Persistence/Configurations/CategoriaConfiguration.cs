using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("IdCategoria")
            .UseIdentityColumn();

        builder.Property(x => x.Nombre)
            .HasColumnName("NombreCategoria")
            .IsRequired()
            .HasMaxLength(120)
            .IsUnicode(false);

        builder.Property(x => x.Estado)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Nombre)
            .IsUnique()
            .HasDatabaseName("UQ_Categorias_NombreCategoria");

        // Relación inversa: una Categoría tiene muchos Documentos.
        // La FK se configura en DocumentoConfiguration.
        builder.HasMany(x => x.Documentos)
            .WithOne(x => x.Categoria)
            .HasForeignKey(x => x.IdCategoria)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => x.Estado == true);
    }
}