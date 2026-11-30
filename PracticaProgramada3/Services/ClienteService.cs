using PracticaProgramada3.Models;
using PracticaProgramada3.Repositorios.Interfaces;
using PracticaProgramada3.Services.Interfaces;

namespace PracticaProgramada3.Services;

// rf-01
public class ClienteService(IClienteRepository repositorio) : IClienteService
{
    public Task<List<Cliente>> ObtenerTodosAsync() => repositorio.ObtenerTodosAsync();

    public Task<Cliente?> ObtenerPorIdAsync(int id) => repositorio.ObtenerPorIdAsync(id);

    public async Task<Cliente> CrearAsync(Cliente cliente)
    {
        await ValidarCedulaUnicaAsync(cliente.Cedula);

        await repositorio.AgregarAsync(cliente);
        await repositorio.GuardarAsync();
        return cliente;
    }

    public async Task ActualizarAsync(Cliente cliente)
    {
        // se trabaja con la entidad que ya rastrea ef para no chocar con otra instancia del mismo id
        var existente = await repositorio.ObtenerPorIdAsync(cliente.Id)
            ?? throw ReglaNegocioException.NoEncontrada("El cliente no existe.");

        await ValidarCedulaUnicaAsync(cliente.Cedula, cliente.Id);

        existente.Cedula = cliente.Cedula;
        existente.Nombre = cliente.Nombre;
        existente.Correo = cliente.Correo;
        existente.Telefono = cliente.Telefono;

        await repositorio.GuardarAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var cliente = await repositorio.ObtenerPorIdAsync(id)
            ?? throw ReglaNegocioException.NoEncontrada("El cliente no existe.");

        // no se puede borrar un cliente con ordenes
        if (await repositorio.TieneOrdenesAsync(id))
            throw ReglaNegocioException.Conflicto("No se puede eliminar el cliente porque tiene órdenes asociadas.");

        repositorio.Eliminar(cliente);
        await repositorio.GuardarAsync();
    }

    private async Task ValidarCedulaUnicaAsync(string cedula, int? excluirId = null)
    {
        if (await repositorio.ExisteCedulaAsync(cedula, excluirId))
            throw ReglaNegocioException.Invalida("Ya existe un cliente registrado con esa cédula.");
    }
}