
namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;

public class PerfilDocenteAreaConocimiento
{
    public int PerfilDocenteId { get; set; }

    public int AreaConocimientoId { get; set; }

    public PerfilDocente PerfilDocente { get; set; } = null!;

    public AreaConocimiento AreaConocimiento { get; set; } = null!;
}
