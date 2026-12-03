using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroInventario.Models;

public class TareaCaducidad
{
    [Key]
    public int TareaCaducidadId { get; set; }

    [Required(ErrorMessage = "El título de la tarea es obligatorio.")]
    [StringLength(120)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public DateTime FechaProgramada { get; set; } = DateTime.Today;

    [Required]
    [StringLength(30)]
    public string Prioridad { get; set; } = "Pendiente";

    public bool Completada { get; set; } = false;

    public int? ProductoId { get; set; }
    [ForeignKey(nameof(ProductoId))]
    public Producto? Producto { get; set; }

    public bool Eliminado { get; set; } = false;
}