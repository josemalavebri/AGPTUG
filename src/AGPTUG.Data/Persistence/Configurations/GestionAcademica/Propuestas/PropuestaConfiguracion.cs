namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Propuestas;

public class PropuestaConfiguracion
    : IEntityTypeConfiguration<Propuesta>
{
    public void Configure(EntityTypeBuilder<Propuesta> builder)
    {
        builder.ToTable("Propuestas");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.CicloAcademicoId)
            .IsRequired();

        builder.Property(e => e.EsPiloto)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.PropuestaPilotoAntecedenteId)
            .IsRequired(false);

        builder.Property(e => e.FechaRegistro)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => e.CicloAcademicoId);

        builder.HasIndex(e => e.PropuestaPilotoAntecedenteId);

        builder.HasOne(e => e.CicloAcademico)
            .WithMany(e => e.Propuestas)
            .HasForeignKey(e => e.CicloAcademicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.PilotoAntecedente)
            .WithMany(e => e.PropuestasDerivadas)
            .HasForeignKey(e => e.PropuestaPilotoAntecedenteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Asignaciones)
            .WithOne(e => e.Propuesta)
            .HasForeignKey(e => e.PropuestaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
