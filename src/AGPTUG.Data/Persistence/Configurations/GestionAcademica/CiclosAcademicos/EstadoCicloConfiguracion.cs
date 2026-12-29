namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.CiclosAcademicos;

public class EstadoCicloConfiguracion
    : IEntityTypeConfiguration<EstadoCiclo>
{
    public void Configure(EntityTypeBuilder<EstadoCiclo> builder)
    {
        builder.ToTable("EstadosCiclo");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasData(
            new EstadoCiclo
            {
                Id = 1,
                Nombre = "Vigente"
            },
            new EstadoCiclo
            {
                Id = 2,
                Nombre = "Cerrado"
            },
            new EstadoCiclo
            {
                Id = 3,
                Nombre = "Planificado"
            }
        );
    }
}
