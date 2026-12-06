
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using System.Linq.Expressions;

namespace RegistroInventario.Services;

public class UsuarioSistemaService(IDbContextFactory<AppDbContext> dbFactory)
    : IServiceResult<UsuarioSistema, int>
{
    public async Task<List<UsuarioSistema>> ConsultarAsync(
        string? filtro = null,
        string? rol = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        bool? soloActivos = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.UsuariosSistema.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(u => u.NombreCompleto.ToLower().Contains(texto) ||
                                     u.NombreUsuario.ToLower().Contains(texto));
        }

        if (!string.IsNullOrWhiteSpace(rol) && rol != "Todos")
            query = query.Where(u => u.Rol == rol);

        if (soloActivos.HasValue)
            query = query.Where(u => u.Activo == soloActivos.Value);

        if (fechaDesde.HasValue)
            query = query.Where(u => u.FechaCreacion.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(u => u.FechaCreacion.Date <= fechaHasta.Value.Date);

        return await query.OrderBy(u => u.NombreCompleto).ToListAsync();
    }

    public async Task<UsuarioSistema?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.UsuariosSistema.AsNoTracking().FirstOrDefaultAsync(u => u.UsuarioSistemaId == id);
    }

    public async Task<UsuarioSistema?> AutenticarAsync(string nombreUsuario, string clave)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave))
            return null;

        await using var context = await dbFactory.CreateDbContextAsync();

        var usuarioLimpio = nombreUsuario.Trim().ToLower();
        return await context.UsuariosSistema
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Activo &&
                                     u.NombreUsuario.ToLower() == usuarioLimpio &&
                                     u.Clave == clave);
    }

    public async Task<(bool Exito, string Mensaje)> RegistrarAsync(UsuarioSistema usuario)
    {
        usuario.UsuarioSistemaId = 0;
        usuario.Rol = string.IsNullOrWhiteSpace(usuario.Rol) ? "Almacenista" : usuario.Rol;
        usuario.Activo = true;
        return await GuardarAsync(usuario);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(UsuarioSistema usuario)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(usuario.NombreCompleto))
            return (false, "Usuario - Nombre completo: El nombre completo es obligatorio.");

        if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
            return (false, "Usuario - Nombre de usuario: El nombre de usuario es obligatorio.");

        if (string.IsNullOrWhiteSpace(usuario.Clave) || usuario.Clave.Length < 4)
            return (false, "Usuario - Contraseña: La contraseña debe tener al menos 4 caracteres.");

        if (string.IsNullOrWhiteSpace(usuario.Rol))
            return (false, "Usuario - Rol: El rol es obligatorio.");

        var nombreUsuarioLimpio = usuario.NombreUsuario.Trim().ToLower();
        var duplicado = await context.UsuariosSistema
            .AnyAsync(u => u.UsuarioSistemaId != usuario.UsuarioSistemaId &&
                           u.NombreUsuario.ToLower() == nombreUsuarioLimpio);
        if (duplicado)
            return (false, "Usuario - Nombre de usuario: Ese nombre de usuario ya está en uso.");

        usuario.NombreCompleto = usuario.NombreCompleto.Trim();
        usuario.NombreUsuario = nombreUsuarioLimpio;
        usuario.Rol = usuario.Rol.Trim();

        if (usuario.UsuarioSistemaId == 0)
        {
            context.UsuariosSistema.Add(usuario);
            await context.SaveChangesAsync();
            return (true, "Usuario registrado correctamente.");
        }

        var existente = await context.UsuariosSistema.FindAsync(usuario.UsuarioSistemaId);
        if (existente is null)
            return (false, "Usuario: No se encontró el registro a modificar.");

        existente.NombreCompleto = usuario.NombreCompleto;
        existente.NombreUsuario = usuario.NombreUsuario;
        existente.Clave = usuario.Clave;
        existente.Rol = usuario.Rol;
        existente.FechaCreacion = usuario.FechaCreacion;
        existente.Activo = usuario.Activo;

        await context.SaveChangesAsync();
        return (true, "Usuario modificado correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var usuario = await context.UsuariosSistema.FindAsync(id);
        if (usuario is null)
            return (false, "Usuario: No se encontró el registro a eliminar.");

        context.UsuariosSistema.Remove(usuario);
        await context.SaveChangesAsync();
        return (true, "Usuario eliminado correctamente.");
    }

    public async Task<Result> Guardar(UsuarioSistema usuario)
    {
        var resultado = await GuardarAsync(usuario);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("UsuarioSistema.Guardar", resultado.Mensaje));
    }

    public async Task<Result<UsuarioSistema?>> Buscar(int id)
    {
        return await BuscarPorIdAsync(id);
    }

    public async Task<Result<List<UsuarioSistema>>> GetList(
        Expression<Func<UsuarioSistema, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.UsuariosSistema
            .AsNoTracking()
            .Where(criterio)
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("UsuarioSistema.Eliminar", resultado.Mensaje));
    }
}
