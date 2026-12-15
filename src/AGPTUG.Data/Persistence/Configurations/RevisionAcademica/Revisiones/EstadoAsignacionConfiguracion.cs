namespace AGPTUG.Data.Persistence.Configurations.RevisionAcademica.Revisiones;

public class EstadoAsignacionConfiguracion
    : IEntityTypeConfiguration<EstadoAsignacion>
{
    public void Configure(EntityTypeBuilder<EstadoAsignacion> builder)
    {
        builder.ToTable("EstadosAsignaciones");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasData(
            new EstadoAsignacion
            {
                Id = 1,
                Nombre = "Pendiente"
            },
            new EstadoAsignacion
            {
                Id = 2,
                Nombre = "Asignado"
            },
            new EstadoAsignacion
            {
                Id = 3,
                Nombre = "Pendiente-Cambio-Asignacion"
            }
        );
    }
}
