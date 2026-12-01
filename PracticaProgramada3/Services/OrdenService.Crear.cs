using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services;

public partial class OrdenService
{
    // lo usan el formulario mvc y post api/ordenes
    public async Task<OrdenDto> CrearAsync(CrearOrdenDto dto)
    {
        var equipo = dto.Equipo?.Trim() ?? string.Empty;
        var descripcion = dto.Descripcion?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(equipo))
            throw ReglaNegocioException.Invalida("El equipo es obligatorio.");

        if (string.IsNullOrWhiteSpace(descripcion))
            throw ReglaNegocioException.Invalida("La descripción del problema es obligatoria.");

        if (dto.CostoEstimado <= 0)
            throw ReglaNegocioException.Invalida("El costo estimado debe ser mayor a cero.");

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
            Equipo = equipo,
            Descripcion = descripcion,
            CostoEstimado = dto.CostoEstimado,
            Estado = EstadoOrden.Pendiente,
            FechaIngreso = DateTime.UtcNow
        };

        await ordenes.AgregarAsync(orden);
        await ordenes.GuardarAsync();

        return ADto(orden);
    }
}
