using AGPTUG.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGPTUG.Data.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nombres)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Apellidos)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Cedula)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(u => u.Correo)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Telefono)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(u => u.ContrasenaHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.FechaCreacion)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(u => u.Cedula)
            .IsUnique();

        builder.HasIndex(u => u.Correo)
            .IsUnique();

        builder.HasOne(u => u.Linea)
            .WithMany(l => l.Usuarios)
            .HasForeignKey(u => u.LineaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Usuario
            {
                Id = 1,
                Nombres = "Carlos Alberto",
                Apellidos = "Mendoza Vera",
                Cedula = "0901234567",
                Correo = "carlos.mendoza@example.com",
                Telefono = "0991234567",
                ContrasenaHash = "AQAAAAIAAYagAAAAEIar9NM2Slog3UcfM1PqQk4J8oKADYi0sztIeq4sIXSCa9r/8mHXHAJLb9m6cmlGPA==",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 10, 10, 0, 0, DateTimeKind.Utc),
                LineaId = 1
            },
            new Usuario
            {
                Id = 2,
                Nombres = "María Fernanda",
                Apellidos = "Torres Ruiz",
                Cedula = "0912345678",
                Correo = "maria.torres@example.com",
                Telefono = "0982345678",
                ContrasenaHash = "AQAAAAIAAYagAAAAEO0XAUvsiVhzc8ru8wSbQ1QHRhex9wHvwToLYlk4emO+uADjpdaXOgd7wl3POMOhlA==",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 11, 10, 0, 0, DateTimeKind.Utc),
                LineaId = 1

            },
            new Usuario
            {
                Id = 3,
                Nombres = "Andrés Felipe",
                Apellidos = "Castro López",
                Cedula = "0923456789",
                Correo = "andres.castro@example.com",
                Telefono = "0973456789",
                ContrasenaHash = "AQAAAAIAAYagAAAAEK36ETluH2mk2ZUfMtZu1LFrcea8HnjelzXQZgm2SkdmO1TxRvJPd1XEtcopLv4hvA==",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 12, 10, 0, 0, DateTimeKind.Utc),
                LineaId = 1

            }
        );
    }


}
