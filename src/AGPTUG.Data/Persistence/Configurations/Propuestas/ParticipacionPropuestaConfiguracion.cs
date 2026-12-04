
using AGPTUG.Data.Persistence.Entities.Propuestas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Propuestas;

public class ParticipacionPropuestaConfiguracion
    : IEntityTypeConfiguration<ParticipacionPropuesta>
{
    public void Configure(EntityTypeBuilder<ParticipacionPropuesta> builder)
    {
        builder.ToTable("ParticipacionesPropuestas");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PropuestaId)
            .IsRequired();

        builder.Property(e => e.EstudianteId)
            .IsRequired();

        builder.Property(e => e.CicloAcademicoId)
            .IsRequired();

        builder.HasIndex(e => new
        {
            e.PropuestaId,
            e.EstudianteId,
            e.CicloAcademicoId
        }).IsUnique();

        builder.HasIndex(e => new
        {
            e.EstudianteId,
            e.CicloAcademicoId
        });

        builder.HasOne(e => e.Propuesta)
            .WithMany(e => e.Participaciones)
            .HasForeignKey(e => e.PropuestaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Estudiante)
            .WithMany(e => e.Participaciones)
            .HasForeignKey(e => e.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.CicloAcademico)
            .WithMany(e => e.Participaciones)
            .HasForeignKey(e => e.CicloAcademicoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
