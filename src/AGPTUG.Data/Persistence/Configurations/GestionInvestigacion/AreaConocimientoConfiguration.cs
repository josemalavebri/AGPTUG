namespace AGPTUG.Data.Persistence.Configurations.GestionInvestigacion;

public class AreaConocimientoConfiguration
    : IEntityTypeConfiguration<AreaConocimiento>
{
    public void Configure(EntityTypeBuilder<AreaConocimiento> builder)
    {
        builder.ToTable("AreasConocimiento");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Descripcion)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasIndex(x => x.Nombre)
            .IsUnique();

        builder.Property(x => x.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        
        builder.HasData(
            new AreaConocimiento
            {
                Id = 1,
                Nombre = "Desarrollo de software",
                Descripcion = "Diseño y construcción de aplicaciones y sistemas de software."
            },
            new AreaConocimiento
            {
                Id = 2,
                Nombre = "Inteligencia artificial",
                Descripcion = "Métodos y sistemas de aprendizaje automático, razonamiento y generación de contenido."
            },
            new AreaConocimiento
            {
                Id = 3,
                Nombre = "Bases de datos",
                Descripcion = "Modelado, almacenamiento, consulta y administración de datos."
            },
            new AreaConocimiento
            {
                Id = 4,
                Nombre = "Redes y telecomunicaciones",
                Descripcion = "Comunicación de datos, conectividad e infraestructura de redes."
            },
            new AreaConocimiento
            {
                Id = 5,
                Nombre = "Ingeniería de software",
                Descripcion = "Procesos, arquitectura y calidad durante el ciclo de vida del software."
            },
            new AreaConocimiento
            {
                Id = 6,
                Nombre = "Seguridad informática",
                Descripcion = "Protección de sistemas, redes y datos frente a amenazas."
            }
        );
    }
}
