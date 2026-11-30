using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Data;
using PracticaProgramada3.Models;
using PracticaProgramada3.Repositories.Interfaces;

namespace PracticaProgramada3.Repositories;

public class ClienteRepository(ApplicationDbContext context) : Repository<Cliente>(context), IClienteRepository
{
    public override Task<List<Cliente>> ObtenerTodosAsync() =>
        Context.Clientes.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();

    public Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null) =>
        Context.Clientes.AnyAsync(c => c.Cedula == cedula && (excluirId == null || c.Id != excluirId));

    public Task<bool> TieneOrdenesAsync(int clienteId) =>
        Context.Ordenes.AnyAsync(o => o.ClienteId == clienteId);
}
