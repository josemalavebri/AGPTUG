namespace AGPTUG.Data.Persistence.Configurations;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("UsuariosRoles");

        builder.HasKey(ur => new
        {
            ur.UsuarioId,
            ur.RolId
        });

        builder.Property(ur => ur.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(ur => ur.FechaAsignacion)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(ur => ur.Usuario)
            .WithMany(u => u.Roles)
            .HasForeignKey(ur => ur.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ur => ur.Rol)
            .WithMany(r => r.Usuarios)
            .HasForeignKey(ur => ur.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new UsuarioRol
            {
                UsuarioId = 1,
                RolId = 3,
                Activo = true,
                FechaAsignacion = new DateTime(2026, 1, 10, 10, 0, 0, DateTimeKind.Utc)
            },
            new UsuarioRol
            {
                UsuarioId = 2,
                RolId = 1,
                Activo = true,
                FechaAsignacion = new DateTime(2026, 1, 11, 10, 0, 0, DateTimeKind.Utc)
            },
            new UsuarioRol
            {
                UsuarioId = 3,
                RolId = 2,
                Activo = true,
                FechaAsignacion = new DateTime(2026, 1, 12, 10, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}