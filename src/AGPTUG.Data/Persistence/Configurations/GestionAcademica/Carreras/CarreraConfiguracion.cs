namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Carreras;

public class CarreraConfiguracion : IEntityTypeConfiguration<Carrera>
{
    public void Configure(EntityTypeBuilder<Carrera> builder)
    {
        builder.ToTable("Carreras");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Nombre)
            .IsUnique();

        builder.HasData(
            new Carrera
            {
                Id = 1,
                Nombre = "Sistemas",
                Activo = true
            },
            new Carrera
            {
                Id = 2,
                Nombre = "Software",
                Activo = true
            }
            );
    }
}



