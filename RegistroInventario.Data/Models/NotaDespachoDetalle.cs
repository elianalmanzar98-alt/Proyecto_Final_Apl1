using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroInventario.Models;

public class NotaDespachoDetalle
{
    [Key]
    public int NotaDespachoDetalleId { get; set; }

    public int NotaDespachoId { get; set; }
    public NotaDespacho? NotaDespacho { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad a despachar debe ser mayor que 0.")]
    public int Cantidad { get; set; }

    [Range(0.01, 9999999, ErrorMessage = "El precio unitario debe ser mayor que 0.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioUnitario { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }
}
