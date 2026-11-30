using PracticaProgramada3.Models;
using PracticaProgramada3.Repositorios.Interfaces;
using PracticaProgramada3.Services.Interfaces;

namespace PracticaProgramada3.Services;

// rf-01
public class ClienteService(IClienteRepository repositorio) : IClienteService
{
    // todo rf-01, reglas: cedula unica y no eliminar con ordenes
    public Task<List<Cliente>> ObtenerTodosAsync() => throw new NotImplementedException("pendiente rf-01");

    public Task<Cliente?> ObtenerPorIdAsync(int id) => throw new NotImplementedException("pendiente rf-01");

    public Task<Cliente> CrearAsync(Cliente cliente) => throw new NotImplementedException("pendiente rf-01");

    public Task ActualizarAsync(Cliente cliente) => throw new NotImplementedException("pendiente rf-01");

    public Task EliminarAsync(int id) => throw new NotImplementedException("pendiente rf-01");
}
