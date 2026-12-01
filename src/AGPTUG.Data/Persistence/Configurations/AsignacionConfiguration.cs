using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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
    }
}
