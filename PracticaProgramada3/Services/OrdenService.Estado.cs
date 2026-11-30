using PracticaProgramada3.Dtos;

namespace PracticaProgramada3.Services;

// rf-05
public partial class OrdenService
{
    // todo rf-05, solo avanzar un paso a la vez, fecha de entrega al pasar a entregado
    public Task<OrdenDto> CambiarEstadoAsync(int id, CambiarEstadoDto dto) => throw new NotImplementedException("pendiente rf-05");
}
