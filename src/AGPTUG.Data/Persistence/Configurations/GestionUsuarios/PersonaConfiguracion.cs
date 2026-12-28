namespace AGPTUG.Data.Persistence.Configurations.GestionUsuarios;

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

        builder.Property(e => e.CorreoInstitucional)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(e => e.Telefono)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(e => e.CarreraId)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Cedula)
            .IsUnique();

        builder.HasIndex(e => e.CorreoPersonal)
            .IsUnique();

        builder.HasIndex(e => e.CorreoInstitucional)
            .IsUnique()
            .HasFilter("[CorreoInstitucional] IS NOT NULL");

        builder.HasOne(e => e.Carrera)
            .WithMany(e => e.Personas)
            .HasForeignKey(e => e.CarreraId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
