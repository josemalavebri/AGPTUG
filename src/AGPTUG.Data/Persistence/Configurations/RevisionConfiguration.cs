using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations;

public class RevisionConfiguration : IEntityTypeConfiguration<Revision>
{
    public void Configure(EntityTypeBuilder<Revision> builder)
    {
        builder.ToTable("Revisiones", table =>
        {
            table.HasCheckConstraint(
                "CK_Revisiones_Estado",
                "[Estado] IN ('Pendiente', 'En proceso', 'Con observaciones', 'Aprobada', 'Rechazada')"
            );
        });

        builder.HasKey(r => r.AsignacionId);

        builder.Property(r => r.Estado)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("Pendiente");

        builder.Property(r => r.Observacion);

        builder.HasOne(r => r.Asignacion)
            .WithOne(a => a.Revision)
            .HasForeignKey<Revision>(r => r.AsignacionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
