
using AGPTUG.Data.Persistence.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Usuarios;

public class TipoTrabajoTitulacionConfiguracion
    : IEntityTypeConfiguration<TipoTrabajoTitulacion>
{
    public void Configure(EntityTypeBuilder<TipoTrabajoTitulacion> builder)
    {
        builder.ToTable("TiposTrabajosTitulacion");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasMany(e => e.Personas)
            .WithOne(e => e.TipoTrabajoTitulacion)
            .HasForeignKey(e => e.TipoTrabajoTitulacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
