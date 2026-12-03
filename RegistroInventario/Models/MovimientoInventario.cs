using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroInventario.Models;

public class MovimientoInventario
{
    [Key]
    public int MovimientoInventarioId { get; set; }

    public DateTime FechaMovimiento { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El tipo de movimiento es obligatorio.")]
    [StringLength(30)]
    public string TipoMovimiento { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento de referencia es obligatorio.")]
    [StringLength(40)]
    public string DocumentoReferencia { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    public int Cantidad { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock anterior no puede ser negativo.")]
    public int StockAnterior { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock posterior no puede ser negativo.")]
    public int StockPosterior { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MontoTotal { get; set; }

    [Required(ErrorMessage = "El responsable es obligatorio.")]
    [StringLength(100)]
    public string Responsable { get; set; } = string.Empty;

    public bool Eliminado { get; set; } = false;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
}