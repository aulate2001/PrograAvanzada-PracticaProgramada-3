using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services;

public partial class OrdenService
{
    public async Task<OrdenDto> CrearAsync(CrearOrdenDto dto)
    {
        var cliente = await clientes.ObtenerPorIdAsync(dto.ClienteId);
        if (cliente is null)
            throw ReglaNegocioException.Invalida("El cliente seleccionado no existe.");

        var tipoServicio = await tiposServicio.ObtenerPorIdAsync(dto.TipoServicioId);
        if (tipoServicio is null)
            throw ReglaNegocioException.Invalida("El tipo de servicio seleccionado no existe.");

        var orden = new Orden
        {
            ClienteId = cliente.Id,
            Cliente = cliente,
            TipoServicioId = tipoServicio.Id,
            TipoServicio = tipoServicio,
            Equipo = dto.Equipo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            CostoEstimado = dto.CostoEstimado,
            Estado = EstadoOrden.Pendiente,
            FechaIngreso = DateTime.UtcNow
        };

        await ordenes.AgregarAsync(orden);
        await ordenes.GuardarAsync();

        return ADto(orden);
    }
}
