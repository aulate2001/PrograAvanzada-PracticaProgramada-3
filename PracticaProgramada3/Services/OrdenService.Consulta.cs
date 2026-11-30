using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services;

// rf-04 y consultas de rf-03
public partial class OrdenService
{
    public Task<List<OrdenDto>> ListarAsync(EstadoOrden? estado) => throw new NotImplementedException("pendiente rf-04");

    // todo rf-04, 404 si no existe
    public Task<OrdenDto> ObtenerAsync(int id) => throw new NotImplementedException("pendiente rf-04");

    public Task<ConteoEstadosDto> ContarPorEstadoAsync() => throw new NotImplementedException("pendiente rf-04");

    public Task<OrdenDto> ActualizarAsync(int id, ActualizarOrdenDto dto) => throw new NotImplementedException("pendiente rf-04");

    // todo rf-04, 404 si no existe y 409 si no esta pendiente
    public Task EliminarAsync(int id) => throw new NotImplementedException("pendiente rf-04");
}
