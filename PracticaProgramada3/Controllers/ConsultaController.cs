using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Controllers;

[Authorize(Roles = Roles.AdminOTecnico)]
public class ConsultaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}