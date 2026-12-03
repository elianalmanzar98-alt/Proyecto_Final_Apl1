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