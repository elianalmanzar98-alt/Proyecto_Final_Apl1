namespace RegistroInventario.Identity;

public static class RolesSistema
{
    public const string Administrador = "Administrador";
    public const string Almacenista = "Almacenista";
    public const string Contabilidad = "Contabilidad";

    public static readonly string[] Todos = [Administrador, Almacenista, Contabilidad];
}
