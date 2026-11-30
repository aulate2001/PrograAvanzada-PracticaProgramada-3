using PracticaProgramada3.Dtos;

namespace PracticaProgramada3.Services;

// rf-02
public partial class OrdenService
{
    // todo rf-02, costo mayor a cero, descripcion obligatoria, cliente y servicio existentes
    // todo rf-02, estado pendiente y fecha de ingreso automatica
    public Task<OrdenDto> CrearAsync(CrearOrdenDto dto) => throw new NotImplementedException("pendiente rf-02");
}
