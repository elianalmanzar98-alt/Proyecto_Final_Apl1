namespace RegistroInventario.Shared.Contracts;

public sealed record RentabilidadProductoDto(
    int ProductoId,
    string Codigo,
    string Nombre,
    string Categoria,
    decimal Costo,
    decimal PrecioVenta,
    decimal MargenPorcentual,
    long UnidadesSalidas,
    decimal TotalVendido,
    decimal Ganancia);
