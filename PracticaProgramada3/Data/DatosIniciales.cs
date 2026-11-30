using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Data;

public static class DatosIniciales
{
    // datos de ejemplo del enunciado, solo si no hay clientes
    public static async Task InicializarAsync(IServiceProvider servicios)
    {
        using var scope = servicios.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatosIniciales");

        try
        {
            // sin bd o con migraciones pendientes no se hace nada
            if (!await db.Database.CanConnectAsync() || (await db.Database.GetPendingMigrationsAsync()).Any())
                return;

            if (await db.Clientes.AnyAsync())
                return;

            var carlos = new Cliente { Cedula = "101110111", Nombre = "Carlos Mora", Correo = "carlos.mora@correo.com", Telefono = "88881111" };
            var ana = new Cliente { Cedula = "202220222", Nombre = "Ana Vargas", Correo = "ana.vargas@correo.com", Telefono = "88882222" };
            var luis = new Cliente { Cedula = "303330333", Nombre = "Luis Castro", Correo = "luis.castro@correo.com", Telefono = "88883333" };
            var maria = new Cliente { Cedula = "404440444", Nombre = "María Solís", Correo = "maria.solis@correo.com", Telefono = "88884444" };
            db.Clientes.AddRange(carlos, ana, luis, maria);

            var ahora = DateTime.UtcNow;
            db.Ordenes.AddRange(
                new Orden { Cliente = carlos, TipoServicioId = 2, Equipo = "Laptop HP", Descripcion = "No enciende", CostoEstimado = 25000m, Estado = EstadoOrden.Pendiente, FechaIngreso = ahora.AddDays(-1) },
                new Orden { Cliente = ana, TipoServicioId = 5, Equipo = "iPhone 13", Descripcion = "Pantalla quebrada", CostoEstimado = 45000m, Estado = EstadoOrden.EnReparacion, FechaIngreso = ahora.AddDays(-3) },
                new Orden { Cliente = luis, TipoServicioId = 4, Equipo = "PC Gamer", Descripcion = "Limpieza y pasta térmica", CostoEstimado = 15000m, Estado = EstadoOrden.Reparado, FechaIngreso = ahora.AddDays(-5) },
                new Orden { Cliente = maria, TipoServicioId = 3, Equipo = "MacBook Air", Descripcion = "Sistema lento", CostoEstimado = 35000m, Estado = EstadoOrden.Entregado, FechaIngreso = ahora.AddDays(-8), FechaEntrega = ahora.AddDays(-2) });

            await db.SaveChangesAsync();
        }
        catch (Exception error)
        {
            // el arranque no debe caerse por los datos de ejemplo
            logger.LogError(error, "no se pudieron cargar los datos iniciales");
        }
    }
}
