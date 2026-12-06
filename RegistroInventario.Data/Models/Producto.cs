using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroInventario.Models;

public class Producto
{
    [Key]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "El código del producto es obligatorio.")]
    [StringLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
    [StringLength(30)]
    public string UnidadMedida { get; set; } = "Unidad";

    [Range(0.01, 9999999, ErrorMessage = "El precio de compra debe ser mayor que 0.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioCompra { get; set; }

    [Range(0.01, 9999999, ErrorMessage = "El precio de venta debe ser mayor que 0.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioVenta { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock actual no puede ser negativo.")]
    public int StockActual { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
    public int StockMinimo { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public DateTime FechaIngreso { get; set; } = DateTime.Today;

    [StringLength(500)]
    public string? ImagenUrl { get; set; }

    public bool Activo { get; set; } = true;

    public bool Eliminado { get; set; } = false;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    public int ProveedorId { get; set; }
    public Proveedor? Proveedor { get; set; }

    public int? UbicacionAlmacenId { get; set; }
    public UbicacionAlmacen? UbicacionAlmacen { get; set; }
}
