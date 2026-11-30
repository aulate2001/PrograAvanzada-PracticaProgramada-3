using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services;

// rf-02
public partial class OrdenService
{
    // lo usan el formulario mvc y post api/ordenes
    public async Task<OrdenDto> CrearAsync(CrearOrdenDto dto)
    {
        var equipo = dto.Equipo?.Trim() ?? string.Empty;
        var descripcion = dto.Descripcion?.Trim() ?? string.Empty;

        // reglas de negocio, 400 si no se cumplen
        if (string.IsNullOrWhiteSpace(equipo))
            throw ReglaNegocioException.Invalida("El equipo es obligatorio.");

        if (string.IsNullOrWhiteSpace(descripcion))
            throw ReglaNegocioException.Invalida("La descripción del problema es obligatoria.");

        if (dto.CostoEstimado <= 0)
            throw ReglaNegocioException.Invalida("El costo estimado debe ser mayor a cero.");

        if (await clientes.ObtenerPorIdAsync(dto.ClienteId) is null)
            throw ReglaNegocioException.Invalida("El cliente seleccionado no existe.");

        if (!await tiposServicio.ExisteAsync(dto.TipoServicioId))
            throw ReglaNegocioException.Invalida("El tipo de servicio seleccionado no existe.");

        // estado y fecha de ingreso los asigna el sistema, no el usuario
        var orden = new Orden
        {
            ClienteId = dto.ClienteId,
            TipoServicioId = dto.TipoServicioId,
            Equipo = equipo,
            Descripcion = descripcion,
            CostoEstimado = dto.CostoEstimado,
            Estado = EstadoOrden.Pendiente,
            FechaIngreso = DateTime.Now
        };

        await ordenes.AgregarAsync(orden);
        await ordenes.GuardarAsync();

        // se vuelve a leer para traer el nombre del cliente y del servicio
        var creada = await ordenes.ObtenerConDetalleAsync(orden.Id);
        return ADto(creada!);
    }
}
