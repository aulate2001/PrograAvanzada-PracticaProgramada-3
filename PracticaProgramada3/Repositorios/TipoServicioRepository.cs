using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Data;
using PracticaProgramada3.Models;
using PracticaProgramada3.Repositorios.Interfaces;

namespace PracticaProgramada3.Repositorios;

public class TipoServicioRepository(ApplicationDbContext context) : Repository<TipoServicio>(context), ITipoServicioRepository
{
    public override Task<List<TipoServicio>> ObtenerTodosAsync() =>
        Context.TiposServicio.AsNoTracking().OrderBy(t => t.Nombre).ToListAsync();

    public Task<bool> ExisteAsync(int id) => Context.TiposServicio.AnyAsync(t => t.Id == id);
}
