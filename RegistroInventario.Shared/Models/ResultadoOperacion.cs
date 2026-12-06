namespace RegistroInventario.Shared.Models;

public class ResultadoOperacion
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;

    public static ResultadoOperacion Ok(string mensaje = "Operación realizada con éxito.")
        => new() { Exito = true, Mensaje = mensaje };

    public static ResultadoOperacion Error(string modulo, string campo, string detalle)
        => new() { Exito = false, Mensaje = $"Error de validación en el apartado de {modulo}: El campo '{campo}' {detalle}." };
}