namespace AGPTUG.Data.Persistence.Configurations;

public class AsignacionConfiguration : IEntityTypeConfiguration<Asignacion>
{
    public void Configure(EntityTypeBuilder<Asignacion> builder)
    {
        builder.ToTable("Asignaciones");

        builder.HasKey(a => a.Id);

        builder.HasIndex(a => a.PropuestaId)
            .IsUnique();

        builder.HasOne(a => a.Propuesta)
            .WithOne(p => p.Asignacion)
            .HasForeignKey<Asignacion>(a => a.PropuestaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Usuario)
            .WithMany(u => u.Asignaciones)
            .HasForeignKey(a => a.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.EstadoAsignacion)
            .WithMany()
            .HasForeignKey(a => a.EstadoAsignacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Revision)
            .WithOne(r => r.Asignacion)
            .HasForeignKey<Revision>(r => r.AsignacionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}