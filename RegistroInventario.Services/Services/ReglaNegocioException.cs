namespace RegistroInventario.Services;

public sealed class ReglaNegocioException(string mensaje) : Exception(mensaje);
