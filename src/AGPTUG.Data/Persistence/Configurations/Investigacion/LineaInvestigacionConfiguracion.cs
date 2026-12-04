using AGPTUG.Data.Persistence.Entities.Investigacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Investigacion;

public class LineaInvestigacionConfiguracion
    : IEntityTypeConfiguration<LineaInvestigacion>
{
    public void Configure(EntityTypeBuilder<LineaInvestigacion> builder)
    {
        builder.ToTable("LineasInvestigacion");

        // Clave primaria
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Descripcion)
            .IsRequired(false);

        // Índices
        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        // Relaciones
        builder.HasMany(e => e.Sublineas)
            .WithOne(e => e.LineaInvestigacion)
            .HasForeignKey(e => e.LineaInvestigacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
