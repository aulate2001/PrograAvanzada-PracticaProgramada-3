using PracticaProgramada3.Models;
using PracticaProgramada3.Repositories.Interfaces;
using PracticaProgramada3.Services.Interfaces;

namespace PracticaProgramada3.Services;

public class TipoServicioService(ITipoServicioRepository repositorio) : ITipoServicioService
{
    public Task<List<TipoServicio>> ObtenerTodosAsync() => repositorio.ObtenerTodosAsync();
}
