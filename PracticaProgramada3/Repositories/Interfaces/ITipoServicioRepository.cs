using PracticaProgramada3.Models;

namespace PracticaProgramada3.Repositories.Interfaces;

public interface ITipoServicioRepository : IRepository<TipoServicio>
{
    Task<bool> ExisteAsync(int id);
}
