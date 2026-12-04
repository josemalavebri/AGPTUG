using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Auth.Request;

public class AuthLoginRequestDto
{
    [Required]
    [StringLength(150)]
    public string Identificador { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;
}

