
namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Estudiantes;

public class EstudianteConfiguracion
    : IEntityTypeConfiguration<Estudiante>
{
    public void Configure(EntityTypeBuilder<Estudiante> builder)
    {
        builder.ToTable("Estudiantes");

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
            .IsRequired(false);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.Cedula)
            .IsUnique();

        builder.HasOne(e => e.TipoTrabajoTitulacion)
            .WithMany(e => e.Estudiantes)
            .HasForeignKey(e => e.TipoTrabajoTitulacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Carrera)
            .WithMany(e => e.Estudiantes)
            .HasForeignKey(e => e.CarreraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Participaciones)
            .WithOne(e => e.Estudiante)
            .HasForeignKey(e => e.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
