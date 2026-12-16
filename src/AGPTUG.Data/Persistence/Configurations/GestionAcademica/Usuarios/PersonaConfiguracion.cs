namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Usuarios;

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

        builder.Property(e => e.Correo)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Telefono)
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Cedula)
            .IsUnique();

        builder.HasIndex(e => e.Correo)
            .IsUnique();

        builder.HasOne(e => e.Carrera)
            .WithMany(e => e.Personas)
            .HasForeignKey(e => e.CarreraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.TipoTrabajoTitulacion)
            .WithMany(e => e.Personas)
            .HasForeignKey(e => e.TipoTrabajoTitulacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
