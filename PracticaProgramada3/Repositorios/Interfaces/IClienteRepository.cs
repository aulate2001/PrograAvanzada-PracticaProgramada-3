using PracticaProgramada3.Models;

namespace PracticaProgramada3.Repositorios.Interfaces;

public interface IClienteRepository : IRepository<Cliente>
{
    // excluirId sirve al editar para ignorar al mismo cliente
    Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null);

    Task<bool> TieneOrdenesAsync(int clienteId);
}
