
namespace AGPTUG.Data.Persistence.Entities.GestionUsuarios;

public class PerfilDocenteAreaConocimiento
{
    public int PerfilDocenteId { get; set; }

    public int AreaConocimientoId { get; set; }

    public bool Activo { get; set; } = true;

    public PerfilDocente PerfilDocente { get; set; } = null!;

    public AreaConocimiento AreaConocimiento { get; set; } = null!;
}
