using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services.Interfaces;

public interface ITipoServicioService
{
    Task<List<TipoServicio>> ObtenerTodosAsync();
}
