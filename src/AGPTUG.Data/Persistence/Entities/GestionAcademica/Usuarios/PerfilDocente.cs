namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;

public class PerfilDocente
{
    public int Id { get; set; }

    public int PersonaId { get; set; }

    public int TipoTrabajoTitulacionId { get; set; }

    public string TituloTercerNivel { get; set; } = null!;

    public string TituloCuartoNivel { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public Persona Persona { get; set; } = null!;

    public TipoTrabajoTitulacion TipoTrabajoTitulacion { get; set; } = null!;

    public ICollection<PerfilDocenteAreaConocimiento> AreasConocimiento { get; set; }
        = new List<PerfilDocenteAreaConocimiento>();
}