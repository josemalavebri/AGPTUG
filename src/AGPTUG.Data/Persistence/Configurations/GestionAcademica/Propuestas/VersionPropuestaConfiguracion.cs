
namespace AGPTUG.Data.Persistence.Configurations.GestionAcademica.Propuestas;

public class VersionPropuestaConfiguracion
    : IEntityTypeConfiguration<VersionPropuesta>
{
    public void Configure(EntityTypeBuilder<VersionPropuesta> builder)
    {
        builder.ToTable("VersionesPropuestas", table =>
        {
            table.HasCheckConstraint(
                "CK_VersionesPropuestas_VersionAnterior",
                "([NumeroVersion] = 1 AND [VersionAnteriorId] IS NULL) OR " +
                "([NumeroVersion] = 2 AND [VersionAnteriorId] IS NOT NULL)");

            table.HasCheckConstraint(
                "CK_VersionesPropuestas_DocenteAuspiciante",
                "[TieneDocenteAuspiciante] = 0 OR " +
                "LEN(LTRIM(RTRIM([DocenteAuspicia]))) > 0");

            table.HasCheckConstraint(
                "CK_VersionesPropuestas_NombreFci",
                "[EsProyectoFci] = 0 OR " +
                "([NombreFci] IS NOT NULL AND " +
                "LEN(LTRIM(RTRIM([NombreFci]))) > 0)");
        });

        builder.HasKey(e => e.Id);

        builder.HasIndex(e => e.VersionAnteriorId)
            .IsUnique()
            .HasFilter("[VersionAnteriorId] IS NOT NULL");

        builder.Property(e => e.PropuestaId)
            .IsRequired();

        builder.Property(e => e.NumeroVersion)
            .IsRequired();

        builder.Property(e => e.VersionAnteriorId)
            .IsRequired(false);

        builder.Property(e => e.SublineaInvestigacionId)
            .IsRequired();

        builder.Property(e => e.DocenteAuspicia)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.TieneDocenteAuspiciante)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.EsProyectoFci)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.NombreFci)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(e => e.Titulo)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(e => e.ObjetivoGeneral)
            .IsRequired();

        builder.Property(e => e.ObjetivosEspecificos)
            .IsRequired();

        builder.Property(e => e.Alcance)
            .IsRequired();

        builder.Property(e => e.Documento)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(e => e.FechaCreacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(e => e.EsActual)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.Activo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasIndex(e => new
        {
            e.PropuestaId,
            e.NumeroVersion
        }).IsUnique();

        builder.HasIndex(e => e.PropuestaId)
            .IsUnique()
            .HasFilter("[EsActual] = 1");

        builder.HasIndex(e => e.SublineaInvestigacionId);

        builder.HasOne(e => e.Propuesta)
            .WithMany(e => e.Versiones)
            .HasForeignKey(e => e.PropuestaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.VersionAnterior)
            .WithMany(e => e.VersionesPosteriores)
            .HasForeignKey(e => e.VersionAnteriorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.SublineaInvestigacion)
            .WithMany(e => e.VersionesPropuesta)
            .HasForeignKey(e => e.SublineaInvestigacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
