namespace AGPTUG.Models.Herramientas.PropuestasHistoricas;

public class PropuestaHistoricaDto
{
    public int Id { get; set; }
    public string Carrera { get; set; } = null!;
    public string? Numero { get; set; }
    public string? CodigoInventario { get; set; }
    public string? FechaIngresoBiblioteca { get; set; }
    public string? Ejemplares { get; set; }
    public string Titulo { get; set; } = null!;
    public string? Autores { get; set; }
    public string? Tutor { get; set; }
    public string? AnioPublicacion { get; set; }
    public string? Cd { get; set; }
    public string? EstadoRepositorio { get; set; }
    public string? Url { get; set; }
    public string? Estudiantes { get; set; }
    public string? Estado { get; set; }
}
