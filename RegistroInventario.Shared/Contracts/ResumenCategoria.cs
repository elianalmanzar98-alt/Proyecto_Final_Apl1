namespace RegistroInventario.Shared.Contracts;

public sealed record ResumenCategoria(
    string Categoria,
    int Cantidad,
    long UnidadesEnStock = 0,
    decimal ValorInventario = 0,
    decimal Participacion = 0);
