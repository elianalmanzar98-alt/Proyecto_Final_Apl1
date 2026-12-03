using Microsoft.AspNetCore.Identity;

namespace RegistroInventario.Identity;

public static class IdentityInicializador
{
    public static async Task InicializarAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var rol in RolesSistema.Todos)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        await CrearUsuarioSiNoExisteAsync(userManager, "elian@inventario.do", "Admin123*", RolesSistema.Administrador);
        await CrearUsuarioSiNoExisteAsync(userManager, "josmery@inventario.do", "Almacen123*", RolesSistema.Almacenista);
        await CrearUsuarioSiNoExisteAsync(userManager, "contabilidad@inventario.do", "Conta123*", RolesSistema.Contabilidad);
    }

    private static async Task CrearUsuarioSiNoExisteAsync(UserManager<IdentityUser> userManager, string email, string password, string rol)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var res = await userManager.CreateAsync(user, password);
            if (res.Succeeded)
                await userManager.AddToRoleAsync(user, rol);
        }
    }
}