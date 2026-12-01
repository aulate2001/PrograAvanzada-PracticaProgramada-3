using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;
using PracticaProgramada3.Services.Interfaces;

namespace PracticaProgramada3.Controllers.Api;

[ApiController]
[Route("api/ordenes")]
[Authorize(Roles = Roles.AdminOTecnico)]
public class OrdenesApiController(IOrdenService ordenes) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrdenDto>>> Listar([FromQuery] EstadoOrden? estado)
    {
        return Ok(await ordenes.ListarAsync(estado));
    }

    // rf-03, contadores por estado para la pantalla de consulta
    [HttpGet("contadores")]
    public async Task<ActionResult<ConteoEstadosDto>> Contadores()
    {
        return Ok(await ordenes.ContarPorEstadoAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrdenDto>> Obtener(int id)
    {
        return Ok(await ordenes.ObtenerAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<OrdenDto>> Crear(CrearOrdenDto dto)
    {
        var orden = await ordenes.CrearAsync(dto);
        return CreatedAtAction(nameof(Obtener), new { id = orden.Id }, orden);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<OrdenDto>> Actualizar(int id, ActualizarOrdenDto dto)
    {
        return Ok(await ordenes.ActualizarAsync(id, dto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await ordenes.EliminarAsync(id);
        return NoContent();
    }

    [HttpPut("{id:int}/estado")]
    public async Task<ActionResult<OrdenDto>> CambiarEstado(int id, CambiarEstadoDto dto)
    {
        return Ok(await ordenes.CambiarEstadoAsync(id, dto));
    }
}