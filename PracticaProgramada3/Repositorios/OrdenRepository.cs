using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Data;
using PracticaProgramada3.Models;
using PracticaProgramada3.Repositorios.Interfaces;

namespace PracticaProgramada3.Repositorios;

public class OrdenRepository(ApplicationDbContext context) : Repository<Orden>(context), IOrdenRepository
{
    public Task<List<Orden>> ListarAsync(EstadoOrden? estado)
    {
        var consulta = Context.Ordenes
            .AsNoTracking()
            .Include(o => o.Cliente)
            .Include(o => o.TipoServicio)
            .AsQueryable();

        if (estado.HasValue)
            consulta = consulta.Where(o => o.Estado == estado.Value);

        return consulta.OrderByDescending(o => o.FechaIngreso).ToListAsync();
    }

    public Task<Orden?> ObtenerConDetalleAsync(int id) =>
        Context.Ordenes
            .Include(o => o.Cliente)
            .Include(o => o.TipoServicio)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Dictionary<EstadoOrden, int>> ContarPorEstadoAsync() =>
        await Context.Ordenes
            .GroupBy(o => o.Estado)
            .Select(g => new { Estado = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Estado, x => x.Total);
}
