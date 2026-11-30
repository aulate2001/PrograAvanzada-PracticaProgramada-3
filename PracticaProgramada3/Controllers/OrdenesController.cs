using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PracticaProgramada3.Dtos;
using PracticaProgramada3.Models;
using PracticaProgramada3.Repositories.Interfaces;
using PracticaProgramada3.Services.Interfaces;
using PracticaProgramada3.ViewModels;

namespace PracticaProgramada3.Controllers;

[Authorize(Roles = Roles.AdminOTecnico)]
public class OrdenesController(
    IOrdenService ordenService,
    IClienteRepository clienteRepositorio,
    ITipoServicioService tipoServicioService) : Controller
{
    // el listado depende de rf-04 (ListarAsync)
    // por ahora lleva al formulario
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Create));
    }

    // rf-02
    // clienteId opcional, permite enlazar desde la lista de clientes
    public async Task<IActionResult> Create(int? clienteId)
    {
        var modelo = new OrdenCrearViewModel { ClienteId = clienteId ?? 0 };
        await CargarListasAsync(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdenCrearViewModel modelo)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var orden = await ordenService.CrearAsync(new CrearOrdenDto
                {
                    ClienteId = modelo.ClienteId,
                    TipoServicioId = modelo.TipoServicioId,
                    Equipo = modelo.Equipo,
                    Descripcion = modelo.Descripcion,
                    CostoEstimado = modelo.CostoEstimado
                });

                // el mensaje confirma que se guardo
                TempData["Exito"] = $"Orden #{orden.Id} ({orden.Equipo}) registrada para {orden.ClienteNombre} con estado Pendiente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ReglaNegocioException error)
            {
                // regla de negocio incumplida, se muestra en el formulario
                ModelState.AddModelError(string.Empty, error.Message);
            }
        }

        await CargarListasAsync(modelo);
        return View(modelo);
    }

    // llena los combos de cliente y tipo de servicio
    private async Task CargarListasAsync(OrdenCrearViewModel modelo)
    {
        // el repositorio evita depender de ClienteService (rf-01)
        // cuando exista se puede cambiar por IClienteService
        var clientes = await clienteRepositorio.ObtenerTodosAsync();
        var tipos = await tipoServicioService.ObtenerTodosAsync();

        modelo.Clientes = clientes
            .Select(c => new SelectListItem($"{c.Nombre} ({c.Cedula})", c.Id.ToString()))
            .ToList();

        modelo.TiposServicio = tipos
            .Select(t => new SelectListItem(t.Nombre, t.Id.ToString()))
            .ToList();
    }
}
