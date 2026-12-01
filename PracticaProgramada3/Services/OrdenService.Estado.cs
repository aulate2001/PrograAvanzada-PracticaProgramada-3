using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Services;

public partial class OrdenService
{
    public async Task<OrdenDto> CambiarEstadoAsync(int id, CambiarEstadoDto dto)
    {
        var orden = await ordenes.ObtenerConDetalleAsync(id);
        if (orden is null)
            throw ReglaNegocioException.NoEncontrada("No se encontró la orden solicitada.");

        if ((int)dto.Estado != (int)orden.Estado + 1)
            throw ReglaNegocioException.Conflicto("La orden solo puede avanzar al siguiente estado.");

        orden.Estado = dto.Estado;
        if (dto.Estado == EstadoOrden.Entregado)
            orden.FechaEntrega = DateTime.UtcNow;

        await ordenes.GuardarAsync();

        return ADto(orden);
    }
}
