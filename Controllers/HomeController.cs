using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP2_Martinez_Loufer.Models;

namespace TP2_Martinez_Loufer.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }
    [HttpGet]
    public IActionResult GenerarSugerencia(SugeridorReceta datos)
    {
        ViewBag.tiempo = datos.determinarTiempo();
        ViewBag.dificultad = datos.determinarDificultad();
        ViewBag.plato = datos.determinarPlato();
        ViewBag.nombre = datos.nombre;
        ViewBag.edad = datos.calcularEdad();
        ViewBag.cantPersonas = datos.cantPersonas;
        ViewBag.mensaje = datos.generarTip();
        return View("Resultado");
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
}
