using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services;

public partial class OrdenService
{
    public async Task<List<OrdenDto>> ListarAsync(EstadoOrden? estado)
    {
        var ordenesEncontradas = await ordenes.ListarAsync(estado);
        return ordenesEncontradas.Select(ADto).ToList();
    }

    public async Task<OrdenDto> ObtenerAsync(int id)
    {
        var orden = await ordenes.ObtenerConDetalleAsync(id);
        if (orden is null)
            throw ReglaNegocioException.NoEncontrada("No se encontró la orden solicitada.");

        return ADto(orden);
    }

    public async Task<ConteoEstadosDto> ContarPorEstadoAsync()
    {
        var conteos = await ordenes.ContarPorEstadoAsync();
        return new ConteoEstadosDto
        {
            Pendiente = conteos.GetValueOrDefault(EstadoOrden.Pendiente),
            EnReparacion = conteos.GetValueOrDefault(EstadoOrden.EnReparacion),
            Reparado = conteos.GetValueOrDefault(EstadoOrden.Reparado),
            Entregado = conteos.GetValueOrDefault(EstadoOrden.Entregado)
        };
    }

    public async Task<OrdenDto> ActualizarAsync(int id, ActualizarOrdenDto dto)
    {
        var orden = await ordenes.ObtenerConDetalleAsync(id);
        if (orden is null)
            throw ReglaNegocioException.NoEncontrada("No se encontró la orden solicitada.");

        var tipoServicio = await tiposServicio.ObtenerPorIdAsync(dto.TipoServicioId);
        if (tipoServicio is null)
            throw ReglaNegocioException.Invalida("El tipo de servicio seleccionado no existe.");

        orden.TipoServicioId = tipoServicio.Id;
        orden.TipoServicio = tipoServicio;
        orden.Equipo = dto.Equipo.Trim();
        orden.Descripcion = dto.Descripcion.Trim();
        orden.CostoEstimado = dto.CostoEstimado;

        await ordenes.GuardarAsync();

        return ADto(orden);
    }

    public async Task EliminarAsync(int id)
    {
        var orden = await ordenes.ObtenerConDetalleAsync(id);
        if (orden is null)
            throw ReglaNegocioException.NoEncontrada("No se encontró la orden solicitada.");

        if (orden.Estado != EstadoOrden.Pendiente)
            throw ReglaNegocioException.Conflicto("Solo se pueden eliminar órdenes pendientes.");

        ordenes.Eliminar(orden);
        await ordenes.GuardarAsync();
    }
}
