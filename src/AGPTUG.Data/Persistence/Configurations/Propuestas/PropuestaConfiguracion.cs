
using AGPTUG.Data.Persistence.Entities.Propuestas;
using AGPTUG.Data.Persistence.Entities.Revisiones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Propuestas;

public class PropuestaConfiguracion
    : IEntityTypeConfiguration<Propuesta>
{
    public void Configure(EntityTypeBuilder<Propuesta> builder)
    {
        builder.ToTable("Propuestas");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.CicloAcademicoId)
            .IsRequired();

        builder.Property(e => e.PilotoId)
            .IsRequired(false);

        builder.Property(e => e.FechaRegistro)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.CicloAcademicoId);

        builder.HasIndex(e => e.PilotoId);

        builder.HasOne(e => e.CicloAcademico)
            .WithMany(e => e.Propuestas)
            .HasForeignKey(e => e.CicloAcademicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Piloto)
            .WithMany(e => e.PropuestasDerivadas)
            .HasForeignKey(e => e.PilotoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Asignaciones)
            .WithOne(e => e.Propuesta)
            .HasForeignKey(e => e.PropuestaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
