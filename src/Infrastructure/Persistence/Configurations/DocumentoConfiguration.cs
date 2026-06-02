using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class DocumentoConfiguration : IEntityTypeConfiguration<Documento>
{
    public void Configure(EntityTypeBuilder<Documento> builder)
    {
        builder.ToTable("Documentos");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("IdDocumento")
            .UseIdentityColumn();

        builder.Property(x => x.Titulo)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);

        // Autor es nullable — un documento puede no tener autor registrado.
        builder.Property(x => x.Autor)
            .IsRequired(false)
            .HasMaxLength(150)
            .IsUnicode(false);

        builder.Property(x => x.RutaArchivo)
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode(false);

        builder.Property(x => x.FechaSubida)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(x => x.Estado)
            .IsRequired()
            .HasDefaultValue(true);

        // FK -> Categorias
        // ⚠️ EF Core 9 lanza un warning cuando la entidad dependiente (Documento)
        //    y su principal (Categoria) tienen HasQueryFilter distinto nivel.
        //    Ambas tienen Estado = true, así que en flujo normal siempre hay
        //    coherencia. Para consultas de auditoría usar .IgnoreQueryFilters().
        builder.HasOne(x => x.Categoria)
            .WithMany(x => x.Documentos)
            .HasForeignKey(x => x.IdCategoria)
            .OnDelete(DeleteBehavior.Restrict);

        // FK -> Usuarios
        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => x.Estado == true);
    }
}