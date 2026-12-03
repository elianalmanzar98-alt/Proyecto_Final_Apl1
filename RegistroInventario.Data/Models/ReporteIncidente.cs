using System.ComponentModel.DataAnnotations;

namespace RegistroInventario.Models;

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
