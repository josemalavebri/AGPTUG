namespace AGPTUG.Models.PropuestaHistorica.Response;

public class PropuestaHistoricaDto
{
    public int Id { get; set; }
    public string Carrera { get; set; } = null!;
    public int? Numero { get; set; }
    public string? CodigoInventario { get; set; }
    public DateTime? FechaIngresoBiblioteca { get; set; }
    public string? Ejemplares { get; set; }
    public string Titulo { get; set; } = null!;
    public string? Autores { get; set; }
    public string? Tutor { get; set; }
    public int? AnioPublicacion { get; set; }
    public bool? Cd { get; set; }
    public string? EstadoRepositorio { get; set; }
    public string? Url { get; set; }
    public string? Estudiantes { get; set; }
    public string? Estado { get; set; }
}
