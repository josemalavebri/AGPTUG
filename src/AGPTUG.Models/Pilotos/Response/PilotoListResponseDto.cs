public class PilotoListResponseDto
{
    public int Id { get; set; }

    public int VersionPropuestaId { get; set; }
    public string Titulo { get; set; } = string.Empty;

    public int CicloInicioId { get; set; }
    public string CicloInicio { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    // Estado administrativo
    public bool Activo { get; set; }

    // Vigencia calculada
    public string EstadoVigencia { get; set; } = string.Empty;

    public int TotalPropuestasRelacionadas { get; set; }
}