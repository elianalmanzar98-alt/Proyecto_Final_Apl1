using System.ComponentModel.DataAnnotations;

namespace RegistroInventario.Models;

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
