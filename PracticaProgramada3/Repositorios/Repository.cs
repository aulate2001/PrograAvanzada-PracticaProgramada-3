using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Data;
using PracticaProgramada3.Repositorios.Interfaces;

namespace PracticaProgramada3.Repositorios;

public class Repository<T>(ApplicationDbContext context) : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext Context = context;

    public virtual async Task<T?> ObtenerPorIdAsync(int id) => await Context.Set<T>().FindAsync(id);

    public virtual Task<List<T>> ObtenerTodosAsync() => Context.Set<T>().AsNoTracking().ToListAsync();

    public virtual async Task AgregarAsync(T entidad) => await Context.Set<T>().AddAsync(entidad);

    public virtual void Actualizar(T entidad) => Context.Set<T>().Update(entidad);

    public virtual void Eliminar(T entidad) => Context.Set<T>().Remove(entidad);

    public Task GuardarAsync() => Context.SaveChangesAsync();
}
