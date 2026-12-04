using AGPTUG.Data.Persistence.Entities.Personas;

namespace AGPTUG.Data.Persistence.Entities.Usuarios;

public class TipoTrabajoTitulacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public ICollection<Persona> Personas { get; set; }
        = new List<Persona>();
}