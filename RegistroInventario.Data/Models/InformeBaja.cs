using System.ComponentModel.DataAnnotations;

namespace RegistroInventario.Models;

public class InformeBaja
{
    [Key]
    public int InformeBajaId { get; set; }

    [Required(ErrorMessage = "El código de informe es obligatorio.")]
    [StringLength(30)]
    public string NumeroInforme { get; set; } = string.Empty;

    public DateTime FechaBaja { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El motivo de baja es obligatorio.")]
    [StringLength(80)]
    public string Motivo { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad afectada debe ser al menos 1.")]
    public int CantidadAfectada { get; set; }

    [StringLength(250)]
    public string? Observaciones { get; set; }

    [Required(ErrorMessage = "Indique el responsable del informe.")]
    [StringLength(100)]
    public string Responsable { get; set; } = string.Empty;

    public bool Eliminado { get; set; } = false;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione el producto afectado.")]
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
}
