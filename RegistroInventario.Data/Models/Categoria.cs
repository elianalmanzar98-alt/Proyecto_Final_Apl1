using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

public class Proveedor
{
    [Key]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "La razón social o nombre del proveedor es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(25)]
    public string? Rnc { get; set; }

    [Phone(ErrorMessage = "Ingrese un teléfono válido.")]
    [StringLength(25)]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [StringLength(120)]
    public string? Correo { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Today;

    public bool Activo { get; set; } = true;

    public bool Eliminado { get; set; } = false;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<OrdenCompra> OrdenesCompra { get; set; } = new List<OrdenCompra>();
}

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

    [StringLength(300)]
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

public class ReporteIncidente
{
    [Key]
    public int ReporteIncidenteId { get; set; }

    [Required(ErrorMessage = "El número de guía es obligatorio.")]
    [StringLength(40)]
    public string NumeroGuia { get; set; } = string.Empty;

    public DateTime FechaIncidente { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad involucrada debe ser mayor que 0.")]
    public int CantidadProducto { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad faltante o dañada no puede ser negativa.")]
    public int CantidadFaltante { get; set; }

    [Required(ErrorMessage = "La descripción del problema es obligatoria.")]
    [StringLength(500)]
    public string DescripcionProblema { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indique quién registra el reporte.")]
    [StringLength(100)]
    public string CreadoPor { get; set; } = string.Empty;

    [StringLength(300)]
    public string? EvidenciaImagenUrl { get; set; }

    public bool Eliminado { get; set; } = false;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
}