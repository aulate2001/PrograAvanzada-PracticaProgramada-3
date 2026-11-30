using Microsoft.AspNetCore.Mvc;
using PracticaProgramada3.Models;
using System.Diagnostics;

namespace PracticaProgramada3.Controllers
{
    public class HomeController(ILogger<HomeController> logger) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // codigos sin cuerpo (404, etc) re-ejecutados desde program.cs
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Estado(int id)
        {
            Response.StatusCode = id;
            logger.LogWarning("codigo {Codigo} en la solicitud {Referencia}", id, HttpContext.TraceIdentifier);

            var modelo = new ErrorViewModel { RequestId = HttpContext.TraceIdentifier };
            return id == StatusCodes.Status404NotFound
                ? View("NoEncontrado", modelo)
                : View("Error", modelo);
        }
    }
}
