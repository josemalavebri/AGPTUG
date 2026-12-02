namespace AGPTUG.Data.Persistence.Configurations;

public class PropuestaConfiguration : IEntityTypeConfiguration<Propuesta>
{
    public void Configure(EntityTypeBuilder<Propuesta> builder)
    {
        builder.ToTable("Propuestas");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Titulo)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(p => p.ObjetivoGeneral)
            .IsRequired();

        builder.Property(p => p.ObjetivosEspecificos)
            .IsRequired();

        builder.Property(p => p.Alcance)
            .IsRequired();

        builder.Property(p => p.Documento)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.Piloto)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(p => p.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(p => p.Estudiante1)
            .WithMany(e => e.PropuestasComoEstudiante1)
            .HasForeignKey(p => p.Estudiante1Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Estudiante2)
            .WithMany(e => e.PropuestasComoEstudiante2)
            .HasForeignKey(p => p.Estudiante2Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.FechaRegistro)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
    }
}