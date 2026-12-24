namespace AGPTUG.Data.Persistence.Configurations.GestionInvestigacion;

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
            .HasMaxLength(500)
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

        builder.HasData(
            new SublineaInvestigacion
            {
                Id = 1,
                Nombre = "Desarrollo de Software",
                LineaInvestigacionId = 1,
                Activo = true
            },
            new SublineaInvestigacion
            {
                Id = 2,
                Nombre = "Inteligencia Artificial",
                LineaInvestigacionId = 2,
                Activo = true
            },
            new SublineaInvestigacion
            {
                Id = 3,
                Nombre = "Bases de Datos",
                LineaInvestigacionId = 1,
                Activo = true
            },
            new SublineaInvestigacion
            {
                Id = 4,
                Nombre = "Redes y Telecomunicaciones",
                LineaInvestigacionId = 1,
                Activo = true
            },
            new SublineaInvestigacion
            {
                Id = 5,
                Nombre = "Ingeniería de Software",
                LineaInvestigacionId = 1,
                Activo = true
            },
            new SublineaInvestigacion
            {
                Id = 6,
                Nombre = "Seguridad Informática",
                LineaInvestigacionId = 1,
                Activo = true
            }
        );
    }
}
