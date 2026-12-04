
using AGPTUG.Data.Persistence.Entities.Personas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.Personas;

public class PersonaConfiguracion
    : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        builder.ToTable("Personas");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Cedula)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(e => e.Nombres)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Apellidos)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.CorreoPersonal)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Telefono)
            .HasMaxLength(15)
            .IsRequired(false);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(e => e.TipoTrabajoTitulacionId)
            .IsRequired();

        builder.HasIndex(e => e.Cedula)
            .IsUnique();

        builder.HasIndex(e => e.CorreoPersonal)
            .IsUnique();

        builder.HasOne(e => e.TipoTrabajoTitulacion)
            .WithMany(e => e.Personas)
            .HasForeignKey(e => e.TipoTrabajoTitulacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
