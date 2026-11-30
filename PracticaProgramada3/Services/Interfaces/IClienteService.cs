using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services.Interfaces;

// rf-01, lanza ReglaNegocioException en errores de negocio
public interface IClienteService
{
    Task<List<Cliente>> ObtenerTodosAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<Cliente> CrearAsync(Cliente cliente);
    Task ActualizarAsync(Cliente cliente);

    // 409 si el cliente tiene ordenes
    Task EliminarAsync(int id);
}
