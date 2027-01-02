
namespace AGPTUG.Data.Persistence.Entities.GestionInvestigacion;

public class AreaConocimiento
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public ICollection<PerfilDocenteAreaConocimiento> PerfilesDocentes { get; set; }
        = new List<PerfilDocenteAreaConocimiento>();
}
