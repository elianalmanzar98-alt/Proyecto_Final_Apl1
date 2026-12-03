using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroInventario.Models;

public class OrdenCompra
{
    [Key]
    public int OrdenCompraId { get; set; }

    [Required(ErrorMessage = "El número de orden es obligatorio.")]
    [StringLength(30)]
    public string NumeroOrden { get; set; } = string.Empty;

    public DateTime FechaOrden { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(30)]
    public string Estado { get; set; } = "Pendiente";

    [Required(ErrorMessage = "Indique el responsable.")]
    [StringLength(100)]
    public string Responsable { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalOrden { get; set; }

    public bool Eliminado { get; set; } = false;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    public int ProveedorId { get; set; }
    public Proveedor? Proveedor { get; set; }

    public List<OrdenCompraDetalle> Detalles { get; set; } = new();
}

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