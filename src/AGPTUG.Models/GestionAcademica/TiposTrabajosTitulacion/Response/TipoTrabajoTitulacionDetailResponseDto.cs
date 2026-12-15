namespace AGPTUG.Models.GestionAcademica.TiposTrabajosTitulacion.Response;

public class TipoTrabajoTitulacionDetailResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int TotalUsuarios { get; set; }
}
