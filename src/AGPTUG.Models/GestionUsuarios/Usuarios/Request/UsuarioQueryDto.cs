using AGPTUG.Models.Common.Query;

namespace AGPTUG.Models.GestionUsuarios.Usuarios.Request;

public class UsuarioQueryDto
{
    public string? Buscar { get; set; }
    public bool? TienePerfilDocente { get; set; }
    public int? RolId { get; set; }
    public EOrderDirection OrdenFechaCreacion { get; set; } = EOrderDirection.Desc;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
