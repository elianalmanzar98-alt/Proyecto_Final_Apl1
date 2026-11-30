using System.ComponentModel.DataAnnotations;

namespace RegistroInventario.Models;

public class UsuarioSistema
{
    [Key]
    public int UsuarioSistemaId { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(50)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Mínimo 4 caracteres.")]
    public string Clave { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Rol { get; set; } = "Almacenista";

    public DateTime FechaCreacion { get; set; } = DateTime.Today;

    public bool Activo { get; set; } = true;

    public bool Eliminado { get; set; } = false;
}