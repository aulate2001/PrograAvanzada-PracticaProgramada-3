using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Data;

public static class InicializadorRoles
{
    // usuarios de prueba, no hay registro desde cero
    private const string CorreoAdmin = "admin@techrepair.cr";
    private const string ClaveAdmin = "Admin123!";
    private const string CorreoTecnico = "tecnico@techrepair.cr";
    private const string ClaveTecnico = "Tecnico123!";

    public static async Task InicializarAsync(IServiceProvider servicios)
    {
        using var scope = servicios.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Roles");

        try
        {
            // sin bd o con migraciones pendientes no se hace nada
            if (!await db.Database.CanConnectAsync() || (await db.Database.GetPendingMigrationsAsync()).Any())
                return;

            foreach (var nombre in new[] { Roles.Admin, Roles.Tecnico })
                if (!await roles.RoleExistsAsync(nombre))
                    await roles.CreateAsync(new IdentityRole(nombre));

            await CrearUsuarioAsync(usuarios, CorreoAdmin, ClaveAdmin, Roles.Admin);
            await CrearUsuarioAsync(usuarios, CorreoTecnico, ClaveTecnico, Roles.Tecnico);
        }
        catch (Exception error)
        {
            logger.LogError(error, "no se pudieron crear los roles y usuarios");
        }
    }

    private static async Task CrearUsuarioAsync(UserManager<IdentityUser> usuarios, string correo, string clave, string rol)
    {
        var usuario = await usuarios.FindByEmailAsync(correo);
        if (usuario is null)
        {
            usuario = new IdentityUser { UserName = correo, Email = correo, EmailConfirmed = true };
            var resultado = await usuarios.CreateAsync(usuario, clave);
            if (!resultado.Succeeded)
                throw new InvalidOperationException(string.Join(" ", resultado.Errors.Select(e => e.Description)));
        }

        if (!await usuarios.IsInRoleAsync(usuario, rol))
            await usuarios.AddToRoleAsync(usuario, rol);
    }
}
