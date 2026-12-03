using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroInventario.Models;

public class OrdenCompraDetalle
{
    [Key]
    public int OrdenCompraDetalleId { get; set; }

    public int OrdenCompraId { get; set; }
    public OrdenCompra? OrdenCompra { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    [StringLength(40)]
    public string? NumeroLote { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    public int Cantidad { get; set; }

    [Range(0.01, 9999999, ErrorMessage = "El costo unitario debe ser mayor que 0.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal CostoUnitario { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }
}
