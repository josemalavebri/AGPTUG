
using AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Usuarios;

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

        builder.HasIndex(x => x.Nombre)
            .IsUnique();

        builder.HasData(
            new AreaConocimiento
            {
                Id = 1,
                Nombre = "Desarrollo de software"
            },
            new AreaConocimiento
            {
                Id = 2,
                Nombre = "Inteligencia artificial"
            },
            new AreaConocimiento
            {
                Id = 3,
                Nombre = "Bases de datos"
            },
            new AreaConocimiento
            {
                Id = 4,
                Nombre = "Redes y telecomunicaciones"
            },
            new AreaConocimiento
            {
                Id = 5,
                Nombre = "Ingeniería de software"
            },
            new AreaConocimiento
            {
                Id = 6,
                Nombre = "Seguridad informática"
            }
        );
    }
}
