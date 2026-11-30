using PracticaProgramada3.Models;

namespace PracticaProgramada3.Repositories.Interfaces;

public interface IOrdenRepository : IRepository<Orden>
{
    // incluye cliente y tipo de servicio, estado null devuelve todas
    Task<List<Orden>> ListarAsync(EstadoOrden? estado);

    // incluye cliente y tipo de servicio
    Task<Orden?> ObtenerConDetalleAsync(int id);

    Task<Dictionary<EstadoOrden, int>> ContarPorEstadoAsync();
}
