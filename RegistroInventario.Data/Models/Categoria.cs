using System.ComponentModel.DataAnnotations;

namespace RegistroInventario.Models;

public class Categoria
{
    [Key]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Descripcion { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Today;

    public bool Activa { get; set; } = true;

    public bool Eliminado { get; set; } = false;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}