using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TPRecetify.Models;

namespace TPRecetify.Controllers;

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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult GenerarSugerencia(SugeridorReceta receta)
    {
        ViewBag.Nombre = receta.Nombre;
        ViewBag.Edad = receta.CalcularEdad();
        ViewBag.Tiempo = receta.CalcularTiempo();
        ViewBag.Plato = receta.DeterminarPlato();
        ViewBag.CantidadPersonas = receta.CantidadPersonas;
        ViewBag.Dificultad = receta.DeterminarDificultad();
        return View("GenerarSugerencia");
    }
}
