namespace AGPTUG.Data.Persistence.Configurations.GestionInvestigacion;

public class LineaInvestigacionConfiguracion
    : IEntityTypeConfiguration<LineaInvestigacion>
{
    public void Configure(EntityTypeBuilder<LineaInvestigacion> builder)
    {
        builder.ToTable("LineasInvestigacion");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Descripcion)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasData(
            new LineaInvestigacion
            {
                Id = 1,
                Nombre = "Desarrollo",
                Descripcion = "Diseño, implementación y mejora de software, sistemas de datos, redes y soluciones de seguridad informática.",
                Activo = true
            },
            new LineaInvestigacion
            {
                Id = 2,
                Nombre = "Investigación",
                Descripcion = "Estudio y evaluación de métodos computacionales, con énfasis en inteligencia artificial y análisis de datos.",
                Activo = true
            }
        );
    }
}
