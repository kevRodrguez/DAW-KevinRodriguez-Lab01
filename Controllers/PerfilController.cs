using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WelcomeAppDotNet.Controllers
{
    public class PerfilController : Controller
    {
        private readonly ILogger<PerfilController> _logger;

        public PerfilController(ILogger<PerfilController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.Nombre = "Kevin Fernando";
            ViewBag.Ocupacion = "Desarrollador Movil";
            ViewBag.Habilidades = new string[]{ "C#", "Java", "Python", "JavaScript", "SQL" };
            ViewBag.Disponible = true;

            return View();
        }
    }
}