
using AGPTUG.Data.Persistence.Entities.Investigacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Investigacion;

public class SublineaInvestigacionConfiguracion
    : IEntityTypeConfiguration<SublineaInvestigacion>
{
    public void Configure(EntityTypeBuilder<SublineaInvestigacion> builder)
    {
        builder.ToTable("SublineasInvestigacion");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Descripcion)
            .IsRequired(false);

        builder.Property(e => e.LineaInvestigacionId)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => new
        {
            e.LineaInvestigacionId,
            e.Nombre
        }).IsUnique();

        builder.HasOne(e => e.LineaInvestigacion)
            .WithMany(e => e.Sublineas)
            .HasForeignKey(e => e.LineaInvestigacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
