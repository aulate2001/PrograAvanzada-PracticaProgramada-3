using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;
using PracticaProgramada3.Repositories.Interfaces;
using PracticaProgramada3.Services.Interfaces;

namespace PracticaProgramada3.Services;

// clase partial, cada requerimiento vive en su archivo
// OrdenService.Crear.cs rf-02, OrdenService.Consulta.cs rf-04, OrdenService.Estado.cs rf-05
public partial class OrdenService(
    IOrdenRepository ordenes,
    IClienteRepository clientes,
    ITipoServicioRepository tiposServicio) : IOrdenService
{
    // convierte la entidad al dto de la api, la orden debe traer cliente y tipo de servicio
    private static OrdenDto ADto(Orden orden) => new()
    {
        Id = orden.Id,
        ClienteId = orden.ClienteId,
        ClienteNombre = orden.Cliente?.Nombre ?? string.Empty,
        TipoServicioId = orden.TipoServicioId,
        TipoServicioNombre = orden.TipoServicio?.Nombre ?? string.Empty,
        Equipo = orden.Equipo,
        Descripcion = orden.Descripcion,
        CostoEstimado = orden.CostoEstimado,
        Estado = orden.Estado,
        EstadoTexto = orden.Estado.ATexto(),
        FechaIngreso = orden.FechaIngreso,
        FechaEntrega = orden.FechaEntrega
    };
}
