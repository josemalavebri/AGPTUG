
namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;

public class AreaConocimiento
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public ICollection<PerfilDocenteAreaConocimiento> PerfilesDocentes { get; set; }
        = new List<PerfilDocenteAreaConocimiento>();
}
