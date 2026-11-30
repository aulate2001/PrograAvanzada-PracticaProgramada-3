using Microsoft.AspNetCore.Mvc;

namespace PracticaProgramada3.Controllers;

public class AccesoController : Controller
{
    // destino de la cookie cuando el usuario no tiene el rol requerido
    [HttpGet]
    public IActionResult Denegado() => View();
}
