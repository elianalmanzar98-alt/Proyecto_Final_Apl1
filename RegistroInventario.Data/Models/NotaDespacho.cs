using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroInventario.Models;

public class NotaDespacho
{
    [Key]
    public int NotaDespachoId { get; set; }

    [Required(ErrorMessage = "El número de nota es obligatorio.")]
    [StringLength(30)]
    public string NumeroNota { get; set; } = string.Empty;

    public DateTime FechaEmision { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "La dirección de entrega es obligatoria.")]
    [StringLength(200)]
    public string DireccionEntrega { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de quien recibe es obligatorio.")]
    [StringLength(100)]
    public string RecibidoPor { get; set; } = string.Empty;

    [Required(ErrorMessage = "El encargado de despacho es obligatorio.")]
    [StringLength(100)]
    public string EncargadoDespacho { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Observaciones { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalDespacho { get; set; }

    public bool Eliminado { get; set; } = false;

    public List<NotaDespachoDetalle> Detalles { get; set; } = new();
}
