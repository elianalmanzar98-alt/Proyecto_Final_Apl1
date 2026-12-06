namespace RegistroInventario.Shared.Contracts;

public sealed record ResumenFinancieroDto(
    decimal ValorInventarioActual,
    decimal TotalDespachado,
    decimal CostoDespachado,
    decimal PerdidasPorBajas,
    decimal GananciaBruta,
    decimal GananciaNeta,
    IReadOnlyList<RentabilidadProductoDto> RentabilidadProductos,
    IReadOnlyList<RentabilidadCategoriaDto> RentabilidadCategorias);

public sealed record RentabilidadCategoriaDto(
    string Categoria,
    decimal Ingresos,
    decimal Costos,
    decimal Ganancia,
    decimal MargenPorcentual);
