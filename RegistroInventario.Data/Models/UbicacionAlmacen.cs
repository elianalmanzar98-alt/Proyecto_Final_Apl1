using System.ComponentModel.DataAnnotations;

namespace RegistroInventario.Models;

public class UbicacionAlmacen
{
    [Key]
    public int UbicacionAlmacenId { get; set; }

    [Required(ErrorMessage = "El código de ubicación es obligatorio.")]
    [StringLength(25)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El pasillo o zona es obligatorio.")]
    [StringLength(80)]
    public string Zona { get; set; } = string.Empty;

    [Range(1, 100000, ErrorMessage = "La capacidad máxima debe ser mayor que 0.")]
    public int CapacidadMaxima { get; set; } = 100;

    public DateTime FechaCreacion { get; set; } = DateTime.Today;

    public bool Ocupada { get; set; } = false;

    public bool Eliminado { get; set; } = false;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
