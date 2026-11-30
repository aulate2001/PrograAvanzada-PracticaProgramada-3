using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services.Interfaces;

// lanza ReglaNegocioException con 400, 404 o 409 segun el caso
public interface IOrdenService
{
    // rf-04 y rf-03, estado null devuelve todas
    Task<List<OrdenDto>> ListarAsync(EstadoOrden? estado);

    // rf-04, 404 si no existe
    Task<OrdenDto> ObtenerAsync(int id);

    // rf-03, contadores por estado
    Task<ConteoEstadosDto> ContarPorEstadoAsync();

    // rf-02, valida y asigna estado pendiente y fecha de ingreso
    Task<OrdenDto> CrearAsync(CrearOrdenDto dto);

    // rf-04, 404 si no existe
    Task<OrdenDto> ActualizarAsync(int id, ActualizarOrdenDto dto);

    // rf-04, 404 si no existe y 409 si no esta pendiente
    Task EliminarAsync(int id);

    // rf-05, asigna fecha de entrega al pasar a entregado
    Task<OrdenDto> CambiarEstadoAsync(int id, CambiarEstadoDto dto);
}
