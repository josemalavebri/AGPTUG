
namespace AGPTUG.Data.Persistence.Entities.GestionInvestigacion;

public class AreaConocimiento
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public ICollection<PerfilDocenteAreaConocimiento> PerfilesDocentes { get; set; }
        = new List<PerfilDocenteAreaConocimiento>();
}
