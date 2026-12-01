using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasData(
            new Rol
            {
                Id = 1,
                Nombre = "Revisor"
            },
            new Rol
            {
                Id = 2,
                Nombre = "Coordinador"
            },
            new Rol
            {
                Id = 3,
                Nombre = "Administrador"
            }
        );
    }
}
