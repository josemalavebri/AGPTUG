
namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Estudiantes;

public class EstudianteConfiguracion
    : IEntityTypeConfiguration<Estudiante>
{
    public void Configure(EntityTypeBuilder<Estudiante> builder)
    {
        builder.ToTable("Estudiantes");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PersonaId).IsRequired();
        builder.HasIndex(e => e.PersonaId).IsUnique();
        builder.HasOne(e => e.Persona)
            .WithOne(e => e.Estudiante)
            .HasForeignKey<Estudiante>(e => e.PersonaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasMany(e => e.Participaciones)
            .WithOne(e => e.Estudiante)
            .HasForeignKey(e => e.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
