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

        builder.HasMany(u => u.Roles)
            .WithOne(ur => ur.Usuario)
            .HasForeignKey(ur => ur.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new Usuario
            {
                Id = 1,
                Nombres = "Carlos Alberto",
                Apellidos = "Mendoza Vera",
                Cedula = "0901234567",
                Correo = "carlos.mendoza@example.com",
                Telefono = "0991234567",
                ContrasenaHash = "HASH_DE_PRUEBA_NO_UTILIZAR",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 10, 10, 0, 0, DateTimeKind.Utc)
            },
            new Usuario
            {
                Id = 2,
                Nombres = "María Fernanda",
                Apellidos = "Torres Ruiz",
                Cedula = "0912345678",
                Correo = "maria.torres@example.com",
                Telefono = "0982345678",
                ContrasenaHash = "HASH_DE_PRUEBA_NO_UTILIZAR",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 11, 10, 0, 0, DateTimeKind.Utc)
            },
            new Usuario
            {
                Id = 3,
                Nombres = "Andrés Felipe",
                Apellidos = "Castro López",
                Cedula = "0923456789",
                Correo = "andres.castro@example.com",
                Telefono = "0973456789",
                ContrasenaHash = "HASH_DE_PRUEBA_NO_UTILIZAR",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 12, 10, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
