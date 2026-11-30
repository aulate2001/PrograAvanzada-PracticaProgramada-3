using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PracticaProgramada3.Models;
using PracticaProgramada3.Services.Interfaces;

namespace PracticaProgramada3.Controllers;

// rf-01: crud de clientes en mvc solo para admin
[Authorize(Roles = Roles.Admin)]
public class ClientesController(IClienteService servicio) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await servicio.ObtenerTodosAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var cliente = await servicio.ObtenerPorIdAsync(id.Value);
        return cliente is null ? NotFound() : View(cliente);
    }

    public IActionResult Create() => View(new Cliente());

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Cedula,Nombre,Correo,Telefono")] Cliente cliente)
    {
        if (!ModelState.IsValid) return View(cliente);

        try
        {
            await servicio.CrearAsync(cliente);
            TempData["Exito"] = "Cliente creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException error)
        {
            ModelState.AddModelError(nameof(Cliente.Cedula), error.Message);
            return View(cliente);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var cliente = await servicio.ObtenerPorIdAsync(id.Value);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Cedula,Nombre,Correo,Telefono")] Cliente cliente)
    {
        if (id != cliente.Id) return NotFound();
        if (!ModelState.IsValid) return View(cliente);

        try
        {
            await servicio.ActualizarAsync(cliente);
            TempData["Exito"] = "Cliente actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException error) when (error.Estado == StatusCodes.Status404NotFound)
        {
            return NotFound();
        }
        catch (ReglaNegocioException error)
        {
            ModelState.AddModelError(nameof(Cliente.Cedula), error.Message);
            return View(cliente);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var cliente = await servicio.ObtenerPorIdAsync(id.Value);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        try
        {
            await servicio.EliminarAsync(id);
            TempData["Exito"] = "Cliente eliminado correctamente.";
        }
        catch (ReglaNegocioException error) when (error.Estado == StatusCodes.Status404NotFound)
        {
            return NotFound();
        }
        catch (ReglaNegocioException error)
        {
            // 409: tiene ordenes, se muestra el motivo en la alerta roja
            TempData["Error"] = error.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}