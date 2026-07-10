using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WelcomeAppDotNet.Models;
using WelcomeAppDotNet.ViewModel;

namespace WelcomeAppDotNet.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _configuration;

    public HomeController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IActionResult Index(HomeViewModel model)
    {
        model ??= new HomeViewModel();

        model.Materia = _configuration["Materia"] ?? string.Empty;
        model.Alumno = new AlumnoModel
        {
            Nombre = "Kevin Fernando",
            Apellido = "Rodríguez",
            Edad = 21,
            Email = "kevin.rodriguez@gmail.com",
            Telefono = "7777-7777",
            Direccion = "Calle 123, Santa Ana, El Salvador",
            Ciudad = "Santa Ana",
            Pais = "El Salvador"
        };
        return View(model);
    }

    public IActionResult Contacto(){
        return View();
    }

    public IActionResult Privacy()
    {
        //return ReturnToAction("Index", "Home");
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
