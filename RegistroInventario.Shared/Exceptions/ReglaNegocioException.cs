namespace RegistroInventario.Shared.Exceptions;

public sealed class ReglaNegocioException(string mensaje) : Exception(mensaje);
